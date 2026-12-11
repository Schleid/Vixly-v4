using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformSubscriptionMailer.cs
//
// PURPOSE:
// Sends subscription notices to tenant contacts.
//
// RESPONSIBILITIES:
// - Tell a contact that the price of their next period goes up (D-S13)
//
// IMPORTANT NOTES:
// - Written in the tenant language; amounts before tax
// =========================================================
public interface IPlatformSubscriptionMailer
{
    Task SendPriceIncreaseAsync(
        PlatformTenant tenant,
        PlatformTenantContact recipient,
        string planName,
        PlatformSubscriptionTerm term,
        decimal currentAmount,
        decimal newAmount,
        string currencyCode,
        DateTimeOffset effectiveUtc,
        CancellationToken cancellationToken);

    // 7 days before an annual renewal charged to a saved card; statementWording is null when not set.
    Task SendRenewalReminderAsync(
        PlatformTenant tenant,
        PlatformTenantContact recipient,
        string planName,
        DateTimeOffset renewsUtc,
        string cardBrand,
        string cardLast4,
        string? statementWording,
        CancellationToken cancellationToken);

    // Owner, 2026-11-19 (P-5, P-10, P-11): to the owner contact.
    Task SendLicenceNoticeAsync(
        PlatformTenant tenant,
        PlatformTenantContact recipient,
        Vixly.Platform.Application.Messaging.PlatformLicenceNoticeKind kind,
        int inUse,
        int limit,
        int licences,
        DateTimeOffset dateUtc,
        CancellationToken cancellationToken);
}
