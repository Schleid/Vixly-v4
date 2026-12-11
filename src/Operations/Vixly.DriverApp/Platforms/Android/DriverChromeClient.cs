using Android.Webkit;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace Vixly.DriverApp.Droid;

// =========================================================
// FILE: DriverChromeClient.cs
//
// PURPOSE:
// The web view's prompts for the company's pages (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Let the company's own pages read the position (Place on map, Use where I stand); nobody else's
// - Keep MAUI's file chooser (proof photos from the camera)
//
// IMPORTANT NOTES:
// - The phone's own location permission still applies; this only answers the web view's question
// =========================================================
public sealed class DriverChromeClient : MauiWebChromeClient
{
    public DriverChromeClient(IWebViewHandler handler)
        : base(handler)
    {
    }

    public override void OnGeolocationPermissionsShowPrompt(string? origin, GeolocationPermissions.ICallback? callback)
    {
        bool own = Vixly.DriverApp.Pages.DrivePage.Site is { } site && Uri.TryCreate(origin, UriKind.Absolute, out Uri? asked)
            && string.Equals(asked.Host, site.Host, StringComparison.OrdinalIgnoreCase) && asked.Scheme == Uri.UriSchemeHttps;
        callback?.Invoke(origin, own, false);
    }
}
