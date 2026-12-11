using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.AttachOperationsClaimFile;

// =========================================================
// FILE: AttachOperationsClaimFileResponse.cs
//
// PURPOSE:
// A handler adds evidence to a claim: photos, the purchase invoice, the receipt signed at delivery (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AttachOperationsClaimFileResponse
{
    private AttachOperationsClaimFileResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static AttachOperationsClaimFileResponse Success()
    {
        return new AttachOperationsClaimFileResponse { Succeeded = true };
    }

    public static AttachOperationsClaimFileResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AttachOperationsClaimFileResponse { Error = error };
    }
}
