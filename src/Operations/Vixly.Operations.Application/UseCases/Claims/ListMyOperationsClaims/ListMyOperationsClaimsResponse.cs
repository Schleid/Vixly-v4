using Vixly.Operations.Domain.Claims;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.ListMyOperationsClaims;

// =========================================================
// FILE: ListMyOperationsClaimsResponse.cs
//
// PURPOSE:
// The customer's claims on the portal, the newest first (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListMyOperationsClaimsResponse
{
    private ListMyOperationsClaimsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsClaim> Claims { get; private init; } = Array.Empty<OperationsClaim>();

    public bool MayOpen { get; private init; }

    // Each claim's shipment number, by shipment.
    public IReadOnlyDictionary<Guid, string> ShipmentNumbers { get; private init; } = new Dictionary<Guid, string>();

    public static ListMyOperationsClaimsResponse Success(IReadOnlyList<OperationsClaim> claims, bool mayOpen, IReadOnlyDictionary<Guid, string> shipmentNumbers)
    {
        return new ListMyOperationsClaimsResponse { Succeeded = true, Claims = claims, MayOpen = mayOpen, ShipmentNumbers = shipmentNumbers };
    }

    public static ListMyOperationsClaimsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListMyOperationsClaimsResponse { Error = error };
    }
}
