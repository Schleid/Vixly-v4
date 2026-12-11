using System.Globalization;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Location = Android.Locations.Location;

namespace Vixly.DriverApp.Droid;

// =========================================================
// FILE: RouteLocationService.cs
//
// PURPOSE:
// Sends the driver's position every 30 seconds while the route is out, screen off or not (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Run as a foreground service of type location, with its notice in the status bar
// - Post the latest position to the route's position address, as the driver (the web view's sign-in cookie and form token)
// - Stop when the server says so (not the driver, route back), when the sign-in has ended, or when the phone leaves the company
//
// IMPORTANT NOTES:
// - The same address and rules as the browser page (ops-drive-location.js); the server keeps nothing outside a running route
// - Never logs the cookie, the token or the position
// =========================================================
[Service(Exported = false, ForegroundServiceType = ForegroundService.TypeLocation)]
public sealed class RouteLocationService : Service, ILocationListener
{
    public const string SiteExtra = "site";

    public const string RouteExtra = "route";

    public const string TokenExtra = "token";

    public const string AgentExtra = "agent";

    private const int NoticeId = 4101;

    private const string ChannelId = "route";

    private static readonly TimeSpan Every = TimeSpan.FromSeconds(30);

    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { Timeout = TimeSpan.FromSeconds(20) };

    private Uri? _site;

    private string? _route;

    private string? _token;

    private string? _agent;

    private Location? _latest;

    private LocationManager? _locations;

    private CancellationTokenSource? _loop;

    public override IBinder? OnBind(Intent? intent) => null;

    [return: GeneratedEnum]
    public override StartCommandResult OnStartCommand(Intent? intent, [GeneratedEnum] StartCommandFlags flags, int startId)
    {
        if (intent is null || !Uri.TryCreate(intent.GetStringExtra(SiteExtra), UriKind.Absolute, out Uri? site) || site.Scheme != Uri.UriSchemeHttps)
        {
            StopSelf();
            return StartCommandResult.NotSticky;
        }

        (_site, _route, _token, _agent) = (site, intent.GetStringExtra(RouteExtra), intent.GetStringExtra(TokenExtra), intent.GetStringExtra(AgentExtra));
        ShowNotice();
        Listen();

        if (_loop is null)
        {
            _loop = new CancellationTokenSource();
            _ = RunAsync(_loop.Token);
        }

        return StartCommandResult.RedeliverIntent;
    }

    public override void OnDestroy()
    {
        _loop?.Cancel();
        _locations?.RemoveUpdates(this);
        base.OnDestroy();
    }

    public void OnLocationChanged(Location location) => _latest = location;

    public void OnProviderDisabled(string provider)
    {
    }

    public void OnProviderEnabled(string provider)
    {
    }

    public void OnStatusChanged(string? provider, [GeneratedEnum] Availability status, Bundle? extras)
    {
    }

    private void ShowNotice()
    {
        NotificationManager? manager = (NotificationManager?)GetSystemService(NotificationService);

        if (OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            manager?.CreateNotificationChannel(new NotificationChannel(ChannelId, Texts.Get("sharing_channel"), NotificationImportance.Low));
        }

        Intent open = new(this, typeof(MainActivity));
        open.SetFlags(ActivityFlags.SingleTop);
        PendingIntent? back = PendingIntent.GetActivity(this, 0, open, PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent);
        Notification.Builder builder = OperatingSystem.IsAndroidVersionAtLeast(26) ? new Notification.Builder(this, ChannelId) : new Notification.Builder(this);
        Notification notice = builder
            .SetContentTitle(AppInfo.Current.Name)!
            .SetContentText(Texts.Get("sharing"))!
            .SetSmallIcon(Android.Resource.Drawable.IcMenuMyLocation)!
            .SetOngoing(true)!
            .SetContentIntent(back)!
            .Build()!;

        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            StartForeground(NoticeId, notice, ForegroundService.TypeLocation);
        }
        else
        {
            StartForeground(NoticeId, notice);
        }
    }

    private void Listen()
    {
        if (_locations is not null)
        {
            return;
        }

        _locations = (LocationManager?)GetSystemService(LocationService);

        try
        {
            foreach (string provider in new[] { LocationManager.GpsProvider, LocationManager.NetworkProvider })
            {
                if (_locations?.IsProviderEnabled(provider) == true)
                {
                    _locations.RequestLocationUpdates(provider, 10_000, 0, this, Looper.MainLooper);
                    _latest ??= _locations.GetLastKnownLocation(provider);
                }
            }
        }
        catch (Java.Lang.SecurityException)
        {
            // No location permission: nothing to send; the browser page asks again next time.
            StopSelf();
        }
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            if (_latest is { } location && _site is not null && _route is not null && _token is not null && !await SendAsync(location, cancellationToken))
            {
                StopForeground(StopForegroundFlags.Remove);
                StopSelf();
                return;
            }

            try
            {
                await Task.Delay(Every, cancellationToken);
            }
            catch (TaskCanceledException)
            {
                return;
            }
        }
    }

    // False when the server says to stop: not this route's driver, the route is back, or the sign-in has ended.
    private async Task<bool> SendAsync(Location location, CancellationToken cancellationToken)
    {
        try
        {
            using HttpRequestMessage request = new(HttpMethod.Post, new Uri(_site!, "/staff/delivery/routes/" + _route + "/position"))
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["lat"] = location.Latitude.ToString("0.000000", CultureInfo.InvariantCulture),
                    ["lng"] = location.Longitude.ToString("0.000000", CultureInfo.InvariantCulture),
                    ["accuracy"] = ((int)Math.Round(location.Accuracy)).ToString(CultureInfo.InvariantCulture),
                    ["at"] = DateTimeOffset.FromUnixTimeMilliseconds(location.Time).ToString("O", CultureInfo.InvariantCulture),
                    ["__RequestVerificationToken"] = _token!
                })
            };
            request.Headers.Accept.ParseAdd("application/json");

            if (Android.Webkit.CookieManager.Instance?.GetCookie(_site!.ToString()) is { Length: > 0 } cookies)
            {
                request.Headers.TryAddWithoutValidation("Cookie", cookies);
            }

            if (!string.IsNullOrWhiteSpace(_agent))
            {
                request.Headers.TryAddWithoutValidation("User-Agent", _agent);
            }

            using HttpResponseMessage response = await Http.SendAsync(request, cancellationToken);
            int status = (int)response.StatusCode;

            // Sent to the sign-in page, or refused: the sign-in or the form token has ended; the route page starts it again.
            if (status is >= 300 and < 500)
            {
                return false;
            }

            string answer = await response.Content.ReadAsStringAsync(cancellationToken);
            return !answer.Contains("\"stop\":true", StringComparison.Ordinal);
        }
        catch (Exception exception) when (exception is HttpRequestException || exception is TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            // No signal: the next round tries again.
            return true;
        }
    }
}
