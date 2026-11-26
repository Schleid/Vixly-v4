using Vixly.Operations.Application.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsStatus;

// =========================================================
// FILE: GetOperationsCustomerTermsStatusResponse.cs
//
// PURPOSE:
// A customer's acceptance of the company's terms, for staff (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsCustomerTermsStatusResponse
{
    private GetOperationsCustomerTermsStatusResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCustomerTermsView? Status { get; private init; }

    public static GetOperationsCustomerTermsStatusResponse Success(OperationsCustomerTermsView status) => new() { Succeeded = true, Status = status };

    public static GetOperationsCustomerTermsStatusResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsCustomerTermsStatusResponse { Error = error };
    }
}
