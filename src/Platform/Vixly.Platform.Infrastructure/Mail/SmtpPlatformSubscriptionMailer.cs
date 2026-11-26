using System.Globalization;
using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Localization;

namespace Vixly.Platform.Infrastructure.Mail;

// =========================================================
// FILE: SmtpPlatformSubscriptionMailer.cs
//
// PURPOSE:
// Sends subscription notices by email (D-S13).
//
// RESPONSIBILITIES:
// - Write the price-increase notice in the tenant language and send it
//
// IMPORTANT NOTES:
// - Amounts are before tax and shown with the plan currency
// - Never carries internal notes or reasons
// =========================================================
public sealed class SmtpPlatformSubscriptionMailer : IPlatformSubscriptionMailer
{
    private readonly PlatformMailSender _sender;

    public SmtpPlatformSubscriptionMailer(PlatformMailSender sender)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }

    public Task SendPriceIncreaseAsync(
        PlatformTenant tenant,
        PlatformTenantContact recipient,
        string planName,
        PlatformSubscriptionTerm term,
        decimal currentAmount,
        decimal newAmount,
        string currencyCode,
        DateTimeOffset effectiveUtc,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(recipient);

        CultureInfo culture = CultureInfo.GetCultureInfo(tenant.DefaultLanguage.Value);

        return _sender.SendAsync(
            recipient.Email.Value,
            recipient.Name,
            tenant.DefaultLanguage,
            text => (
                VixlyText.Format(text, "email.price_increase.subject", "plan", planName),
                VixlyText.Format(
                    text,
                    "email.price_increase.body",
                    new Dictionary<string, object>(StringComparer.Ordinal)
                    {
                        ["name"] = recipient.Name,
                        ["company"] = tenant.Company.DisplayName,
                        ["plan"] = planName,
                        ["term"] = text[term == PlatformSubscriptionTerm.Annual ? "ui.subscriptions.term.annual" : "ui.subscriptions.term.monthly"].Value,
                        ["current"] = currentAmount.ToString("N2", culture) + " " + currencyCode,
                        ["new"] = newAmount.ToString("N2", culture) + " " + currencyCode,
                        ["date"] = effectiveUtc.UtcDateTime.ToString("D", culture),
                        ["support"] = _sender.SupportAddress
                    })),
            cancellationToken);
    }

    public Task SendRenewalReminderAsync(
        PlatformTenant tenant,
        PlatformTenantContact recipient,
        string planName,
        DateTimeOffset renewsUtc,
        string cardBrand,
        string cardLast4,
        string? statementWording,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(recipient);

        CultureInfo culture = CultureInfo.GetCultureInfo(tenant.DefaultLanguage.Value);

        return _sender.SendAsync(
            recipient.Email.Value,
            recipient.Name,
            tenant.DefaultLanguage,
            text => (
                VixlyText.Format(text, "email.renewal_reminder.subject", "plan", planName),
                VixlyText.Format(
                    text,
                    "email.renewal_reminder.body",
                    new Dictionary<string, object>(StringComparer.Ordinal)
                    {
                        ["name"] = recipient.Name,
                        ["company"] = tenant.Company.DisplayName,
                        ["plan"] = planName,
                        ["date"] = renewsUtc.UtcDateTime.ToString("D", culture),
                        ["brand"] = cardBrand,
                        ["last4"] = cardLast4,
                        ["support"] = _sender.SupportAddress
                    })
                    + (statementWording is null ? string.Empty : "\n\n" + VixlyText.Format(text, "email.renewal_reminder.statement", "wording", statementWording))),
            cancellationToken);
    }

    public Task SendLicenceNoticeAsync(
        PlatformTenant tenant,
        PlatformTenantContact recipient,
        PlatformLicenceNoticeKind kind,
        int inUse,
        int limit,
        int licences,
        DateTimeOffset dateUtc,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(recipient);

        CultureInfo culture = CultureInfo.GetCultureInfo(tenant.DefaultLanguage.Value);
        string key = kind switch
        {
            PlatformLicenceNoticeKind.ChangeDropped => "email.licence_notice.change_dropped",
            PlatformLicenceNoticeKind.TrueUp => "email.licence_notice.true_up",
            _ => "email.licence_notice.over_limit"
        };

        return _sender.SendAsync(
            recipient.Email.Value,
            recipient.Name,
            tenant.DefaultLanguage,
            text => (
                text[key + ".subject"].Value,
                VixlyText.Format(
                    text,
                    key + ".body",
                    new Dictionary<string, object>(StringComparer.Ordinal)
                    {
                        ["name"] = recipient.Name,
                        ["company"] = tenant.Company.DisplayName,
                        ["inUse"] = inUse.ToString(culture),
                        ["limit"] = limit.ToString(culture),
                        ["licences"] = licences.ToString(culture),
                        ["extra"] = Math.Max(0, inUse - limit).ToString(culture),
                        ["date"] = dateUtc.UtcDateTime.ToString("D", culture),
                        ["support"] = _sender.SupportAddress
                    })),
            cancellationToken);
    }
}
