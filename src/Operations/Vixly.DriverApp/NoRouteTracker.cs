namespace Vixly.DriverApp;

// =========================================================
// FILE: NoRouteTracker.cs
//
// PURPOSE:
// The route tracker where the phone has none yet (iPhone until step 4).
//
// RESPONSIBILITIES:
// - Do nothing
//
// IMPORTANT NOTES:
// - The route page keeps sending the position itself while it is open
// =========================================================
public sealed class NoRouteTracker : IRouteTracker
{
    public void Start(Uri site, string routeId, string formToken, string? userAgent)
    {
    }

    public void Stop()
    {
    }
}
