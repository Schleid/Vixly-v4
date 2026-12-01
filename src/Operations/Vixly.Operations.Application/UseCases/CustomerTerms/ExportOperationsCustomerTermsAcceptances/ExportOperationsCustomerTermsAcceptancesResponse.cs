using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.ExportOperationsCustomerTermsAcceptances;

// =========================================================
// FILE: ExportOperationsCustomerTermsAcceptancesResponse.cs
//
// PURPOSE:
// The acceptances of the company’s terms as a CSV file, with the same filter as the Acceptances tab (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class ExportOperationsCustomerTermsAcceptancesResponse
{
    private ExportOperationsCustomerTermsAcceptancesResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsCustomerTermsAcceptanceLine> Lines { get; private init; } = Array.Empty<OperationsCustomerTermsAcceptanceLine>();

    public static ExportOperationsCustomerTermsAcceptancesResponse Success(IReadOnlyList<OperationsCustomerTermsAcceptanceLine> lines) => new() { Succeeded = true, Lines = lines };

    public static ExportOperationsCustomerTermsAcceptancesResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ExportOperationsCustomerTermsAcceptancesResponse { Error = error };
    }
}
