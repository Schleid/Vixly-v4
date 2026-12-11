using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformUsageRow.cs
//
// PURPOSE:
// One company on the Usage page for a range (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry only what recognises the company (name, code, country, plan, status, trial end) and its counts
//
// IMPORTANT NOTES:
// - Nothing else from the company records: no contact, address, billing or legal detail (owner, 2026-12-09)
// - First and Last are the first and last days reported in the range; the sums add up the days reported
// - The subscription and the latest staff sign-in serve the trial emails (4.0.326)
// =========================================================
public sealed record PlatformUsageRow(
    Guid PlatformTenantId,
    string TenantCode,
    string TenantName,
    string CountryCode,
    PlatformTenantStatus TenantStatus,
    DateTimeOffset TenantCreatedUtc,
    Guid? PlatformPlanId,
    string? PlanName,
    PlatformSubscriptionStatus? SubscriptionStatus,
    DateTimeOffset? TrialEndsUtc,
    DateTimeOffset? SubscriptionEndedUtc,
    PlatformUsageFigures? First,
    PlatformUsageFigures? Last,
    int? NewCustomers,
    int Shipments,
    int DaysReported,
    Guid? PlatformSubscriptionId = null,
    DateTimeOffset? LastStaffSignInUtc = null);
