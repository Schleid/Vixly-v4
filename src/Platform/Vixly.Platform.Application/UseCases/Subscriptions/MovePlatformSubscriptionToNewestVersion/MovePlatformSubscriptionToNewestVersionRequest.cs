namespace Vixly.Platform.Application.UseCases.Subscriptions.MovePlatformSubscriptionToNewestVersion;

// =========================================================
// FILE: MovePlatformSubscriptionToNewestVersionRequest.cs
//
// PURPOSE:
// Gives a company its plan's newest version's modules and limits now, before renewal; the price stays the period's (owner, 2026-12-10).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class MovePlatformSubscriptionToNewestVersionRequest
{
    public Guid PlatformTenantId { get; init; }

    public string Reason { get; init; } = string.Empty;
}
