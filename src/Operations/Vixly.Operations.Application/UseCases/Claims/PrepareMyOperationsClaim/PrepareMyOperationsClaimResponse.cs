using Vixly.Operations.Domain.Claims;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.PrepareMyOperationsClaim;

// =========================================================
// FILE: PrepareMyOperationsClaimResponse.cs
//
// PURPOSE:
// The form to open a claim on one of the customer's shipments: the shipment and its parcels (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class PrepareMyOperationsClaimResponse
{
    private PrepareMyOperationsClaimResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Vixly.Operations.Domain.Shipments.OperationsShipment? Shipment { get; private init; }

    public IReadOnlyList<Vixly.Operations.Domain.Tracking.OperationsParcel> Parcels { get; private init; } = Array.Empty<Vixly.Operations.Domain.Tracking.OperationsParcel>();

    public static PrepareMyOperationsClaimResponse Success(Vixly.Operations.Domain.Shipments.OperationsShipment shipment, IReadOnlyList<Vixly.Operations.Domain.Tracking.OperationsParcel> parcels)
    {
        return new PrepareMyOperationsClaimResponse { Succeeded = true, Shipment = shipment, Parcels = parcels };
    }

    public static PrepareMyOperationsClaimResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new PrepareMyOperationsClaimResponse { Error = error };
    }
}
