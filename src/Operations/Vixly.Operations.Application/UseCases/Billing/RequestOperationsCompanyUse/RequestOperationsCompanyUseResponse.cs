using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.RequestOperationsCompanyUse;

// =========================================================
// FILE: RequestOperationsCompanyUseResponse.cs
//
// PURPOSE:
// The outcome of asking for company use (owner, 2026-11-05, C-4).
//
// RESPONSIBILITIES:
// - Carry the request made, or why it was refused
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class RequestOperationsCompanyUseResponse
{
    private RequestOperationsCompanyUseResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid CreditNoteId { get; private init; }

    public static RequestOperationsCompanyUseResponse Success(Guid creditNoteId) => new() { Succeeded = true, CreditNoteId = creditNoteId };

    public static RequestOperationsCompanyUseResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new RequestOperationsCompanyUseResponse { Error = error };
    }
}
