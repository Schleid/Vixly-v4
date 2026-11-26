using Vixly.Operations.Application.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsEvidence;

// =========================================================
// FILE: GetOperationsCustomerTermsEvidenceResponse.cs
//
// PURPOSE:
// The signature or the scanned paper of a customer's acceptance (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsCustomerTermsEvidenceResponse
{
    private GetOperationsCustomerTermsEvidenceResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public string ContentType { get; private init; } = "application/octet-stream";

    public static GetOperationsCustomerTermsEvidenceResponse Success(byte[] content, string contentType) => new() { Succeeded = true, Content = content, ContentType = contentType };

    public static GetOperationsCustomerTermsEvidenceResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsCustomerTermsEvidenceResponse { Error = error };
    }
}
