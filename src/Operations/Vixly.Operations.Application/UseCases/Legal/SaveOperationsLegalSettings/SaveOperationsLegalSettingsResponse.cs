using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.SaveOperationsLegalSettings;

// =========================================================
// FILE: SaveOperationsLegalSettingsResponse.cs
//
// PURPOSE:
// The result of: saves the company's legal settings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SaveOperationsLegalSettingsResponse
{
    private SaveOperationsLegalSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static SaveOperationsLegalSettingsResponse Success()
    {
        return new SaveOperationsLegalSettingsResponse { Succeeded = true };
    }

    public static SaveOperationsLegalSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SaveOperationsLegalSettingsResponse { Error = error };
    }
}
