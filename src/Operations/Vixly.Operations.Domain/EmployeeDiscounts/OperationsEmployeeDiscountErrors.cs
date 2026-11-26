using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Domain.EmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeDiscountErrors.cs
//
// PURPOSE:
// Error codes of employee discounts (owner, 2026-11-05, E-1 to E-10).
//
// RESPONSIBILITIES:
// - Name every refusal
//
// IMPORTANT NOTES:
// - Codes, never text (L-1)
// =========================================================
public static class OperationsEmployeeDiscountErrors
{
    public static Error LevelInvalid { get; } = Error.Create("ops.employee_discounts.level_invalid");

    public static Error LevelNotFound { get; } = Error.Create("ops.employee_discounts.level_not_found");

    public static Error CustomerNotFound { get; } = Error.Create("ops.employee_discounts.customer_not_found");

    public static Error CustomerTaken { get; } = Error.Create("ops.employee_discounts.customer_taken");

    public static Error OwnLevel { get; } = Error.Create("ops.employee_discounts.own_level");

    public static Error OwnAccount { get; } = Error.Create("ops.employee_discounts.own_account");

    public static Error Off { get; } = Error.Create("ops.employee_discounts.off");
}
