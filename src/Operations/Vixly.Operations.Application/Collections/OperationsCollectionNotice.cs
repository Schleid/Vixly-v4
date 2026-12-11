namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionNotice.cs
//
// PURPOSE:
// The outbox message that emails the customer about a door pickup (booked, moved, cancelled).
//
// RESPONSIBILITIES:
// - Carry the request, what happened and the portal
//
// IMPORTANT NOTES:
// - Sent once by its handler; a cancelled company’s or customer’s notice is dropped
// =========================================================
public sealed record OperationsCollectionNotice(Guid RequestId, string What, string PortalSlug)
{
    public const string MessageType = "ops.collections.notice.v1";

    public const string Booked = "booked";

    public const string Moved = "moved";

    public const string Cancelled = "cancelled";

    // Step 3: the progress emails (when the company sends them), and the system's cancellation when the plan loses door pickup.
    public const string OnTheWay = "on_the_way";

    public const string PickedUp = "picked_up";

    public const string Missed = "missed";

    public const string Received = "received";

    public const string Withdrawn = "withdrawn";
}
