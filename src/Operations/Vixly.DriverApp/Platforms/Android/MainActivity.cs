using Android.App;
using Android.Content.PM;

namespace Vixly.DriverApp.Droid;

// =========================================================
// FILE: MainActivity.cs
//
// PURPOSE:
// The Android activity of the driver app (driver and customer apps design 2026-12-10, section 13).
//
// RESPONSIBILITIES:
// - Start the MAUI app
//
// IMPORTANT NOTES:
// - Portrait only, like the driver's phone pages
// =========================================================
[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ScreenOrientation = ScreenOrientation.Portrait,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
public sealed class MainActivity : MauiAppCompatActivity
{
}
