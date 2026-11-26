namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsInterestCharge.cs
//
// PURPOSE:
// One charge on a credit account as interest sees it (credit accounts, owner, 2026-11-11, A-8).
//
// RESPONSIBILITIES:
// - Carry the due date and what was still owed on it at the end of each day
//
// IMPORTANT NOTES:
// - Interest is never counted on interest
// =========================================================
public sealed record OperationsInterestCharge(DateOnly DueOn, Func<DateOnly, decimal> OwedAtEndOf);
