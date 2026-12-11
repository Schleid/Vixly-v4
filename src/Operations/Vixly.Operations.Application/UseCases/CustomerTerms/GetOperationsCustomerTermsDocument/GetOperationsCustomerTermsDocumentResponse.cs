using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsDocument;

// =========================================================
// FILE: GetOperationsCustomerTermsDocumentResponse.cs
//
// PURPOSE:
// One version, its state, and how many customers its publication would ask (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsCustomerTermsDocumentResponse
{
    private GetOperationsCustomerTermsDocumentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCustomerTermsDocument? Document { get; private init; }

    public OperationsCustomerTermsState State { get; private init; }

    public int Accepted { get; private init; }

    public int CustomersToAsk { get; private init; }

    public string? TimeZone { get; private init; }

    public static GetOperationsCustomerTermsDocumentResponse Success(OperationsCustomerTermsDocument document, OperationsCustomerTermsState state, int accepted, int customersToAsk, string? timeZone) => new() { Succeeded = true, Document = document, State = state, Accepted = accepted, CustomersToAsk = customersToAsk, TimeZone = timeZone };

    public static GetOperationsCustomerTermsDocumentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsCustomerTermsDocumentResponse { Error = error };
    }
}
