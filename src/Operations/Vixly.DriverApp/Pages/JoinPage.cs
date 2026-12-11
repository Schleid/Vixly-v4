using Vixly.Contracts.Operations.Printing;
using Vixly.PrintHelper.Core;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace Vixly.DriverApp.Pages;

// =========================================================
// FILE: JoinPage.cs
//
// PURPOSE:
// Joins the phone to its company (driver and customer apps design 2026-12-10, section 13.2).
//
// RESPONSIBILITIES:
// - Scan the QR code of Printers › Add a phone (or type the address and code), pair, keep the company and the print key
// - Then the location notice (once), then the driver's pages
//
// IMPORTANT NOTES:
// - Built in code, no XAML
// - The app never lists or searches companies (A-10): it only knows the one in the code
// =========================================================
public sealed class JoinPage : ContentPage
{
    private readonly ISettingsStore _store;

    private readonly PrintHelperClient _client;

    private readonly IServiceProvider _services;

    private readonly VerticalStackLayout _content = new() { Padding = 20, Spacing = 12 };

    public JoinPage(ISettingsStore store, PrintHelperClient client, IServiceProvider services)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _services = services ?? throw new ArgumentNullException(nameof(services));
        Title = AppInfo.Current.Name;
        Entry address = new() { Placeholder = Texts.Get("address"), Keyboard = Keyboard.Url };
        Entry code = new() { Placeholder = Texts.Get("code") };
        Label failed = new() { TextColor = Colors.DarkRed, IsVisible = false, Text = Texts.Get("join_failed") };
        Button scan = new() { Text = Texts.Get("scan") };
        Button join = new() { Text = Texts.Get("join_button") };
        scan.Clicked += async (_, _) => await ScanAsync(failed);
        join.Clicked += async (_, _) => await JoinAsync(PairingLink.FromTyped(address.Text, code.Text), failed);
        _content.Children.Add(new Label { Text = Texts.Get("join"), FontSize = 18 });
        _content.Children.Add(scan);
        _content.Children.Add(new Label { Text = Texts.Get("or_type") });
        _content.Children.Add(address);
        _content.Children.Add(code);
        _content.Children.Add(join);
        _content.Children.Add(failed);
        Content = new ScrollView { Content = _content };
    }

    private async Task ScanAsync(Label failed)
    {
        if (await Permissions.RequestAsync<Permissions.Camera>() != PermissionStatus.Granted)
        {
            return;
        }

        TaskCompletionSource<string?> read = new();
        CameraBarcodeReaderView camera = new()
        {
            Options = new BarcodeReaderOptions { Formats = BarcodeFormat.QrCode, AutoRotate = true, Multiple = false }
        };
        camera.BarcodesDetected += (_, found) => read.TrySetResult(found.Results.FirstOrDefault()?.Value);
        await Navigation.PushModalAsync(new ContentPage { Content = camera });
        string? scanned = await read.Task;
        await MainThread.InvokeOnMainThreadAsync(() => Navigation.PopModalAsync());
        await JoinAsync(PairingLink.FromScan(scanned), failed);
    }

    private async Task JoinAsync(PairingLink? link, Label failed)
    {
        PhonePairDto? joined;

        try
        {
            joined = link is null ? null : await _client.PairAsync(link, DeviceInfo.Current.Name, CancellationToken.None);
        }
        catch (HttpRequestException)
        {
            joined = null;
        }

        if (joined is null)
        {
            failed.IsVisible = true;
            return;
        }

        await _store.SaveAsync(PrintHelperSettings.Empty with { Site = link!.Site, AgentKey = joined.Key, Warehouse = joined.Warehouse });
        Application.Current!.Windows[0].Page = new NavigationPage(Preferences.Default.Get(LocationNoticePage.SeenKey, false)
            ? _services.GetRequiredService<DrivePage>()
            : _services.GetRequiredService<LocationNoticePage>());
    }
}
