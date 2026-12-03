using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimSettings;

// =========================================================
// FILE: SaveOperationsClaimSettingsResponse.cs
//
// PURPOSE:
// The company's claim settings: the amount a handler settles without approval, and the deadline to claim per kind (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SaveOperationsClaimSettingsResponse
{
    private SaveOperationsClaimSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static SaveOperationsClaimSettingsResponse Success()
    {
        return new SaveOperationsClaimSettingsResponse { Succeeded = true };
    }

    public static SaveOperationsClaimSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SaveOperationsClaimSettingsResponse { Error = error };
    }
}
