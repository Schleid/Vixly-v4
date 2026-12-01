namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformTenantStanding.cs
//
// PURPOSE:
// Where a company stands, as Control shows it: its account first, then its subscription (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Name each standing (PlatformTenantStandings works it out)
//
// IMPORTANT NOTES:
// - Shown and filtered only: the account status and the subscription status stay stored apart
// - An open account with no subscription at all (before plans) stands Active; one whose subscription ended stands SubscriptionEnded
// =========================================================
public enum PlatformTenantStanding
{
    Draft = 0,
    PendingActivation = 1,
    Active = 2,
    Suspended = 3,
    Deactivated = 4,
    Banned = 5,
    Trialing = 6,
    PendingPayment = 7,
    PastDue = 8,
    BlockedForNonPayment = 9,
    SubscriptionEnded = 10
}
