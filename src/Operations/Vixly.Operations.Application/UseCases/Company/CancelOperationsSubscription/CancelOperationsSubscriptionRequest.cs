namespace Vixly.Operations.Application.UseCases.Company.CancelOperationsSubscription;

// =========================================================
// FILE: CancelOperationsSubscriptionRequest.cs
//
// PURPOSE:
// The company's Owner cancels the subscription by itself: it ends at the end of the period, or at once during a trial (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class CancelOperationsSubscriptionRequest
{
    // The second factor (authenticator code, or the password when the company allows it).
    public string Code { get; init; } = string.Empty;

    public string? Reason { get; init; }
}
