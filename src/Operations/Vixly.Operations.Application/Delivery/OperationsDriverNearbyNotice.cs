namespace Vixly.Operations.Application.Delivery;

// =========================================================
// FILE: OperationsDriverNearbyNotice.cs
//
// PURPOSE:
// The outbox message "the driver is about N minutes away" (driver and customer apps design 2026-12-10, section 4.3).
//
// RESPONSIBILITIES:
// - Name the stop, the portal and the minutes
//
// IMPORTANT NOTES:
// - Written once per stop, in the same save as the driver's position that triggered it
// - The private link is made by the handler; only its hash is kept on the stop
// =========================================================
public sealed record OperationsDriverNearbyNotice(Guid StopId, string PortalSlug, int Minutes)
{
    public const string MessageType = "ops.delivery.driver_nearby.v1";
}
