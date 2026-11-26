namespace Vixly.Operations.Application.UseCases.Claims.PrepareMyOperationsClaim;

// =========================================================
// FILE: PrepareMyOperationsClaimRequest.cs
//
// PURPOSE:
// The form to open a claim on one of the customer's shipments: the shipment and its parcels (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class PrepareMyOperationsClaimRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public Guid ShipmentId { get; init; }

}
