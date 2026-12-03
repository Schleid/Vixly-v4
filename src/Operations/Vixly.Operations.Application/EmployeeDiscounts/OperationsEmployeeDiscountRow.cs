namespace Vixly.Operations.Application.EmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeDiscountRow.cs
//
// PURPOSE:
// An employee with a discount, as the administrators’ page lists them (owner, 2026-11-05, E-3, E-6).
//
// RESPONSIBILITIES:
// - Carry the employee, their own account, their level and the month’s use against the cap
//
// IMPORTANT NOTES:
// - Names and codes only
// =========================================================
public sealed record OperationsEmployeeDiscountRow(Guid UserId, string Employee, bool Active, string? CustomerCode, string Customer, Guid LevelId, string Level, decimal Used, decimal Cap);
