using Vixly.Contracts.Platform.Events;
using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.UseCases.CompanyData.HoldPlatformTenantDeletion;
using Vixly.Platform.Application.UseCases.CompanyData.ReleasePlatformTenantDeletion;
using Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantDataDeletion;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Messaging;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformCompanyDataClockTests.cs
//
// PURPOSE:
// Tests the closing of companies and the deletion schedule of their data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Nothing happens while switched off
// - A company whose subscription ended is closed after the set days; a closed one is scheduled and its Owner emailed, then reminded
// - With the payment rule: waits for payment up to the limit
// - A hold stops it; reopening cancels it
//
// IMPORTANT NOTES:
// - In memory
// =========================================================
public sealed class PlatformCompanyDataClockTests
{
    private readonly TenantTestKit _kit = new();

    private readonly FakeCompanyData _data = new();

    private readonly FakeTenantDeletions _deletions;

    public PlatformCompanyDataClockTests()
    {
        _deletions = new FakeTenantDeletions(_kit.Tenants);
    }

    [Fact]
    public async Task SwitchedOff_NothingIsClosedOrScheduled()
    {
        PlatformTenant closed = Closed();
        PlatformTenant ended = _kit.Tenant("ended", active: true);
        _deletions.SubscriptionEnded[ended.Id] = _kit.Clock.UtcNow.AddDays(-60);

        Assert.Equal(0, await Clock().RunAsync(CancellationToken.None));
        Assert.Empty(_deletions.Deletions);
        Assert.Equal((PlatformTenantStatus.Deactivated, PlatformTenantStatus.Active), (closed.Status, ended.Status));
    }

    [Fact]
    public async Task ACompanyWhoseSubscriptionEnded_IsClosed_Scheduled_Emailed_Reminded_AndReadyAtDay90()
    {
        TurnOn(paymentRule: false);
        PlatformTenant tenant = _kit.Tenant("ended", active: true);
        _deletions.SubscriptionEnded[tenant.Id] = _kit.Clock.UtcNow.AddDays(-29);
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantStatus.Active, tenant.Status);

