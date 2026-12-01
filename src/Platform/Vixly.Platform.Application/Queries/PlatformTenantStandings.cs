using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformTenantStandings.cs
//
// PURPOSE:
// Works out where a company stands: its account first, then its subscription (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Give the order of the Status filter
// - Map the account status and the current subscription to a standing
//
// IMPORTANT NOTES:
// - PlatformTenantQueries applies the same rule in SQL for the filter
// =========================================================
public static class PlatformTenantStandings
{
    // The order of the Status filter: the account's own states, then the subscription's, worst last.
    public static IReadOnlyList<PlatformTenantStanding> All { get; } = new[]
    {
        PlatformTenantStanding.Active, PlatformTenantStanding.Trialing, PlatformTenantStanding.PendingPayment, PlatformTenantStanding.PastDue,
        PlatformTenantStanding.BlockedForNonPayment, PlatformTenantStanding.SubscriptionEnded, PlatformTenantStanding.Draft, PlatformTenantStanding.PendingActivation,
        PlatformTenantStanding.Suspended, PlatformTenantStanding.Deactivated, PlatformTenantStanding.Banned
    };

    public static PlatformTenantStanding Of(PlatformTenantStatus account, PlatformSubscriptionStatus? current, bool hadSubscription) => account switch
    {
        PlatformTenantStatus.Draft => PlatformTenantStanding.Draft,
        PlatformTenantStatus.PendingActivation => PlatformTenantStanding.PendingActivation,
        PlatformTenantStatus.Suspended => PlatformTenantStanding.Suspended,
        PlatformTenantStatus.Deactivated => PlatformTenantStanding.Deactivated,
        PlatformTenantStatus.Banned => PlatformTenantStanding.Banned,
        _ => current switch
        {
            PlatformSubscriptionStatus.Trialing => PlatformTenantStanding.Trialing,
            PlatformSubscriptionStatus.PendingPayment => PlatformTenantStanding.PendingPayment,
            PlatformSubscriptionStatus.PastDue => PlatformTenantStanding.PastDue,
            PlatformSubscriptionStatus.BlockedForNonPayment => PlatformTenantStanding.BlockedForNonPayment,
            PlatformSubscriptionStatus.Suspended => PlatformTenantStanding.Suspended,
            null when hadSubscription => PlatformTenantStanding.SubscriptionEnded,
            _ => PlatformTenantStanding.Active
        }
    };
}
