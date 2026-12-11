using Vixly.Platform.Domain.Usage;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Usage;

// =========================================================
// FILE: UsageAlertSettingsState.cs
//
// PURPOSE:
// What the trial emails' settings panel shows (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Hold the settings, a version to refresh the form, the confirmation and the error
//
// IMPORTANT NOTES:
// - Immutable; the presenter replaces it
// =========================================================
public sealed record UsageAlertSettingsState(PlatformUsageSettings? Settings, bool Loaded, int Version, string? DoneKey, Error? Error)
{
    public static UsageAlertSettingsState Initial { get; } = new(null, false, 0, null, null);
}
