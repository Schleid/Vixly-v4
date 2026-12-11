namespace Vixly.Operations.Application.UseCases.CustomerTerms.ExportOperationsCustomerTermsAcceptances;

// =========================================================
// FILE: ExportOperationsCustomerTermsAcceptancesRequest.cs
//
// PURPOSE:
// The acceptances of the company’s terms as a CSV file, with the same filter as the Acceptances tab (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case
// =========================================================
public sealed class ExportOperationsCustomerTermsAcceptancesRequest
{
    public Guid? DocumentId { get; init; }

    public string? Search { get; init; }
}
