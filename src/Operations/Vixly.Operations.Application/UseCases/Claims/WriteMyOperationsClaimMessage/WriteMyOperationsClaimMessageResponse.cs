using Vixly.Operations.Domain.Claims;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.WriteMyOperationsClaimMessage;

// =========================================================
// FILE: WriteMyOperationsClaimMessageResponse.cs
//
// PURPOSE:
// The customer writes on one of its claims; a claim waiting for the customer goes back to the handler (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class WriteMyOperationsClaimMessageResponse
{
    private WriteMyOperationsClaimMessageResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static WriteMyOperationsClaimMessageResponse Success()
    {
        return new WriteMyOperationsClaimMessageResponse { Succeeded = true };
    }

    public static WriteMyOperationsClaimMessageResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new WriteMyOperationsClaimMessageResponse { Error = error };
    }
}
