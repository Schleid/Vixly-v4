namespace Vixly.Operations.Application.UseCases.Collections.ReceiveOperationsDoorPickup;

// =========================================================
// FILE: ReceiveOperationsDoorPickupRequest.cs
//
// PURPOSE:
// Goods picked up at a sender’s address are in at the warehouse (door pickup design 2026-12-01, section 4.7).
//
// RESPONSIBILITIES:
// - Name the pickup, and the portal for the email
//
// IMPORTANT NOTES:
// - Staff then add the pieces to the shipment at the counter
// =========================================================
public sealed class ReceiveOperationsDoorPickupRequest
{
    public Guid RequestId { get; init; }

    public string? PortalSlug { get; init; }
}
