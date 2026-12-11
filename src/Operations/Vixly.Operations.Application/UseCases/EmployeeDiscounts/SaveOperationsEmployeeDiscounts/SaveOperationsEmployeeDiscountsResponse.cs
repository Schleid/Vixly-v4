using Vixly.Operations.Application.EmployeeDiscounts;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.EmployeeDiscounts.SaveOperationsEmployeeDiscounts;

// =========================================================
// FILE: SaveOperationsEmployeeDiscountsResponse.cs
//
// PURPOSE:
// The outcome of a change to employee discounts (owner, 2026-11-05).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class SaveOperationsEmployeeDiscountsResponse
{
    private SaveOperationsEmployeeDiscountsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static SaveOperationsEmployeeDiscountsResponse Success() => new() { Succeeded = true };

    public static SaveOperationsEmployeeDiscountsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new SaveOperationsEmployeeDiscountsResponse { Error = error };
    }
}
