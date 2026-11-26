using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsCustomerTerms;

// =========================================================
// FILE: GetMyOperationsCustomerTermsResponse.cs
//
// PURPOSE:
// The company's terms in effect, for the signed-in customer (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetMyOperationsCustomerTermsResponse
{
    private GetMyOperationsCustomerTermsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCustomerTermsDocument? Document { get; private init; }

    public bool Due { get; private init; }

    public static GetMyOperationsCustomerTermsResponse Success(OperationsCustomerTermsDocument document, bool due) => new() { Succeeded = true, Document = document, Due = due };

    public static GetMyOperationsCustomerTermsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetMyOperationsCustomerTermsResponse { Error = error };
    }
}
