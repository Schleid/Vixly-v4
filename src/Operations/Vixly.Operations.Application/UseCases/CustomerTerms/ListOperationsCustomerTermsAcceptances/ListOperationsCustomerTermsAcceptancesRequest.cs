namespace Vixly.Operations.Application.UseCases.CustomerTerms.ListOperationsCustomerTermsAcceptances;

// =========================================================
// FILE: ListOperationsCustomerTermsAcceptancesRequest.cs
//
// PURPOSE:
// Settings → Terms and privacy → Acceptances: who accepted which version, when, how, from which address and browser (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case
// =========================================================
public sealed class ListOperationsCustomerTermsAcceptancesRequest
{
    public Guid? DocumentId { get; init; }

    public string? Search { get; init; }

    public int Page { get; init; } = 1;
}
