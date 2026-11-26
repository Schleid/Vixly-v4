namespace Vixly.Operations.Application.UseCases.CustomerTerms.RecordOperationsCustomerTermsAcceptance;

// =========================================================
// FILE: RecordOperationsCustomerTermsAcceptanceRequest.cs
//
// PURPOSE:
// A customer accepts the company's terms at the counter: signed on screen, or on paper scanned (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class RecordOperationsCustomerTermsAcceptanceRequest
{
    public Guid CustomerId { get; init; }

    public Guid DocumentId { get; init; }

    // True: signed on paper and scanned; false: signed on the screen.
    public bool OnPaper { get; init; }

    public byte[]? Evidence { get; init; }
}
