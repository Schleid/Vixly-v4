using Vixly.DriverApp.Pages;
using Vixly.PrintHelper.Core;

namespace Vixly.DriverApp;

// =========================================================
// FILE: App.cs
//
// PURPOSE:
// The driver app (driver and customer apps design 2026-12-10, section 13).
//
// RESPONSIBILITIES:
// - Open the driver's pages when the phone has joined its company; the join page otherwise
//
// IMPORTANT NOTES:
// - The company's address is read synchronously once at start (secure storage), then the pages take over
// =========================================================
public sealed class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        PrintHelperSettings settings = _services.GetRequiredService<ISettingsStore>().LoadAsync().GetAwaiter().GetResult();
        Page start = settings.Site is null ? _services.GetRequiredService<JoinPage>() : _services.GetRequiredService<DrivePage>();
        return new Window(new NavigationPage(start));
    }
}
