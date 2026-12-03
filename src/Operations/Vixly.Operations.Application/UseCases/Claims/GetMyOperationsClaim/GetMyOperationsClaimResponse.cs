using Vixly.Operations.Domain.Claims;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.GetMyOperationsClaim;

// =========================================================
// FILE: GetMyOperationsClaimResponse.cs
//
// PURPOSE:
// One of the customer's claims: what it claims, its step, the messages, its files and the decision (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetMyOperationsClaimResponse
{
    private GetMyOperationsClaimResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsClaim? Claim { get; private init; }

    public Vixly.Operations.Domain.Shipments.OperationsShipment? Shipment { get; private init; }

    public IReadOnlyList<Vixly.Operations.Domain.Tracking.OperationsParcel> Parcels { get; private init; } = Array.Empty<Vixly.Operations.Domain.Tracking.OperationsParcel>();

    public static GetMyOperationsClaimResponse Success(OperationsClaim claim, Vixly.Operations.Domain.Shipments.OperationsShipment? shipment, IReadOnlyList<Vixly.Operations.Domain.Tracking.OperationsParcel> parcels)
    {
        return new GetMyOperationsClaimResponse { Succeeded = true, Claim = claim, Shipment = shipment, Parcels = parcels };
    }

    public static GetMyOperationsClaimResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetMyOperationsClaimResponse { Error = error };
    }
}
