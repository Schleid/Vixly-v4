using Vixly.Platform.Domain.Subscriptions;

namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageFilter.cs
//
// PURPOSE:
// The range and the filters of the Usage page, checked (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the range, the trial filters, the plan, the subscription status and the country
//
// IMPORTANT NOTES:
// - Built by PlatformUsageFilters from the request; the page and the CSV export use the same
// =========================================================
public sealed record PlatformUsageFilter(
    DateOnly From,
    DateOnly To,
    bool TrialOnly,
    bool TrialEndingSoon,
    Guid? PlatformPlanId,
    PlatformSubscriptionStatus? Status,
    string? CountryCode,
    string? Search);
