using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Usage.UpdatePlatformUsageAlertSettings;

// =========================================================
// FILE: UpdatePlatformUsageAlertSettingsResponse.cs
//
// PURPOSE:
// The trial emails' settings: switches, thresholds and the weekly summary's time (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class UpdatePlatformUsageAlertSettingsResponse
{
    private UpdatePlatformUsageAlertSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static UpdatePlatformUsageAlertSettingsResponse Success() => new() { Succeeded = true };

    public static UpdatePlatformUsageAlertSettingsResponse Failure(Error error) =>
        new() { Error = error ?? throw new ArgumentNullException(nameof(error)) };
}
