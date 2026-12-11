using Vixly.PrintHelper.Core;

namespace Vixly.DriverApp.Pages;

// =========================================================
// FILE: DrivePage.cs
//
// PURPOSE:
// The driver's pages of the company's own site, inside the app (driver and customer apps design 2026-12-10, section 13.1).
//
// RESPONSIBILITIES:
// - Open the company's staff site at My routes; sign-in, routes, stops, proof and the offline queue are the site's own pages
// - Open links to other places (Navigate in Google Maps, Waze or Apple Maps, phone numbers) in the phone's own apps
// - The menu: the printer, and leaving the company
//
// IMPORTANT NOTES:
// - Only pages of the company's own address stay in the app
// - Back goes back in the pages first
// =========================================================
public sealed class DrivePage : ContentPage
{
    private readonly ISettingsStore _store;

    private readonly IRouteTracker _tracker;

    private readonly IServiceProvider _services;

    private readonly DriverWebView _web = new();

    private Uri? _site;

    public DrivePage(ISettingsStore store, IRouteTracker tracker, IServiceProvider services)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _tracker = tracker ?? throw new ArgumentNullException(nameof(tracker));
        _services = services ?? throw new ArgumentNullException(nameof(services));
        Title = AppInfo.Current.Name;
        NavigationPage.SetHasNavigationBar(this, true);
        _web.Navigating += OnNavigating;
        Content = _web;
        ToolbarItems.Add(new ToolbarItem(Texts.Get("printer_menu"), null, async () => await Navigation.PushAsync(_services.GetRequiredService<PrinterPage>()),
            ToolbarItemOrder.Secondary));
        ToolbarItems.Add(new ToolbarItem(Texts.Get("leave_menu"), null, async () => await LeaveAsync(), ToolbarItemOrder.Secondary));
    }

    // The company the phone joined; the web view's set-up reads it for the bridge and the location prompt.
    public static Uri? Site { get; private set; }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_site is not null)
        {
            return;
        }

        PrintHelperSettings settings = await _store.LoadAsync();
        _site = settings.Site;
        Site = _site;

        if (_site is null)
        {
            Application.Current!.Windows[0].Page = new NavigationPage(_services.GetRequiredService<JoinPage>());
            return;
        }

        _web.Source = new Uri(_site, "/staff/drive").ToString();
    }

    protected override bool OnBackButtonPressed()
    {
        if (_web.CanGoBack)
        {
            _web.GoBack();
            return true;
        }

        return base.OnBackButtonPressed();
    }

    // The company's own pages stay here; everything else (maps, phone calls, other sites) opens outside the app.
    private void OnNavigating(object? sender, WebNavigatingEventArgs e)
    {
        if (_site is null || !Uri.TryCreate(e.Url, UriKind.Absolute, out Uri? target))
        {
            return;
        }

        bool own = target.Scheme == Uri.UriSchemeHttps && string.Equals(target.Host, _site.Host, StringComparison.OrdinalIgnoreCase) && target.Port == _site.Port;

        if (own || target.Scheme is "about" or "data" or "blob")
        {
            return;
        }

        e.Cancel = true;
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try
            {
                await Launcher.Default.OpenAsync(target);
            }
            catch (Exception exception) when (exception is InvalidOperationException or NotSupportedException or FeatureNotSupportedException)
            {
                // No app on the phone for that link: nothing to open.
            }
        });
    }

    private async Task LeaveAsync()
    {
        if (!await DisplayAlertAsync(AppInfo.Current.Name, Texts.Get("leave_confirm"), Texts.Get("yes"), Texts.Get("no")))
        {
            return;
        }

        _tracker.Stop();
        await _store.SaveAsync(PrintHelperSettings.Empty);
        Preferences.Default.Remove(LocationNoticePage.SeenKey);
#if ANDROID
        Android.Webkit.CookieManager.Instance?.RemoveAllCookies(null);
        Android.Webkit.CookieManager.Instance?.Flush();
        Android.Webkit.WebStorage.Instance?.DeleteAllData();
#endif
        Site = null;
        Application.Current!.Windows[0].Page = new NavigationPage(_services.GetRequiredService<JoinPage>());
    }
}
