namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimStatus.cs
//
// PURPOSE:
// Where a claim stands, from the first notice to closed (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5, Steps).
//
// RESPONSIBILITIES:
// - The values named below, nothing more
//
// IMPORTANT NOTES:
// - Stored as a number
// =========================================================
public enum OperationsClaimStatus
{
    // Received; deadlines run from the day the loss was found.
    Open = 1,

    // More information asked of the customer.
    WaitingForCustomer = 2,

    // The handler assesses cover and amount.
    UnderReview = 3,

    // The insurer's claim number and adjuster recorded.
    FiledWithInsurer = 4,

    // Accepted in full, in part, or denied, with the reason the customer sees.
    Decided = 5,

    // Paid to the customer (recorded here; the money itself goes through Finance).
    Settled = 6,

    // Nothing left, recoveries included.
    Closed = 7
}
