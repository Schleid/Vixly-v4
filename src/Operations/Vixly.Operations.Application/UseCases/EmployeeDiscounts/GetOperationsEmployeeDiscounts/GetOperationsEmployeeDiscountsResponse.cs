using Vixly.Operations.Application.EmployeeDiscounts;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.EmployeeDiscounts.GetOperationsEmployeeDiscounts;

// =========================================================
// FILE: GetOperationsEmployeeDiscountsResponse.cs
//
// PURPOSE:
// The employee discounts page: on or off, the levels, and each employee’s (owner, 2026-11-05, E-1 to E-3).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsEmployeeDiscountsResponse
{
    private GetOperationsEmployeeDiscountsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public bool On { get; private init; }

    public IReadOnlyList<Vixly.Operations.Domain.EmployeeDiscounts.OperationsEmployeeDiscountLevel> Levels { get; private init; } = Array.Empty<Vixly.Operations.Domain.EmployeeDiscounts.OperationsEmployeeDiscountLevel>();

    public IReadOnlyList<OperationsEmployeeDiscountRow> Employees { get; private init; } = Array.Empty<OperationsEmployeeDiscountRow>();

    public IReadOnlyList<OperationsEmployeeChoice> Staff { get; private init; } = Array.Empty<OperationsEmployeeChoice>();

    public string CurrencyCode { get; private init; } = string.Empty;

    public static GetOperationsEmployeeDiscountsResponse Success(bool on, IReadOnlyList<Vixly.Operations.Domain.EmployeeDiscounts.OperationsEmployeeDiscountLevel> levels, IReadOnlyList<OperationsEmployeeDiscountRow> employees, IReadOnlyList<OperationsEmployeeChoice> staff, string currencyCode) => new() { Succeeded = true, On = on, Levels = levels, Employees = employees, Staff = staff, CurrencyCode = currencyCode };

    public static GetOperationsEmployeeDiscountsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsEmployeeDiscountsResponse { Error = error };
    }
}
