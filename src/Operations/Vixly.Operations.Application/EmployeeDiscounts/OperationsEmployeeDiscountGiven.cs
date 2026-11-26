namespace Vixly.Operations.Application.EmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeDiscountGiven.cs
//
// PURPOSE:
// The employee discount an invoice was given (owner, 2026-11-05, E-5, E-6).
//
// RESPONSIBILITIES:
// - Carry whose, the level's name and percent, the amount and whether the cap cut it
//
// IMPORTANT NOTES:
// - Written on the invoice as it was; never added to an issued invoice afterwards
// =========================================================
public sealed record OperationsEmployeeDiscountGiven(Guid UserId, string Level, decimal Percent, decimal Amount, bool Capped);
