using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsCustomerTermsAccepted;

// =========================================================
// FILE: GetMyOperationsCustomerTermsAcceptedResponse.cs
//
// PURPOSE:
// The last version of the company’s terms the signed-in customer accepted, to read again from their profile (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetMyOperationsCustomerTermsAcceptedResponse
{
    private GetMyOperationsCustomerTermsAcceptedResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCustomerTermsAcceptance? Acceptance { get; private init; }

    public OperationsCustomerTermsDocument? Document { get; private init; }

    public static GetMyOperationsCustomerTermsAcceptedResponse Success(OperationsCustomerTermsAcceptance acceptance, OperationsCustomerTermsDocument document) =>
        new() { Succeeded = true, Acceptance = acceptance, Document = document };

    public static GetMyOperationsCustomerTermsAcceptedResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetMyOperationsCustomerTermsAcceptedResponse { Error = error };
    }
}
