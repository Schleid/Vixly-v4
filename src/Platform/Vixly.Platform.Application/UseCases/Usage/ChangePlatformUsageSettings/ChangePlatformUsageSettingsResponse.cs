using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Usage.ChangePlatformUsageSettings;

// =========================================================
// FILE: ChangePlatformUsageSettingsResponse.cs
//
// PURPOSE:
// Turns customer counts on or off (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ChangePlatformUsageSettingsResponse
{
    private ChangePlatformUsageSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ChangePlatformUsageSettingsResponse Success() => new() { Succeeded = true };

    public static ChangePlatformUsageSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ChangePlatformUsageSettingsResponse { Error = error };
    }
}
