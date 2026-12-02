namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionFee.cs
//
// PURPOSE:
// How a pickup area charges for a door pickup (door pickup design 2026-12-01, section 5).
//
// RESPONSIBILITIES:
// - Name the choices
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsCollectionFee
{
    // Free pickup.
    Free = 1,

    // One amount per visit, whatever the number of pieces (UPS model).
    PerPickup = 2,

    // One amount per piece picked up (FedEx model).
    PerPiece = 3
}
