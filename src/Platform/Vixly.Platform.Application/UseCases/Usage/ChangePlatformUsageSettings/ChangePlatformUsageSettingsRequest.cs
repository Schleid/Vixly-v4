namespace Vixly.Platform.Application.UseCases.Usage.ChangePlatformUsageSettings;

// =========================================================
// FILE: ChangePlatformUsageSettingsRequest.cs
//
// PURPOSE:
// Turns customer counts on or off (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Turned on only once the Terms that disclose the counts are in force (owner, 2026-12-09); the page says so
// =========================================================
public sealed class ChangePlatformUsageSettingsRequest
{
    public bool CountCustomers { get; init; }
}
