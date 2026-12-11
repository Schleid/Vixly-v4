using System.Globalization;
using System.Text;
using Microsoft.Extensions.Options;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Infrastructure.Hosting;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Localization;

namespace Vixly.Platform.Infrastructure.Mail;

// =========================================================
// FILE: SmtpPlatformUsageMailer.cs
//
// PURPOSE:
// Sends the trial emails to the Control staff who chose them (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Write the weekly summary (one line per company in trial) and each alert, in the reader's language
// - Link only to the Usage page, filtered on the company's code
//
// IMPORTANT NOTES:
// - Text comes from PlatformText (L-10): email.usage_weekly.*, email.usage_going_cold.*, email.usage_ending_soon.*,
//   email.usage_first_shipment.*, email.usage_customers.* and the shared email.usage_line.*
// - Numbers only: no names of people, no contacts, no amounts
// =========================================================
public sealed class SmtpPlatformUsageMailer : IPlatformUsageMailer
{
    private readonly PlatformMailSender _sender;

    private readonly PlatformHostingOptions _hosting;

    public SmtpPlatformUsageMailer(PlatformMailSender sender, IOptions<PlatformHostingOptions> hosting)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _hosting = hosting?.Value ?? throw new ArgumentNullException(nameof(hosting));
    }

    public Task SendWeeklySummaryAsync(PlatformPermissionHolderItem recipient, IReadOnlyList<PlatformUsageAlertLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(lines);

        LanguageCode language = Language(recipient);
        CultureInfo culture = CultureInfo.GetCultureInfo(language.Value);

        return _sender.SendAsync(
            recipient.Email,
            recipient.FirstName + " " + recipient.LastName,
            language,
            text =>
            {
                StringBuilder list = new();

                foreach (PlatformUsageAlertLine line in lines)
                {
                    list.Append(Line(text, line, culture)).Append("\n\n");
                }

                return (
                    VixlyText.Format(text, "email.usage_weekly.subject", "count", lines.Count),
                    VixlyText.Format(text, "email.usage_weekly.body", new Dictionary<string, object>(StringComparer.Ordinal)
                    {
                        ["name"] = recipient.FirstName,
                        ["count"] = lines.Count,
                        ["companies"] = list.ToString().TrimEnd(),
                        ["link"] = Link(null)
                    }));
            },
            cancellationToken);
    }

    public Task SendAlertAsync(PlatformPermissionHolderItem recipient, string kind, PlatformUsageAlertLine line, int threshold, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        ArgumentNullException.ThrowIfNull(line);

        LanguageCode language = Language(recipient);
        CultureInfo culture = CultureInfo.GetCultureInfo(language.Value);
        string key = "email.usage_" + kind;

        return _sender.SendAsync(
            recipient.Email,
            recipient.FirstName + " " + recipient.LastName,
            language,
            text => (
                VixlyText.Format(text, key + ".subject", "company", line.TenantName),
                VixlyText.Format(text, key + ".body", new Dictionary<string, object>(StringComparer.Ordinal)
                {
                    ["name"] = recipient.FirstName,
                    ["company"] = line.TenantName,
                    ["code"] = line.TenantCode,
                    ["threshold"] = threshold,
                    ["date"] = line.TrialEnds?.ToString("D", culture) ?? "-",
                    ["days"] = line.DaysLeft ?? 0,
                    ["last"] = line.LastSignIn?.ToString("D", culture) ?? text["email.usage_line.never"].Value,
                    ["card"] = text[line.CardSaved == true ? "email.usage_line.card_saved" : "email.usage_line.no_card"].Value,
                    ["counts"] = Line(text, line, culture),
                    ["link"] = Link(line.TenantCode)
                })),
            cancellationToken);
    }

    private static string Line(Microsoft.Extensions.Localization.IStringLocalizer text, PlatformUsageAlertLine line, CultureInfo culture) =>
        VixlyText.Format(text, "email.usage_line.company", new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["company"] = line.TenantName,
            ["code"] = line.TenantCode,
            ["days"] = line.DaysLeft ?? 0,
            ["staff"] = line.Staff,
            ["active"] = line.ActiveStaff30,
            ["customers"] = line.Customers?.ToString("N0", culture) ?? "-",
            ["new"] = line.NewCustomers?.ToString("N0", culture) ?? "-",
            ["shipments"] = line.Shipments.ToString("N0", culture),
            ["flag"] = line.Flagged ? text["email.usage_line.flag"].Value : string.Empty
        }).TrimEnd();

    private static LanguageCode Language(PlatformPermissionHolderItem recipient) =>
        LanguageCode.TryCreate(recipient.Language, out LanguageCode? parsed) ? parsed : LanguageCode.Default;

    private string Link(string? code) =>
        _hosting.ConsoleBaseUrl.TrimEnd('/') + "/usage" + (code is null ? "?trial=true" : "?trial=true&q=" + Uri.EscapeDataString(code));
}
