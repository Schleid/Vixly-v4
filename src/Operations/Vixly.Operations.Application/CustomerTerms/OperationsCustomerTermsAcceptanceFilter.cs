namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsAcceptanceFilter.cs
//
// PURPOSE:
// Which acceptances the Acceptances tab and its CSV show (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry one version or all, and the words searched on the customer’s name, number or email
//
// IMPORTANT NOTES:
// - The search is trimmed and cut to SearchMaxLength
// =========================================================
public sealed record OperationsCustomerTermsAcceptanceFilter
{
    public const int SearchMaxLength = 100;

    public OperationsCustomerTermsAcceptanceFilter(Guid? documentId, string? search)
    {
        DocumentId = documentId is { } id && id != Guid.Empty ? id : null;
        string text = search?.Trim() ?? string.Empty;
        Search = text.Length == 0 ? null : text.Length > SearchMaxLength ? text[..SearchMaxLength] : text;
    }

    public Guid? DocumentId { get; }

    public string? Search { get; }
}
