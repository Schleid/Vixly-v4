using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsStaffDocument;

// =========================================================
// FILE: AcceptMyOperationsStaffDocumentResponse.cs
//
// PURPOSE:
// The result of: records that a staff member read the staff notice, or that a partner or support agent accepted the agreement (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AcceptMyOperationsStaffDocumentResponse
{
    private AcceptMyOperationsStaffDocumentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static AcceptMyOperationsStaffDocumentResponse Success()
    {
        return new AcceptMyOperationsStaffDocumentResponse { Succeeded = true };
    }

    public static AcceptMyOperationsStaffDocumentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AcceptMyOperationsStaffDocumentResponse { Error = error };
    }
}
