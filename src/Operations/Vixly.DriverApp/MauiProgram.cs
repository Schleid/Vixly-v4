using Plugin.BLE;
using Vixly.DriverApp.Pages;
using Vixly.PrintHelper.Core;
using ZXing.Net.Maui.Controls;

namespace Vixly.DriverApp;

// =========================================================
// FILE: MauiProgram.cs
//
// PURPOSE:
// Builds the driver app (driver and customer apps design 2026-12-10, section 13).
//
// RESPONSIBILITIES:
// - Register the camera reader, the Bluetooth printer, the settings store, the route tracker and the pages
// - Apply the web view's platform set-up (bridge, cookies, camera, location prompt)
//
// IMPORTANT NOTES:
// - One HttpClient for the print rounds; the route tracker has its own (it runs in the background service)
// =========================================================
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().UseBarcodeReader();
        builder.Services.AddSingleton(CrossBluetoothLE.Current);
        builder.Services.AddSingleton(CrossBluetoothLE.Current.Adapter);
        builder.Services.AddSingleton<IBluetoothPrinter, BlePrinter>();
        builder.Services.AddSingleton<ISettingsStore, SecureSettingsStore>();
        builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(20) });
        builder.Services.AddSingleton<PrintHelperClient>();
        builder.Services.AddSingleton<PrintLoop>();
#if ANDROID
        builder.Services.AddSingleton<IRouteTracker, Vixly.DriverApp.Droid.AndroidRouteTracker>();
        Microsoft.Maui.Handlers.WebViewHandler.Mapper.AppendToMapping(nameof(DriverWebView), (handler, view) =>
        {
            if (view is DriverWebView)
            {
                Vixly.DriverApp.Droid.DriverWebSetup.Apply(handler, handler.MauiContext!.Services.GetRequiredService<IRouteTracker>());
            }
        });
#else
        builder.Services.AddSingleton<IRouteTracker, NoRouteTracker>();
#endif
        builder.Services.AddTransient<JoinPage>();
        builder.Services.AddTransient<LocationNoticePage>();
        builder.Services.AddTransient<DrivePage>();
        builder.Services.AddTransient<PrinterPage>();
        return builder.Build();
    }
}
