using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataClock.cs
//
// PURPOSE:
// Closes companies whose subscription ended, schedules the deletion of closed companies’ data and moves each deletion on (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Close an open company whose last subscription ended the set number of days ago
// - Schedule the deletion of a closed company and email its Owner
// - Cancel the deletion of a reopened company
// - Wait for payment (payment rule on) up to the limit; remind the Owner before the deletion; mark it ready to delete
//
// IMPORTANT NOTES:
// - Does nothing until automatic closing and deletion are turned on in Company data
// - One company per save, so one failure never stops the others
// - The data itself is deleted by Operations, asked through the event feed; it reports back (ReportTenantDataDeletion)
// =========================================================
public sealed class PlatformCompanyDataClock
{
    public const int BatchSize = 200;

    public const string ClosedReason = "Subscription ended and not renewed";

    private readonly IPlatformTenantRepository _tenants;

    private readonly IPlatformTenantDataCleaner _cleaner;

    private readonly IPlatformTenantDeletionRepository _deletions;

    private readonly PlatformCompanyDataRules _rules;

    private readonly PlatformOutboxWriter _outbox;

    private readonly PlatformAuditTrail _audit;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public PlatformCompanyDataClock(IPlatformTenantRepository tenants, IPlatformTenantDeletionRepository deletions, IPlatformTenantDataCleaner cleaner, PlatformCompanyDataRules rules,
        PlatformOutboxWriter outbox, PlatformAuditTrail audit, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _cleaner = cleaner ?? throw new ArgumentNullException(nameof(cleaner));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _deletions = deletions ?? throw new ArgumentNullException(nameof(deletions));
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        PlatformCompanyDataSettings settings = await _rules.SettingsAsync(utcNow, cancellationToken);

        if (!settings.DeletionOn)
        {
            return 0;
        }

        int changed = 0;

        foreach (Guid tenantId in await _deletions.ListSubscriptionEndedAsync(utcNow.AddDays(-settings.CloseAfterSubscriptionEndedDays), BatchSize, cancellationToken))
        {
            changed += await SaveAsync(await CloseAsync(tenantId, utcNow, cancellationToken), cancellationToken);
        }

        foreach (Guid tenantId in await _deletions.ListClosedWithoutDeletionAsync(BatchSize, cancellationToken))
        {
            changed += await SaveAsync(await ScheduleAsync(tenantId, settings, utcNow, cancellationToken), cancellationToken);
        }

        foreach (Guid deletionId in await _deletions.ListOpenIdsAsync(BatchSize, cancellationToken))
        {
            changed += await SaveAsync(await AdvanceAsync(deletionId, settings, utcNow, cancellationToken), cancellationToken);
        }

        foreach (Guid deletionId in await _deletions.ListDeletedNotClearedIdsAsync(BatchSize, cancellationToken))
        {
            changed += await SaveAsync(await ClearAsync(deletionId, utcNow, cancellationToken), cancellationToken);
        }

        return changed;
    }

    private async Task<bool> CloseAsync(Guid tenantId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        if (await _tenants.GetAsync(tenantId, cancellationToken) is not { Status: PlatformTenantStatus.Active } tenant)
        {
            return false;
        }

        PlatformTenantLifecycleEvent change = tenant.CloseAfterSubscriptionEnded(ClosedReason, utcNow);
        _tenants.AddEvents(new[] { change });
        _audit.Record(null, "platform.tenants.closed_subscription_ended", null, nameof(PlatformTenant), tenant.Id,
            before: new { status = change.FromStatus?.ToString() }, after: new { status = change.ToStatus.ToString() }, reason: change.Reason);
        _outbox.Write(PlatformMessageTypes.TenantStatusChanged, tenant.Id,
            new PlatformTenantStatusChanged(tenant.Id, tenant.TenantCode, change.FromStatus, change.ToStatus, change.Category, change.CreatedUtc));
        return true;
    }

