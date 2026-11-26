using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.PublishOperationsCustomerTermsDocument;

// =========================================================
// FILE: PublishOperationsCustomerTermsDocumentResponse.cs
//
// PURPOSE:
// The published version (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class PublishOperationsCustomerTermsDocumentResponse
{
    private PublishOperationsCustomerTermsDocumentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static PublishOperationsCustomerTermsDocumentResponse Success() => new() { Succeeded = true };

    public static PublishOperationsCustomerTermsDocumentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new PublishOperationsCustomerTermsDocumentResponse { Error = error };
    }
}
