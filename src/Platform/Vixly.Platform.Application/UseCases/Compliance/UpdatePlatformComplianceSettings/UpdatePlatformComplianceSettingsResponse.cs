using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.UpdatePlatformComplianceSettings;

// =========================================================
// FILE: UpdatePlatformComplianceSettingsResponse.cs
//
// PURPOSE:
// The result of: changes the legal periods Control works with (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class UpdatePlatformComplianceSettingsResponse
{
    private UpdatePlatformComplianceSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static UpdatePlatformComplianceSettingsResponse Success()
    {
        return new UpdatePlatformComplianceSettingsResponse { Succeeded = true };
    }

    public static UpdatePlatformComplianceSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new UpdatePlatformComplianceSettingsResponse { Error = error };
    }
}
