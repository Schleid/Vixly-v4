namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsDocument;

// =========================================================
// FILE: GetOperationsCustomerTermsDocumentRequest.cs
//
// PURPOSE:
// One version of the company's terms or privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsCustomerTermsDocumentRequest
{
    public Guid DocumentId { get; init; }
}
