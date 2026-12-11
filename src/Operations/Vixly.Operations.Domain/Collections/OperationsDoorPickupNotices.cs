namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsDoorPickupNotices.cs
//
// PURPOSE:
// The door pickup progress emails a company sends (owner, 2026-12-02: one switch each, under Settings → Events).
//
// RESPONSIBILITIES:
// - Name each email as a flag
//
// IMPORTANT NOTES:
// - Stored as a number; never renumber. Booking, moving and cancelling are always emailed
// =========================================================
[Flags]
public enum OperationsDoorPickupNotices
{
    None = 0,
    OnTheWay = 1,
    PickedUp = 2,
    Missed = 4,
    Received = 8,
    All = OnTheWay | PickedUp | Missed | Received
}
