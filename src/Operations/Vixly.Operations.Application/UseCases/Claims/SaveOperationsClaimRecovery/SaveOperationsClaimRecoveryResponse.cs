using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimRecovery;

// =========================================================
// FILE: SaveOperationsClaimRecoveryResponse.cs
//
// PURPOSE:
// A handler adds a claim the company makes on the case (its insurer, the customer's cover, a carrier, a partner), adds the ones Vixly proposes, or records where one stands (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SaveOperationsClaimRecoveryResponse
{
    private SaveOperationsClaimRecoveryResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static SaveOperationsClaimRecoveryResponse Success()
    {
        return new SaveOperationsClaimRecoveryResponse { Succeeded = true };
    }

    public static SaveOperationsClaimRecoveryResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SaveOperationsClaimRecoveryResponse { Error = error };
    }
}
