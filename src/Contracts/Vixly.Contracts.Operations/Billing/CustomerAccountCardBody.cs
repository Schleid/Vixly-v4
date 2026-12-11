namespace Vixly.Contracts.Operations.Billing;

// =========================================================
// FILE: CustomerAccountCardBody.cs
//
// PURPOSE:
// The customer pays its credit account by card.
//
// RESPONSIBILITIES:
// - Carry the amount and where Stripe sends the customer back
//
// IMPORTANT NOTES:
// - Credit accounts (owner, 2026-11-11, section 6)
// =========================================================
public sealed record CustomerAccountCardBody(decimal Amount, string ReturnUrlPrefix);
