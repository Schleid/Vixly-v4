namespace Vixly.Operations.Domain.EmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeDiscountLimits.cs
//
// PURPOSE:
// The bounds of employee discount levels (owner, 2026-11-05, E-2).
//
// RESPONSIBILITIES:
// - Name the limits once
//
// IMPORTANT NOTES:
// - Percent above 0 and at most 100; a monthly cap above 0 in the company's currency
// =========================================================
public static class OperationsEmployeeDiscountLimits
{
    public const int NameMaxLength = 40;

    public const int MaxLevels = 20;

    public const decimal MaxCap = 1_000_000m;
}
