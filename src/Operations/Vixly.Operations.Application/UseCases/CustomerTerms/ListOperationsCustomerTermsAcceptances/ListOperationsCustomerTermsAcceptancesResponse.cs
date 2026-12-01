using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.ListOperationsCustomerTermsAcceptances;

// =========================================================
// FILE: ListOperationsCustomerTermsAcceptancesResponse.cs
//
// PURPOSE:
// Settings → Terms and privacy → Acceptances: who accepted which version, when, how, from which address and browser (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class ListOperationsCustomerTermsAcceptancesResponse
{
    private ListOperationsCustomerTermsAcceptancesResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsCustomerTermsAcceptanceLine> Lines { get; private init; } = Array.Empty<OperationsCustomerTermsAcceptanceLine>();

    public int Total { get; private init; }

    public int Page { get; private init; } = 1;

    public IReadOnlyList<OperationsCustomerTermsRow> Versions { get; private init; } = Array.Empty<OperationsCustomerTermsRow>();

    public string? TimeZone { get; private init; }

    public static ListOperationsCustomerTermsAcceptancesResponse Success(IReadOnlyList<OperationsCustomerTermsAcceptanceLine> lines, int total, int page, IReadOnlyList<OperationsCustomerTermsRow> versions, string? timeZone) =>
        new() { Succeeded = true, Lines = lines, Total = total, Page = page, Versions = versions, TimeZone = timeZone };

    public static ListOperationsCustomerTermsAcceptancesResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ListOperationsCustomerTermsAcceptancesResponse { Error = error };
    }
}