        _kit.Clock.Advance(TimeSpan.FromDays(1));
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantStatus.Deactivated, tenant.Status);
        Assert.Contains(_kit.Tenants.Outbox, item => item.Type == PlatformMessageTypes.TenantStatusChanged);
        Assert.Contains(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.tenants.closed_subscription_ended");

        PlatformTenantDeletion deletion = Assert.Single(_deletions.Deletions);
        Assert.Equal((PlatformTenantDeletionStatus.Scheduled, _kit.Clock.UtcNow.AddDays(90)), (deletion.Status, deletion.DueUtc));
        await DeliverAsync();
        (string to, PlatformCompanyDataMail closedMail) = Assert.Single(_deletions.Mail);
        Assert.Equal((PlatformCompanyDataNoticeKind.Closed, deletion.DueUtc, (string?)null), (closedMail.Kind, closedMail.DeleteOnUtc, closedMail.Owed));
        Assert.NotNull(closedMail.ExportUntilUtc);
        Assert.NotNull(deletion.NoticeSentUtc);

        _kit.Clock.Advance(TimeSpan.FromDays(83));
        await Clock().RunAsync(CancellationToken.None);
        await DeliverAsync();
        Assert.Equal(PlatformCompanyDataNoticeKind.Reminder, _deletions.Mail[^1].Mail.Kind);

        _kit.Clock.Advance(TimeSpan.FromDays(7));
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.Deleting, deletion.Status);
        Assert.Equal(2, _deletions.Mail.Count);

        // Operations is asked once to delete the data.
        PlatformOutboxMessage request = Assert.Single(_kit.Tenants.Outbox, item => item.Type == PlatformMessageTypes.TenantDataDeleteRequested);
        Assert.Equal(tenant.Id, request.StreamId);
        PlatformPublicEvent published = Assert.Single(PlatformPublicEvents.From(request));
        Assert.Equal(PlatformEventTypes.TenantDataDeleteRequested, published.Type);
        Assert.Equal(new PlatformTenantDataDeleteRequestedEvent(tenant.Id, deletion.Id, _kit.Clock.UtcNow), published.Data);
        Assert.Contains(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.company_data.deletion_started");
        await Clock().RunAsync(CancellationToken.None);
        Assert.Single(_kit.Tenants.Outbox, item => item.Type == PlatformMessageTypes.TenantDataDeleteRequested);
    }

    [Fact]
    public async Task PaymentRule_WaitsForPayment_UpToTheLimit_AndAHoldStopsIt()
    {
        TurnOn(paymentRule: true);
        PlatformTenant tenant = Closed();
        _data.Debts[tenant.Id] = new PlatformTenantDebt([new("USD", 84m)], [new("USD", 84m)], null);
        await Clock().RunAsync(CancellationToken.None);
        PlatformTenantDeletion deletion = Assert.Single(_deletions.Deletions);
        await DeliverAsync();
        Assert.Equal(("84.00 USD", (DateTimeOffset?)null), (_deletions.Mail[0].Mail.Owed, _deletions.Mail[0].Mail.ExportUntilUtc));

        _kit.Clock.Advance(TimeSpan.FromDays(91));
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.WaitingForPayment, deletion.Status);

        // On hold, the one-year limit does not apply.
        PlatformAuthorizationContext admin = _kit.Staff(PlatformPermissions.TenantsDelete);
        Assert.Equal(PlatformCompanyDataErrors.ReasonRequired, (await Hold().ExecuteAsync(admin, new HoldPlatformTenantDeletionRequest { DeletionId = deletion.Id }, CancellationToken.None)).Error);
        Assert.True((await Hold().ExecuteAsync(admin, new HoldPlatformTenantDeletionRequest { DeletionId = deletion.Id, Reason = "Dispute" }, CancellationToken.None)).Succeeded);
        _kit.Clock.Advance(TimeSpan.FromDays(300));
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.OnHold, deletion.Status);

        PlatformAuthorizationContext again = _kit.Staff(PlatformPermissions.TenantsDelete);
        Assert.True((await Release().ExecuteAsync(again, new ReleasePlatformTenantDeletionRequest { DeletionId = deletion.Id }, CancellationToken.None)).Succeeded);
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.Deleting, deletion.Status);
        Assert.Contains(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.company_data.deletion_held");
    }

    [Fact]
    public async Task Settled_LetsTheDeletionGoOn_AndReopeningCancelsIt()
    {
        TurnOn(paymentRule: true);
        PlatformTenant tenant = Closed();
        _data.Debts[tenant.Id] = new PlatformTenantDebt([new("USD", 84m)], [], null);
        await Clock().RunAsync(CancellationToken.None);
        PlatformTenantDeletion deletion = Assert.Single(_deletions.Deletions);
        _kit.Clock.Advance(TimeSpan.FromDays(95));
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.WaitingForPayment, deletion.Status);

        tenant.Reactivate("Came back", Guid.NewGuid(), _kit.Clock.UtcNow);
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.Cancelled, deletion.Status);

        // Closed again: a new deletion from the new end; settled, it goes on.
        tenant.Deactivate("Left again", Guid.NewGuid(), _kit.Clock.UtcNow);
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(2, _deletions.Deletions.Count);
        PlatformTenantDeletion second = _deletions.Deletions[^1];
        _kit.Clock.Advance(TimeSpan.FromDays(95));
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.WaitingForPayment, second.Status);

        _data.Debts.Remove(tenant.Id);
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.Deleting, second.Status);
    }

    [Fact]
    public async Task ACompanyClosedLongAgo_IsStillRemindedBeforeAnythingIsDeleted()
    {
        PlatformTenant tenant = Closed();
        _kit.Clock.Advance(TimeSpan.FromDays(400));
        TurnOn(paymentRule: false);
        await Clock().RunAsync(CancellationToken.None);

        PlatformTenantDeletion deletion = Assert.Single(_deletions.Deletions);
        Assert.Equal(_kit.Clock.UtcNow.AddDays(7), deletion.DueUtc);
        Assert.NotNull(deletion.ReminderSentUtc);
        Assert.Equal(PlatformTenantDeletionStatus.Scheduled, deletion.Status);
    }

    [Fact]
    public async Task TheReportFromOperations_RecordsTheDeletionOnce_ForItsOwnCompanyOnly()
    {
        TurnOn(paymentRule: false);
        PlatformTenant tenant = Closed();
        PlatformTenant other = _kit.Tenant("other", active: false);
        await Clock().RunAsync(CancellationToken.None);
        PlatformTenantDeletion deletion = Assert.Single(_deletions.Deletions, item => item.PlatformTenantId == tenant.Id);
        _kit.Clock.Advance(TimeSpan.FromDays(91));
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(PlatformTenantDeletionStatus.Deleting, deletion.Status);

        ReportTenantDataDeletionRequest report = new() { DeletionId = deletion.Id, Rows = 1200, Files = 14 };
        Assert.Equal(PlatformCompanyDataErrors.DeletionNotFound,
            (await Report().ExecuteAsync(new PlatformTenantAuthorizationContext(other.Id, "ops", "Operations"), report, CancellationToken.None)).Error);
        Assert.Equal(PlatformTenantDeletionStatus.Deleting, deletion.Status);

        Assert.True((await Report().ExecuteAsync(new PlatformTenantAuthorizationContext(tenant.Id, "ops", "Operations"), report, CancellationToken.None)).Succeeded);
        Assert.True((await Report().ExecuteAsync(new PlatformTenantAuthorizationContext(tenant.Id, "ops", "Operations"), report, CancellationToken.None)).Succeeded);
        Assert.Equal((PlatformTenantDeletionStatus.Deleted, 1200L, 14), (deletion.Status, deletion.DeletedRows, deletion.DeletedFiles));
        Assert.NotNull(deletion.DeletedUtc);
        Assert.Single(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.company_data.deleted");

        // The next run clears Control's own records once, keeps the short record, and the company can never be reopened.
        string legalName = tenant.Company.LegalName;
        tenant.SetTags(new[] { "vip" }, _kit.Clock.UtcNow);
        await Clock().RunAsync(CancellationToken.None);
        await Clock().RunAsync(CancellationToken.None);
        Assert.Equal(new[] { tenant.Id }, _deletions.Cleaned);
        Assert.NotNull(deletion.CleanedUtc);
        Assert.True(tenant.DataDeleted);
        Assert.Equal((legalName, PlatformTenantErasure.Email, PlatformTenantErasure.Phone), (tenant.Company.LegalName, tenant.Company.Email, tenant.Company.Phone));
        PlatformTenantContact owner = Assert.Single(tenant.Contacts);
        Assert.Equal((PlatformTenantErasure.Removed, PlatformTenantErasure.Email), (owner.Name, owner.Email));
        Assert.Empty(tenant.Tags);
        Assert.Single(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.company_data.cleared");
        DomainException refused = Assert.Throws<DomainException>(() => tenant.Reactivate("Back", Guid.NewGuid(), _kit.Clock.UtcNow));
        Assert.Equal(PlatformTenantErrors.DataDeleted, refused.Error);
    }

    private ReportTenantDataDeletionUseCase Report() => new(_deletions, _kit.Audit(), _kit.Store, _kit.Clock);

    private void TurnOn(bool paymentRule)
    {
        PlatformCompanyDataSettings settings = PlatformCompanyDataSettings.Create(_kit.Clock.UtcNow);
        settings.Update(paymentRule, 30, true, 90, 365, 30, 7, Guid.NewGuid(), _kit.Clock.UtcNow);
        _data.Add(settings);
    }

    private PlatformTenant Closed()
    {
        PlatformTenant tenant = _kit.Tenant(active: true);
        tenant.Deactivate("Account ended", Guid.NewGuid(), _kit.Clock.UtcNow);
        return tenant;
    }

    private PlatformCompanyDataRules Rules() => new(_data, _data);

    private PlatformCompanyDataClock Clock() => new(_kit.Tenants, _deletions, _deletions, Rules(), _kit.Outbox(), _kit.Audit(), _kit.Store, _kit.Clock);

    private HoldPlatformTenantDeletionUseCase Hold() => new(_kit.Gate(), new PlatformStepUpGuard(_kit.Store, _kit.Clock), _deletions, _kit.Audit(), _kit.Store, _kit.Clock);

    private ReleasePlatformTenantDeletionUseCase Release() => new(_kit.Gate(), new PlatformStepUpGuard(_kit.Store, _kit.Clock), _deletions, _kit.Audit(), _kit.Store, _kit.Clock);

    private async Task DeliverAsync()
    {
        PlatformCompanyDataNoticeHandler handler = new(_kit.Tenants, _deletions, Rules(), _deletions, _kit.Store, _kit.Clock);

        foreach (PlatformOutboxMessage message in _kit.Tenants.Outbox.Where(item => item.Type == PlatformMessageTypes.CompanyDataNotice && item.ProcessedUtc is null).ToArray())
        {
            await handler.HandleAsync(message, CancellationToken.None);
            message.MarkProcessed(_kit.Clock.UtcNow);
        }
    }
}
