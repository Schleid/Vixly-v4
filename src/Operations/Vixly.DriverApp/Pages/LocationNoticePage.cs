namespace Vixly.DriverApp.Pages;

// =========================================================
// FILE: LocationNoticePage.cs
//
// PURPOSE:
// Says plainly what the app does with the phone's position before asking for it (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Show the notice once; on Continue, ask for the location, the notifications and the camera
//
// IMPORTANT NOTES:
// - The stores require this notice before the permission question (prominent disclosure)
// - Only "while using the app" is asked: the route's foreground service keeps it working with the screen off
// =========================================================
public sealed class LocationNoticePage : ContentPage
{
    public const string SeenKey = "location-notice-seen";

    private readonly IServiceProvider _services;

    public LocationNoticePage(IServiceProvider services)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
        Title = AppInfo.Current.Name;
        Button go = new() { Text = Texts.Get("location_continue") };
        Button later = new() { Text = Texts.Get("location_later"), BackgroundColor = Colors.Transparent, TextColor = Colors.Gray };
        go.Clicked += async (_, _) =>
        {
            await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (DeviceInfo.Current.Platform == DevicePlatform.Android && DeviceInfo.Current.Version.Major >= 13)
            {
                await Permissions.RequestAsync<Permissions.PostNotifications>();
            }

            await Permissions.RequestAsync<Permissions.Camera>();
            await OpenAsync();
        };
        later.Clicked += async (_, _) => await OpenAsync();
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 16,
                Children =
                {
                    new Label { Text = Texts.Get("location_title"), FontSize = 20, FontAttributes = FontAttributes.Bold },
                    new Label { Text = Texts.Get("location_body"), FontSize = 16 },
                    go,
                    later
                }
            }
        };
    }

    private Task OpenAsync()
    {
        Preferences.Default.Set(SeenKey, true);
        Application.Current!.Windows[0].Page = new NavigationPage(_services.GetRequiredService<DrivePage>());
        return Task.CompletedTask;
    }
}
