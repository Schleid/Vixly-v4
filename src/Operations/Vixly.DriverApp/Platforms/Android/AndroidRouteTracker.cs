using Android.Content;

namespace Vixly.DriverApp.Droid;

// =========================================================
// FILE: AndroidRouteTracker.cs
//
// PURPOSE:
// Starts and stops the route's position service on Android (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Start the foreground service for a route (again with the latest form token when the page asks again)
// - Stop it when the phone leaves the company
//
// IMPORTANT NOTES:
// - Started while the app is on screen (the route page asks), as Android requires for a location service
// =========================================================
public sealed class AndroidRouteTracker : IRouteTracker
{
    public void Start(Uri site, string routeId, string formToken, string? userAgent)
    {
        ArgumentNullException.ThrowIfNull(site);
        Context context = Android.App.Application.Context;
        Intent intent = new(context, typeof(RouteLocationService));
        intent.PutExtra(RouteLocationService.SiteExtra, site.ToString());
        intent.PutExtra(RouteLocationService.RouteExtra, routeId);
        intent.PutExtra(RouteLocationService.TokenExtra, formToken);
        intent.PutExtra(RouteLocationService.AgentExtra, userAgent ?? string.Empty);

        if (OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            context.StartForegroundService(intent);
        }
        else
        {
            context.StartService(intent);
        }
    }

    public void Stop()
    {
        Context context = Android.App.Application.Context;
        context.StopService(new Intent(context, typeof(RouteLocationService)));
    }
}
