using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsCustomerTerms;

// =========================================================
// FILE: AcceptMyOperationsCustomerTermsResponse.cs
//
// PURPOSE:
// The signed-in customer accepts the company's terms in effect (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class AcceptMyOperationsCustomerTermsResponse
{
    private AcceptMyOperationsCustomerTermsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static AcceptMyOperationsCustomerTermsResponse Success() => new() { Succeeded = true };

    public static AcceptMyOperationsCustomerTermsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new AcceptMyOperationsCustomerTermsResponse { Error = error };
    }
}
