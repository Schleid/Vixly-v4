namespace Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop;

// =========================================================
// FILE: RecordOperationsPickupStopRequest.cs
//
// PURPOSE:
// A door pickup stop recorded by the driver or from the run sheet (door pickup design 2026-12-01, section 4.6).
//
// RESPONSIBILITIES:
// - Carry the outcome: picked up (sender, pieces, proofs) or missed (reason, note)
//
// IMPORTANT NOTES:
// - The proof files travel as bytes; the use case checks them
// =========================================================
public sealed class RecordOperationsPickupStopRequest
{
    public Guid RouteId { get; init; }

    public Guid StopId { get; init; }

    public bool PickedUp { get; init; }

    public string? SenderName { get; init; }

    public int Pieces { get; init; }

    public byte[]? Signature { get; init; }

    public byte[]? Photo { get; init; }

    public string? Reason { get; init; }

    public string? Note { get; init; }

    public string? PortalSlug { get; init; }

    // Owner, 2026-12-02: with the company's cash policy, the customer could not pay at the door; the fee goes on the shipment's invoice.
    public bool NotPaid { get; init; }
}
