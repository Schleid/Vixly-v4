using Android.Webkit;
using Microsoft.Maui.Handlers;

namespace Vixly.DriverApp.Droid;

// =========================================================
// FILE: DriverWebSetup.cs
//
// PURPOSE:
// Sets up the Android web view of the driver's pages (driver and customer apps design 2026-12-10, section 13).
//
// RESPONSIBILITIES:
// - Keep the site's storage (the offline queue of stops) and its sign-in cookie; no third-party cookies
// - Add the bridge (window.VixlyDriverApp) and the prompts (position, file chooser)
//
// IMPORTANT NOTES:
// - The bridge is on the one web view, which only ever shows the company's own pages (DrivePage opens the rest outside)
// =========================================================
public static class DriverWebSetup
{
    public static void Apply(IWebViewHandler handler, IRouteTracker tracker)
    {
        ArgumentNullException.ThrowIfNull(handler);
        ArgumentNullException.ThrowIfNull(tracker);
        Android.Webkit.WebView web = handler.PlatformView;
        web.Settings.JavaScriptEnabled = true;
        web.Settings.DomStorageEnabled = true;
        web.Settings.DatabaseEnabled = true;
        web.Settings.SetGeolocationEnabled(true);
        web.Settings.AllowFileAccess = false;
        web.Settings.MediaPlaybackRequiresUserGesture = true;
        CookieManager.Instance?.SetAcceptCookie(true);
        CookieManager.Instance?.SetAcceptThirdPartyCookies(web, false);
        web.SetWebChromeClient(new DriverChromeClient(handler));
        web.AddJavascriptInterface(new DriverBridge(tracker, web.Settings.UserAgentString), "VixlyDriverApp");
    }
}
