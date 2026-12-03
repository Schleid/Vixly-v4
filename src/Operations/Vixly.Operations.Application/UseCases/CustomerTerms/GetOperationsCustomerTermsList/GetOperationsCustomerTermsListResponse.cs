using Vixly.Operations.Application.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsList;

// =========================================================
// FILE: GetOperationsCustomerTermsListResponse.cs
//
// PURPOSE:
// The terms and privacy page: every version with its state and acceptances (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsCustomerTermsListResponse
{
    private GetOperationsCustomerTermsListResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsCustomerTermsRow> Documents { get; private init; } = Array.Empty<OperationsCustomerTermsRow>();

    public string? TimeZone { get; private init; }

    public static GetOperationsCustomerTermsListResponse Success(IReadOnlyList<OperationsCustomerTermsRow> documents, string? timeZone) => new() { Succeeded = true, Documents = documents, TimeZone = timeZone };

    public static GetOperationsCustomerTermsListResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsCustomerTermsListResponse { Error = error };
    }
}
