namespace Vixly.Operations.Application.UseCases.EmployeeDiscounts.SaveOperationsEmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeDiscountChange.cs
//
// PURPOSE:
// What a change to employee discounts does (owner, 2026-11-05, E-1 to E-3).
//
// RESPONSIBILITIES:
// - Name the changes
//
// IMPORTANT NOTES:
// - Stored nowhere: a request field only
// =========================================================
public enum OperationsEmployeeDiscountChange
{
    Switch = 1,
    SaveLevel = 2,
    RetireLevel = 3,
    Give = 4,
    TakeBack = 5
}
