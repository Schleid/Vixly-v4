using Android.Webkit;
using Java.Interop;

namespace Vixly.DriverApp.Droid;

// =========================================================
// FILE: DriverBridge.cs
//
// PURPOSE:
// What the route page may ask of the app: window.VixlyDriverApp (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - routeOut(route, token): the driver's route is out; the app starts sending the position itself, screen off or not
//
// IMPORTANT NOTES:
// - Added to the web view of the company's own pages only (DriverWebSetup); the route id and form token come from that page
// - The server still decides: it keeps a position only from the route's driver while the route is out, and says stop otherwise
// =========================================================
public sealed class DriverBridge : Java.Lang.Object
{
    private readonly IRouteTracker _tracker;

    private readonly string? _userAgent;

    public DriverBridge(IRouteTracker tracker, string? userAgent)
    {
        _tracker = tracker ?? throw new ArgumentNullException(nameof(tracker));
        _userAgent = userAgent;
    }

    [JavascriptInterface]
    [Export("routeOut")]
    public void RouteOut(string? route, string? token)
    {
        if (Vixly.DriverApp.Pages.DrivePage.Site is { } site && Guid.TryParse(route, out Guid routeId) && !string.IsNullOrWhiteSpace(token))
        {
            _tracker.Start(site, routeId.ToString(), token, _userAgent);
        }
    }
}
