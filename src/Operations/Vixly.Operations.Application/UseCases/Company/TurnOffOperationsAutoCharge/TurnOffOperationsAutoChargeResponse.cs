using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Company.TurnOffOperationsAutoCharge;

// =========================================================
// FILE: TurnOffOperationsAutoChargeResponse.cs
//
// PURPOSE:
// The result of: the company's Owner turns off automatic charging of the saved card; invoices are then paid by link (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class TurnOffOperationsAutoChargeResponse
{
    private TurnOffOperationsAutoChargeResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static TurnOffOperationsAutoChargeResponse Success()
    {
        return new TurnOffOperationsAutoChargeResponse { Succeeded = true };
    }

    public static TurnOffOperationsAutoChargeResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new TurnOffOperationsAutoChargeResponse { Error = error };
    }
}
