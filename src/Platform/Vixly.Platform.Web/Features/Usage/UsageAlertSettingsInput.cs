using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Web.Features.Usage;

// =========================================================
// FILE: UsageAlertSettingsInput.cs
//
// PURPOSE:
// The trial emails' settings as the form edits them (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Hold the switches, thresholds and weekly summary time
//
// IMPORTANT NOTES:
// - Starts at the settings' starting values; the domain checks the bounds
// =========================================================
public sealed class UsageAlertSettingsInput
{
    public bool WeeklySummaryOn { get; set; } = true;

    public bool GoingColdOn { get; set; } = true;

    public int GoingColdDays { get; set; } = PlatformUsageSettings.DefaultGoingColdDays;

    public bool EndingSoonOn { get; set; } = true;

    public int EndingSoonDays { get; set; } = PlatformUsageSettings.DefaultEndingSoonDays;

    public bool TakingOffOn { get; set; } = true;

    public int TakingOffCustomers { get; set; } = PlatformUsageSettings.DefaultTakingOffCustomers;

    public string SummaryTimeZone { get; set; } = PlatformUsageSettings.DefaultTimeZone;

    public int SummaryHour { get; set; } = PlatformUsageSettings.DefaultSummaryHour;
}
