using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Messaging;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Messaging;

// =========================================================
// FILE: PlatformLicenceNoticeHandler.cs
//
// PURPOSE:
// Emails the company owner a licence notice (owner, 2026-11-19, P-5, P-10, P-11).
//
// RESPONSIBILITIES:
// - Send the notice to the owner contact, in the tenant language
//
// IMPORTANT NOTES:
// - Nothing is sent for a tenant without contacts
// =========================================================
public sealed class PlatformLicenceNoticeHandler : IPlatformOutboxHandler
{
    private readonly IPlatformTenantRepository _tenants;

    private readonly IPlatformSubscriptionMailer _mailer;

    public PlatformLicenceNoticeHandler(IPlatformTenantRepository tenants, IPlatformSubscriptionMailer mailer)
    {
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _mailer = mailer ?? throw new ArgumentNullException(nameof(mailer));
    }

    public string MessageType => PlatformMessageTypes.LicenceNotice;

    public async Task HandleAsync(PlatformOutboxMessage message, CancellationToken cancellationToken)
    {
        PlatformLicenceNotice notice = PlatformOutboxWriter.Read<PlatformLicenceNotice>(message);

        if (await _tenants.GetAsync(notice.PlatformTenantId, cancellationToken) is not { Contacts.Count: > 0 } tenant)
        {
            return;
        }

        await _mailer.SendLicenceNoticeAsync(
            tenant,
            tenant.ContactFor(PlatformTenantContactRole.Owner),
            notice.Kind,
            notice.InUse,
            notice.Limit,
            notice.Licences,
            notice.DateUtc,
            cancellationToken);
    }
}
