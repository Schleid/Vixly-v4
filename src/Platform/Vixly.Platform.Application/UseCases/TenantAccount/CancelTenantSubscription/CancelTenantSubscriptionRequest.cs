namespace Vixly.Platform.Application.UseCases.TenantAccount.CancelTenantSubscription;

// =========================================================
// FILE: CancelTenantSubscriptionRequest.cs
//
// PURPOSE:
// The company's Owner cancels its subscription by itself: at the end of the period, or at once for a trial or an unpaid start (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class CancelTenantSubscriptionRequest
{
    // Optional words from the Owner; a fixed reason is recorded when empty.
    public string? Reason { get; init; }
}
