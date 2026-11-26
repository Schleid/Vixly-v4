using Vixly.Operations.Application.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.RecordOperationsCustomerTermsAcceptance;

// =========================================================
// FILE: RecordOperationsCustomerTermsAcceptanceResponse.cs
//
// PURPOSE:
// A customer accepts the company's terms at the counter: signed on screen, or on paper scanned (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class RecordOperationsCustomerTermsAcceptanceResponse
{
    private RecordOperationsCustomerTermsAcceptanceResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static RecordOperationsCustomerTermsAcceptanceResponse Success() => new() { Succeeded = true };

    public static RecordOperationsCustomerTermsAcceptanceResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new RecordOperationsCustomerTermsAcceptanceResponse { Error = error };
    }
}
