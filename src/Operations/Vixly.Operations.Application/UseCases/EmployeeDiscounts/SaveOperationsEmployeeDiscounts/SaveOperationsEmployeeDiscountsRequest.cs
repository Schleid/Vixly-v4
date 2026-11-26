namespace Vixly.Operations.Application.UseCases.EmployeeDiscounts.SaveOperationsEmployeeDiscounts;

// =========================================================
// FILE: SaveOperationsEmployeeDiscountsRequest.cs
//
// PURPOSE:
// A change to employee discounts (owner, 2026-11-05, E-1 to E-3): switch them, add or change a level, retire one, give or take back an employee’s.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsEmployeeDiscountsRequest
{
    public OperationsEmployeeDiscountChange Change { get; init; }

    public bool On { get; init; }

    // A level: none to add one.
    public Guid? LevelId { get; init; }

    public string? Name { get; init; }

    public decimal Percent { get; init; }

    public decimal MonthlyCap { get; init; }

    // An employee and the code of their own customer account.
    public Guid? UserId { get; init; }

    public string? CustomerCode { get; init; }
}
