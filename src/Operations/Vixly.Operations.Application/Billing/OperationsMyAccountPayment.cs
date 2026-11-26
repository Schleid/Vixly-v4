namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsMyAccountPayment.cs
//
// PURPOSE:
// A payment on the customer's own credit account, as the portal lists it (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - Carry the receipt, the date, the amount and whether it waits for the company to confirm it
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record OperationsMyAccountPayment(Guid Id, string Number, DateTimeOffset TakenUtc, decimal Total, bool Waiting);
