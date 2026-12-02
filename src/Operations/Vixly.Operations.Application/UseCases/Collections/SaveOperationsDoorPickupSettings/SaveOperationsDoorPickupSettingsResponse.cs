using Vixly.Operations.Application.Collections;
using Vixly.Operations.Domain.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.SaveOperationsDoorPickupSettings;

// =========================================================
// FILE: SaveOperationsDoorPickupSettingsResponse.cs
//
// PURPOSE:
// The result of: save Settings → Door pickup: whether the company offers it.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SaveOperationsDoorPickupSettingsResponse
{
    private SaveOperationsDoorPickupSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static SaveOperationsDoorPickupSettingsResponse Success()
    {
        return new SaveOperationsDoorPickupSettingsResponse { Succeeded = true };
    }

    public static SaveOperationsDoorPickupSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SaveOperationsDoorPickupSettingsResponse { Error = error };
    }
}
