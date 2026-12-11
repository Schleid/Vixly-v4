using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.SettleOperationsClaim;

// =========================================================
// FILE: SettleOperationsClaimResponse.cs
//
// PURPOSE:
// The customer is paid what was decided (recorded: credit on account, refund or another way), or the settlement is approved first (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SettleOperationsClaimResponse
{
    private SettleOperationsClaimResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static SettleOperationsClaimResponse Success()
    {
        return new SettleOperationsClaimResponse { Succeeded = true };
    }

    public static SettleOperationsClaimResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SettleOperationsClaimResponse { Error = error };
    }
}
