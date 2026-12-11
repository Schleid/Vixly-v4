namespace Vixly.Platform.Application.UseCases.Usage.UpdatePlatformUsageAlertSettings;

// =========================================================
// FILE: UpdatePlatformUsageAlertSettingsRequest.cs
//
// PURPOSE:
// The trial emails' settings: switches, thresholds and the weekly summary's time (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Checked by the domain
// =========================================================
public sealed class UpdatePlatformUsageAlertSettingsRequest
{
    public bool WeeklySummaryOn { get; init; }

    public bool GoingColdOn { get; init; }

    public int GoingColdDays { get; init; }

    public bool EndingSoonOn { get; init; }

    public int EndingSoonDays { get; init; }

    public bool TakingOffOn { get; init; }

    public int TakingOffCustomers { get; init; }

    public string? SummaryTimeZone { get; init; }

    public int SummaryHour { get; init; }
}
