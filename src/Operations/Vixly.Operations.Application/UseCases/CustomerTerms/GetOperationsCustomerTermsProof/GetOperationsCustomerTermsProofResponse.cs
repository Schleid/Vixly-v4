using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsProof;

// =========================================================
// FILE: GetOperationsCustomerTermsProofResponse.cs
//
// PURPOSE:
// The signature or the scanned paper kept with an acceptance recorded at the counter, opened from the Acceptances tab (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsCustomerTermsProofResponse
{
    private GetOperationsCustomerTermsProofResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public string ContentType { get; private init; } = "application/octet-stream";

    public static GetOperationsCustomerTermsProofResponse Success(byte[] content, string contentType) => new() { Succeeded = true, Content = content, ContentType = contentType };

    public static GetOperationsCustomerTermsProofResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsCustomerTermsProofResponse { Error = error };
    }
}
