using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.DecideOperationsClaim;

// =========================================================
// FILE: DecideOperationsClaimResponse.cs
//
// PURPOSE:
// A handler decides the customer's claim: accepted in full, in part, or denied, with the amounts and the reason the customer sees (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class DecideOperationsClaimResponse
{
    private DecideOperationsClaimResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static DecideOperationsClaimResponse Success()
    {
        return new DecideOperationsClaimResponse { Succeeded = true };
    }

    public static DecideOperationsClaimResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new DecideOperationsClaimResponse { Error = error };
    }
}
