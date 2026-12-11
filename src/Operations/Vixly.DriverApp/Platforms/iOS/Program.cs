using UIKit;

namespace Vixly.DriverApp;

// =========================================================
// FILE: Program.cs
//
// PURPOSE:
// The iOS entry point of the driver app (Slice 12E, owner H-6).
//
// RESPONSIBILITIES:
// - Start the app with its delegate
//
// IMPORTANT NOTES:
// - Standard MAUI start-up
// =========================================================
public static class Program
{
    private static void Main(string[] args) => UIApplication.Main(args, null, typeof(AppDelegate));
}
