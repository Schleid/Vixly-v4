using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.ChangeOperationsClaim;

// =========================================================
// FILE: ChangeOperationsClaimResponse.cs
//
// PURPOSE:
// A handler moves a claim on: waiting for the customer, under review, back to open, filed with the insurer, assessed (responsibility, reserve, cover note) or closed (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ChangeOperationsClaimResponse
{
    private ChangeOperationsClaimResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ChangeOperationsClaimResponse Success()
    {
        return new ChangeOperationsClaimResponse { Succeeded = true };
    }

    public static ChangeOperationsClaimResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ChangeOperationsClaimResponse { Error = error };
    }
}
