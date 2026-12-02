namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionStatus.cs
//
// PURPOSE:
// Where a door pickup request stands (door pickup design 2026-12-01, section 4.4).
//
// RESPONSIBILITIES:
// - Name the steps
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum OperationsCollectionStatus
{
    // Booked by the customer or by staff; on no route yet.
    Requested = 1,

    // On a driver's route (step 3).
    Scheduled = 2,

    PickedUp = 3,

    Missed = 4,

    // Received at the warehouse (step 3).
    Received = 5,

    Cancelled = 6
}
