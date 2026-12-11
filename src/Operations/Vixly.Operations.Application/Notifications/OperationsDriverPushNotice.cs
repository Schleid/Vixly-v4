namespace Vixly.Operations.Application.Notifications;

// =========================================================
// FILE: OperationsDriverPushNotice.cs
//
// PURPOSE:
// The outbox message for a driver's push notification (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Name the driver, the route and what happened: assigned or changed
//
// IMPORTANT NOTES:
// - Written in the same save as the change; sent to every phone of that driver
// =========================================================
public sealed record OperationsDriverPushNotice(Guid UserId, Guid RouteId, string What)
{
    public const string MessageType = "ops.notifications.driver_push.v1";

    public const string Assigned = "assigned";

    public const string Changed = "changed";
}
