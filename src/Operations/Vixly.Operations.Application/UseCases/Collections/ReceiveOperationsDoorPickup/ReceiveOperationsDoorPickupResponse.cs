using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.ReceiveOperationsDoorPickup;

// =========================================================
// FILE: ReceiveOperationsDoorPickupResponse.cs
//
// PURPOSE:
// The answer to a door pickup received.
//
// RESPONSIBILITIES:
// - Say whether it succeeded, with what or why not
//
// IMPORTANT NOTES:
// - Built only by its use case
// =========================================================
public sealed class ReceiveOperationsDoorPickupResponse
{
    private ReceiveOperationsDoorPickupResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid ShipmentId { get; private init; }

    public static ReceiveOperationsDoorPickupResponse Success(Guid shipmentId)
    {
        return new ReceiveOperationsDoorPickupResponse { Succeeded = true, ShipmentId = shipmentId };
    }

    public static ReceiveOperationsDoorPickupResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ReceiveOperationsDoorPickupResponse { Error = error };
    }
}
