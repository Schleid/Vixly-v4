using Vixly.PrintHelper.Core;

namespace Vixly.DriverApp.Pages;

// =========================================================
// FILE: PrinterPage.cs
//
// PURPOSE:
// The Bluetooth label printer next to the phone (Slice 12E, Vixly Print; in the driver app since 2026-12-10, A-4).
//
// RESPONSIBILITIES:
// - Find the printers nearby, choose one, then print the phone's labels every few seconds while this screen is open
//
// IMPORTANT NOTES:
// - The print key comes from joining (Printers › Add a phone); a phone stopped there loses printing only, not its company
// - Built in code, no XAML
// =========================================================
public sealed class PrinterPage : ContentPage
{
    private readonly ISettingsStore _store;

    private readonly PrintHelperClient _client;

    private readonly PrintLoop _loop;

    private readonly IBluetoothPrinter _bluetooth;

    private readonly VerticalStackLayout _content = new() { Padding = 20, Spacing = 12 };

    private PrintHelperSettings _settings = PrintHelperSettings.Empty;

    private IDispatcherTimer? _timer;

    private int _printed;

    private int _failed;

    private bool _running;

    public PrinterPage(ISettingsStore store, PrintHelperClient client, PrintLoop loop, IBluetoothPrinter bluetooth)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _loop = loop ?? throw new ArgumentNullException(nameof(loop));
        _bluetooth = bluetooth ?? throw new ArgumentNullException(nameof(bluetooth));
        Title = Texts.Get("printer_menu");
        Content = new ScrollView { Content = _content };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _settings = await _store.LoadAsync();
        Show();
    }

    protected override void OnDisappearing()
    {
        _timer?.Stop();
        DeviceDisplay.Current.KeepScreenOn = false;
        base.OnDisappearing();
    }

    private void Show()
    {
        _content.Children.Clear();

        if (!_settings.IsJoined)
        {
            _content.Children.Add(new Label { Text = Texts.Get("stopped") });
        }
        else if (!_settings.HasPrinter)
        {
            ShowChoose();
        }
        else
        {
            ShowPrinting();
        }
    }

    private void ShowChoose()
    {
        CheckBox shipping = new();
        VerticalStackLayout found = new() { Spacing = 8 };
        Button find = new() { Text = Texts.Get("find") };
        find.Clicked += async (_, _) =>
        {
            found.Children.Clear();
            IReadOnlyList<BluetoothPrinterInfo> printers = await _bluetooth.ScanAsync(TimeSpan.FromSeconds(8), CancellationToken.None);

            if (printers.Count == 0)
            {
                found.Children.Add(new Label { Text = Texts.Get("none_found") });
            }

            foreach (BluetoothPrinterInfo printer in printers)
            {
                Button choose = new() { Text = printer.Name };
                choose.Clicked += async (_, _) =>
                {
                    _settings = _settings with { PrinterName = printer.Name, PrinterAddress = printer.Address, Media = shipping.IsChecked ? "shipping" : "id" };

                    if (await _client.SavePrinterAsync(_settings, true, CancellationToken.None) == System.Net.HttpStatusCode.OK)
                    {
                        await _store.SaveAsync(_settings);
                        Show();
                    }
                };
                found.Children.Add(choose);
            }
        };
        _content.Children.Add(new Label { Text = Texts.Get("joined", _settings.Warehouse ?? string.Empty), FontSize = 18 });
        _content.Children.Add(new Label { Text = Texts.Get("choose") });
        _content.Children.Add(new HorizontalStackLayout { Spacing = 8, Children = { shipping, new Label { Text = Texts.Get("shipping"), VerticalOptions = LayoutOptions.Center } } });
        _content.Children.Add(find);
        _content.Children.Add(found);
    }

    private void ShowPrinting()
    {
        Label status = new() { Text = Texts.Get("status", _printed, _failed) };
        Button change = new() { Text = Texts.Get("change_printer"), BackgroundColor = Colors.Transparent, TextColor = Colors.Gray };
        change.Clicked += async (_, _) =>
        {
            _timer?.Stop();
            _settings = _settings with { PrinterName = null, PrinterAddress = null };
            await _store.SaveAsync(_settings);
            Show();
        };
        _content.Children.Add(new Label { Text = Texts.Get("joined", _settings.Warehouse ?? string.Empty), FontSize = 18 });
        _content.Children.Add(new Label { Text = Texts.Get("printer", _settings.PrinterName ?? string.Empty) });
        _content.Children.Add(status);
        _content.Children.Add(new Label { Text = Texts.Get("keep_open"), FontSize = 12 });
        _content.Children.Add(change);
        DeviceDisplay.Current.KeepScreenOn = true;
        _timer?.Stop();
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(3);
        _timer.Tick += async (_, _) =>
        {
            if (_running)
            {
                return;
            }

            _running = true;

            try
            {
                PrintRound round = await _loop.RunOnceAsync(_settings, CancellationToken.None);

                if (round.Stopped)
                {
                    // Stopped on the Printers page: printing ends; the phone keeps its company and the driver's pages.
                    _timer?.Stop();
                    _settings = _settings with { AgentKey = null, PrinterName = null, PrinterAddress = null };
                    await _store.SaveAsync(_settings);
                    Show();
                    return;
                }

                (_printed, _failed) = (_printed + round.Printed, _failed + round.Failed);
                status.Text = Texts.Get("status", _printed, _failed);
            }
            catch (HttpRequestException)
            {
                // No signal: the next round tries again.
            }
            finally
            {
                _running = false;
            }
        };
        _timer.Start();
    }
}
