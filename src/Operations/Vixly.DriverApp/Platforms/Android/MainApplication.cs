using Android.App;
using Android.Runtime;

namespace Vixly.DriverApp.Droid;

// =========================================================
// FILE: MainApplication.cs
//
// PURPOSE:
// The Android application of the driver app (driver and customer apps design 2026-12-10, section 13).
//
// RESPONSIBILITIES:
// - Create the MAUI app
//
// IMPORTANT NOTES:
// - Standard MAUI start-up
// =========================================================
[Application]
public sealed class MainApplication : MauiApplication
{
    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
