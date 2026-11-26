namespace Vixly.Operations.Application.UseCases.CustomerTerms.PublishOperationsCustomerTermsDocument;

// =========================================================
// FILE: PublishOperationsCustomerTermsDocumentRequest.cs
//
// PURPOSE:
// Publish a draft of the terms or privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class PublishOperationsCustomerTermsDocumentRequest
{
    public Guid DocumentId { get; init; }

    // Tell the active customers by email once it takes effect.
    public bool EmailCustomers { get; init; }
}
