namespace Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccountByCard;

// =========================================================
// FILE: PayMyOperationsAccountByCardRequest.cs
//
// PURPOSE:
// The customer pays its credit account by card on the portal (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class PayMyOperationsAccountByCardRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    // Where Stripe sends the customer back: the portal's card page, followed by the charge's id.
    public string ReturnUrlPrefix { get; init; } = string.Empty;
}
