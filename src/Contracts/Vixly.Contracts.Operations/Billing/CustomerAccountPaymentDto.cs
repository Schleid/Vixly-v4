namespace Vixly.Contracts.Operations.Billing;

// =========================================================
// FILE: CustomerAccountPaymentDto.cs
//
// PURPOSE:
// A payment on the customer's own credit account, for the portal.
//
// RESPONSIBILITIES:
// - Carry the receipt, the day, the amount and whether it waits for the company to confirm it
//
// IMPORTANT NOTES:
// - Credit accounts (owner, 2026-11-11, section 6)
// =========================================================
public sealed record CustomerAccountPaymentDto(Guid AccountPaymentId, string Number, DateOnly TakenOn, decimal Amount, bool Waiting);
