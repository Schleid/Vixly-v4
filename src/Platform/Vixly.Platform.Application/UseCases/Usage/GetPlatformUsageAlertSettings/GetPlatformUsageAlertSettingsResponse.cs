using Vixly.Platform.Domain.Usage;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Usage.GetPlatformUsageAlertSettings;

// =========================================================
// FILE: GetPlatformUsageAlertSettingsResponse.cs
//
// PURPOSE:
// The trial emails' settings: switches, thresholds and the weekly summary's time (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Report the settings (or their starting values), or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPlatformUsageAlertSettingsResponse
{
    private GetPlatformUsageAlertSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public PlatformUsageSettings? Settings { get; private init; }

    public Error? Error { get; private init; }

    public static GetPlatformUsageAlertSettingsResponse Success(PlatformUsageSettings settings) =>
        new() { Succeeded = true, Settings = settings ?? throw new ArgumentNullException(nameof(settings)) };

    public static GetPlatformUsageAlertSettingsResponse Failure(Error error) =>
        new() { Error = error ?? throw new ArgumentNullException(nameof(error)) };
}
