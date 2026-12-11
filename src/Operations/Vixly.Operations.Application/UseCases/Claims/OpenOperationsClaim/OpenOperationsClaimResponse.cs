using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.OpenOperationsClaim;

// =========================================================
// FILE: OpenOperationsClaimResponse.cs
//
// PURPOSE:
// Staff open a claim for a customer, or the company's own claim, on a shipment or one of its parcels (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class OpenOperationsClaimResponse
{
    private OpenOperationsClaimResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid ClaimId { get; private init; }

    public string Number { get; private init; } = string.Empty;

    public static OpenOperationsClaimResponse Success(Guid claimId, string number)
    {
        return new OpenOperationsClaimResponse { Succeeded = true, ClaimId = claimId, Number = number };
    }

    public static OpenOperationsClaimResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new OpenOperationsClaimResponse { Error = error };
    }
}
