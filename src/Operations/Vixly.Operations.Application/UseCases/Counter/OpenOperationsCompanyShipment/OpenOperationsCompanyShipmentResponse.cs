using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Counter.OpenOperationsCompanyShipment;

// =========================================================
// FILE: OpenOperationsCompanyShipmentResponse.cs
//
// PURPOSE:
// The company's own account, to send a company shipment from (owner, 2026-11-05, C-1).
//
// RESPONSIBILITIES:
// - Carry the account, or why it was refused
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class OpenOperationsCompanyShipmentResponse
{
    private OpenOperationsCompanyShipmentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid CustomerId { get; private init; }

    public static OpenOperationsCompanyShipmentResponse Success(Guid customerId) => new() { Succeeded = true, CustomerId = customerId };

    public static OpenOperationsCompanyShipmentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new OpenOperationsCompanyShipmentResponse { Error = error };
    }
}
