using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.WriteOperationsClaimEntry;

// =========================================================
// FILE: WriteOperationsClaimEntryResponse.cs
//
// PURPOSE:
// A handler writes to the customer (a message, on the customer's claim) or an internal note, never shown to the customer (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class WriteOperationsClaimEntryResponse
{
    private WriteOperationsClaimEntryResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static WriteOperationsClaimEntryResponse Success()
    {
        return new WriteOperationsClaimEntryResponse { Succeeded = true };
    }

    public static WriteOperationsClaimEntryResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new WriteOperationsClaimEntryResponse { Error = error };
    }
}
