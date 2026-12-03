using Vixly.Operations.Domain.Claims;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.AttachMyOperationsClaimFile;

// =========================================================
// FILE: AttachMyOperationsClaimFileResponse.cs
//
// PURPOSE:
// The customer adds a file to one of its claims: photos, the purchase invoice, the receipt signed at delivery (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AttachMyOperationsClaimFileResponse
{
    private AttachMyOperationsClaimFileResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static AttachMyOperationsClaimFileResponse Success()
    {
        return new AttachMyOperationsClaimFileResponse { Succeeded = true };
    }

    public static AttachMyOperationsClaimFileResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AttachMyOperationsClaimFileResponse { Error = error };
    }
}
