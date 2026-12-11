using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms;

// =========================================================
// FILE: GetOperationsPublicCustomerTermsResponse.cs
//
// PURPOSE:
// The version in effect, and whether each kind is published (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsPublicCustomerTermsResponse
{
    private GetOperationsPublicCustomerTermsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCustomerTermsDocument? Document { get; private init; }

    public bool TermsShown { get; private init; }

    public bool PrivacyShown { get; private init; }

    public static GetOperationsPublicCustomerTermsResponse Success(OperationsCustomerTermsDocument? document, bool termsShown, bool privacyShown) => new() { Succeeded = true, Document = document, TermsShown = termsShown, PrivacyShown = privacyShown };

    public static GetOperationsPublicCustomerTermsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsPublicCustomerTermsResponse { Error = error };
    }
}
