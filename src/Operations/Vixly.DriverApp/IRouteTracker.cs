namespace Vixly.DriverApp;

// =========================================================
// FILE: IRouteTracker.cs
//
// PURPOSE:
// Sends the driver's position while their route is out, screen off or not (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Start for a route (asked by the route page), stop on leaving the company
//
// IMPORTANT NOTES:
// - Android: a foreground service with the phone's "location in use" notice; it stops itself when the server says the route is over
// - iPhone: not yet (step 4); the browser page keeps sending while it is open
// =========================================================
public interface IRouteTracker
{
    void Start(Uri site, string routeId, string formToken, string? userAgent);

    void Stop();
}
