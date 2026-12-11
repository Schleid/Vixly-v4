using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Messaging;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataNoticeHandler.cs
//
// PURPOSE:
// Emails the Owner on file about a closed company’s data: closed, and the reminder before the deletion (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Read the deletion when the email goes out, so the dates are current
// - Say until when the export can be asked and, with the payment rule on, what is owed
//
// IMPORTANT NOTES:
// - Nothing is sent once the deletion was cancelled or the data deleted
// - The notice is marked on the deletion when sent
// =========================================================
public sealed class PlatformCompanyDataNoticeHandler : IPlatformOutboxHandler
{
    private readonly IPlatformTenantRepository _tenants;

    private readonly IPlatformTenantDeletionRepository _deletions;

    private readonly PlatformCompanyDataRules _rules;

    private readonly IPlatformCompanyDataMailer _mailer;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public PlatformCompanyDataNoticeHandler(IPlatformTenantRepository tenants, IPlatformTenantDeletionRepository deletions, PlatformCompanyDataRules rules, IPlatformCompanyDataMailer mailer,
        IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _deletions = deletions ?? throw new ArgumentNullException(nameof(deletions));
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _mailer = mailer ?? throw new ArgumentNullException(nameof(mailer));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public string MessageType => PlatformMessageTypes.CompanyDataNotice;

    public async Task HandleAsync(PlatformOutboxMessage message, CancellationToken cancellationToken)
    {
        PlatformCompanyDataNotice notice = PlatformOutboxWriter.Read<PlatformCompanyDataNotice>(message);

        if (await _deletions.GetAsync(notice.DeletionId, cancellationToken) is not { IsOpen: true } deletion
            || deletion.PlatformTenantId != notice.PlatformTenantId
            || await _tenants.GetAsync(notice.PlatformTenantId, cancellationToken) is not { } tenant
            || tenant.Contacts.Count == 0)
        {
            return;
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        PlatformCompanyDataSettings settings = await _rules.SettingsAsync(utcNow, cancellationToken);
        PlatformTenantDebt debt = await _rules.DebtAsync(tenant.Id, utcNow, cancellationToken);
        bool owes = settings.PaymentRuleOn && debt.OwesAnything;
        DateTimeOffset exportUntil = deletion.ClosedUtc.AddDays(settings.ExportWindowDays);
        PlatformCompanyDataMail mail = new(notice.Kind, deletion.ClosedUtc, !owes && exportUntil > utcNow ? exportUntil : null, deletion.DueUtc, deletion.LimitUtc,
            owes ? PlatformTenantDebt.Text(debt.Owed) : null);

        await _mailer.SendAsync(tenant, tenant.ContactFor(PlatformTenantContactRole.Owner), mail, cancellationToken);

        if (notice.Kind == PlatformCompanyDataNoticeKind.Closed)
        {
            deletion.NoticeSent(utcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