    private async Task<bool> ScheduleAsync(Guid tenantId, PlatformCompanyDataSettings settings, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        if (await _tenants.GetAsync(tenantId, cancellationToken) is not { Status: PlatformTenantStatus.Deactivated or PlatformTenantStatus.Banned } tenant
            || await _deletions.GetOpenAsync(tenantId, cancellationToken) is not null)
        {
            return false;
        }

        PlatformTenantDeletion deletion = PlatformTenantDeletion.Schedule(tenant.Id, tenant.StatusChangedUtc, settings, utcNow);
        _deletions.Add(deletion);
        _outbox.Write(PlatformMessageTypes.CompanyDataNotice, tenant.Id, new PlatformCompanyDataNotice(tenant.Id, deletion.Id, PlatformCompanyDataNoticeKind.Closed, utcNow));
        _audit.Record(null, "platform.company_data.deletion_scheduled", null, nameof(PlatformTenant), tenant.Id,
            arguments: new { deletionId = deletion.Id, due = deletion.DueUtc, limit = deletion.LimitUtc });
        return true;
    }

    private async Task<bool> AdvanceAsync(Guid deletionId, PlatformCompanyDataSettings settings, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        if (await _deletions.GetAsync(deletionId, cancellationToken) is not { IsOpen: true } deletion)
        {
            return false;
        }

        // Reopened before its data was deleted: nothing to delete.
        if (await _tenants.GetAsync(deletion.PlatformTenantId, cancellationToken) is not { Status: PlatformTenantStatus.Deactivated or PlatformTenantStatus.Banned })
        {
            return deletion.Cancel(utcNow) && Audited(deletion, "platform.company_data.deletion_cancelled");
        }

        bool owes = settings.PaymentRuleOn && (await _rules.DebtAsync(deletion.PlatformTenantId, utcNow, cancellationToken)).OwesAnything;
        PlatformTenantDeletionStatus before = deletion.Status;
        bool moved = deletion.Advance(owes, utcNow);

        if (moved)
        {
            Audited(deletion, deletion.Status switch
            {
                PlatformTenantDeletionStatus.WaitingForPayment => "platform.company_data.deletion_waiting",
                PlatformTenantDeletionStatus.ReadyToDelete => "platform.company_data.deletion_ready",
                _ => "platform.company_data.deletion_rescheduled"
            }, new { from = before.ToString() });
        }

        // Owner, 2026-11-27: ready and not held: Operations deletes the data and reports back.
        if (deletion.StartDeleting(utcNow))
        {
            _outbox.Write(PlatformMessageTypes.TenantDataDeleteRequested, deletion.PlatformTenantId,
                new PlatformTenantDataDeleteRequested(deletion.PlatformTenantId, deletion.Id, utcNow));
            Audited(deletion, "platform.company_data.deletion_started");
            moved = true;
        }

        if (deletion.ReminderDue(settings.ReminderDays, utcNow))
        {
            deletion.ReminderSent(utcNow);
            _outbox.Write(PlatformMessageTypes.CompanyDataNotice, deletion.PlatformTenantId,
                new PlatformCompanyDataNotice(deletion.PlatformTenantId, deletion.Id, PlatformCompanyDataNoticeKind.Reminder, utcNow));
            moved = true;
        }

        return moved;
    }

    // Owner, 2026-11-27: once Operations has deleted the data, Control clears its own and keeps the short record.
    private async Task<bool> ClearAsync(Guid deletionId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        if (await _deletions.GetAsync(deletionId, cancellationToken) is not { Status: PlatformTenantDeletionStatus.Deleted, CleanedUtc: null } deletion)
        {
            return false;
        }

        int removed = await _cleaner.CleanAsync(deletion.PlatformTenantId, utcNow, cancellationToken);

        if (await _tenants.GetAsync(deletion.PlatformTenantId, cancellationToken) is { } tenant)
        {
            tenant.ClearAfterDataDeletion(utcNow);
        }

        deletion.Cleaned(utcNow);
        return Audited(deletion, "platform.company_data.cleared", new { deletionId = deletion.Id, removed });
    }

    private bool Audited(PlatformTenantDeletion deletion, string actionCode, object? arguments = null)
    {
        _audit.Record(null, actionCode, null, nameof(PlatformTenant), deletion.PlatformTenantId, arguments: arguments ?? new { deletionId = deletion.Id });
        return true;
    }

    private async Task<int> SaveAsync(bool changed, CancellationToken cancellationToken)
    {
        if (!changed)
        {
            return 0;
        }

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return 1;
        }

        _unitOfWork.DiscardChanges();
        return 0;
    }
}
