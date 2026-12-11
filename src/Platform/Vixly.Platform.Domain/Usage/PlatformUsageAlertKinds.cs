namespace Vixly.Platform.Domain.Usage;

// =========================================================
// FILE: PlatformUsageAlertKinds.cs
//
// PURPOSE:
// The kinds of trial emails (usage counts, owner 2026-12-09, design section 8.1).
//
// RESPONSIBILITIES:
// - Name each kind as stored and as used in text keys
//
// IMPORTANT NOTES:
// - The weekly summary is not stored per company; the settings row remembers its Monday
// =========================================================
public static class PlatformUsageAlertKinds
{
    public const string GoingCold = "going_cold";

    public const string EndingSoon = "ending_soon";

    public const string FirstShipment = "first_shipment";

    public const string Customers = "customers";
}
