using Vixly.Operations.Domain.Claims;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.OpenMyOperationsClaim;

// =========================================================
// FILE: OpenMyOperationsClaimResponse.cs
//
// PURPOSE:
// The customer opens a claim on one of its shipments, or one parcel of it, with a first file if it has one (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class OpenMyOperationsClaimResponse
{
    private OpenMyOperationsClaimResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid ClaimId { get; private init; }

    public string Number { get; private init; } = string.Empty;

    public static OpenMyOperationsClaimResponse Success(Guid claimId, string number)
    {
        return new OpenMyOperationsClaimResponse { Succeeded = true, ClaimId = claimId, Number = number };
    }

    public static OpenMyOperationsClaimResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new OpenMyOperationsClaimResponse { Error = error };
    }
}
