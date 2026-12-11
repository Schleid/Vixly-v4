using System.Globalization;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.UseCases.Compliance;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Localization;

namespace Vixly.Platform.Infrastructure.Mail;

// =========================================================
// FILE: SmtpPlatformComplianceMailer.cs
//
// PURPOSE:
// Sends the legal team's notices to a company's owner (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Compose email.legal.<kind> in the company's language and send it through Vixly's mail server
//
// IMPORTANT NOTES:
// - Values come composed from the handler; text keys in Texts are put in the company's language
// =========================================================
internal sealed class SmtpPlatformComplianceMailer : IPlatformComplianceMailer
{
    private readonly PlatformMailSender _sender;

    public SmtpPlatformComplianceMailer(PlatformMailSender sender)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }

    public Task SendAsync(PlatformTenant tenant, PlatformTenantContact recipient, PlatformComplianceMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(mail);

        return _sender.SendAsync(
            recipient.Email.Value,
            recipient.Name,
            tenant.DefaultLanguage,
            text =>
            {
                Dictionary<string, object> values = new(StringComparer.Ordinal)
                {
                    ["name"] = recipient.Name,
                    ["company"] = tenant.Company.DisplayName,
                    ["support"] = _sender.SupportAddress
                };

                foreach ((string key, string value) in mail.Values)
                {
                    values[key] = value;
                }

                foreach ((string key, string textKey) in mail.Texts)
                {
                    values[key] = text[textKey].Value;
                }

                return (VixlyText.Format(text, $"email.legal.{mail.Kind}.subject", values), VixlyText.Format(text, $"email.legal.{mail.Kind}.body", values));
            },
            cancellationToken);
    }
}
