using System.Globalization;
using System.Text;
using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Localization;

namespace Vixly.Platform.Infrastructure.Mail;

// =========================================================
// FILE: SmtpPlatformCompanyDataMailer.cs
//
// PURPOSE:
// Sends the emails about a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Write the email in the company’s language from PlatformText
//
// IMPORTANT NOTES:
// - Dates in the company’s language; the support address comes from the mail settings
// =========================================================
internal sealed class SmtpPlatformCompanyDataMailer : IPlatformCompanyDataMailer
{
    private readonly PlatformMailSender _sender;

    public SmtpPlatformCompanyDataMailer(PlatformMailSender sender)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }

    public Task SendAsync(PlatformTenant tenant, PlatformTenantContact recipient, PlatformCompanyDataMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(mail);

        CultureInfo culture = CultureInfo.GetCultureInfo(tenant.DefaultLanguage.Value);
        string kind = mail.Kind == PlatformCompanyDataNoticeKind.Closed ? "closed" : "reminder";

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
                    ["closed"] = mail.ClosedUtc.UtcDateTime.ToString("D", culture),
                    ["deleteOn"] = mail.DeleteOnUtc.UtcDateTime.ToString("D", culture),
                    ["exportUntil"] = mail.ExportUntilUtc?.UtcDateTime.ToString("D", culture) ?? string.Empty,
                    ["limit"] = mail.LimitUtc.UtcDateTime.ToString("D", culture),
                    ["amount"] = mail.Owed ?? string.Empty
                };
                StringBuilder body = new();
                body.AppendLine(VixlyText.Format(text, $"email.company_data.{kind}.body", values));

                if (mail.Kind == PlatformCompanyDataNoticeKind.Closed && mail.ExportUntilUtc is not null)
                {
                    body.AppendLine();
                    body.AppendLine(VixlyText.Format(text, "email.company_data.export", values));
                }

                if (mail.Owed is not null)
                {
                    body.AppendLine();
                    body.AppendLine(VixlyText.Format(text, "email.company_data.owed", values));
                }

                body.AppendLine();
                body.Append(VixlyText.Format(text, "email.company_data.closing", "support", _sender.SupportAddress));
                return (VixlyText.Format(text, $"email.company_data.{kind}.subject", values), body.ToString());
            },
            cancellationToken);
    }
}
