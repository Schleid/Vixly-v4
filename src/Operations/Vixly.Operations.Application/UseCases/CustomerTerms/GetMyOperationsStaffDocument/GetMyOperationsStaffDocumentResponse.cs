using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsStaffDocument;

// =========================================================
// FILE: GetMyOperationsStaffDocumentResponse.cs
//
// PURPOSE:
// The result of: tells a signed-in staff member which staff notice or partner agreement they must read or accept now, in their language (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetMyOperationsStaffDocumentResponse
{
    private GetMyOperationsStaffDocumentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCustomerTermsDocument? Document { get; private init; }

    public string Language { get; private init; } = "en";

    public static GetMyOperationsStaffDocumentResponse Success(OperationsCustomerTermsDocument? document, string language)
    {
        return new GetMyOperationsStaffDocumentResponse { Succeeded = true, Document = document, Language = language };
    }

    public static GetMyOperationsStaffDocumentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetMyOperationsStaffDocumentResponse { Error = error };
    }
}
