namespace Vixly.Operations.Application.UseCases.Claims.WriteOperationsClaimEntry;

// =========================================================
// FILE: WriteOperationsClaimEntryRequest.cs
//
// PURPOSE:
// A handler writes to the customer (a message, on the customer's claim) or an internal note, never shown to the customer (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class WriteOperationsClaimEntryRequest
{
    public Guid ClaimId { get; init; }

    public bool Message { get; init; }

    public string? Text { get; init; }

    // The form sent again (a double click) changes nothing (ADR-0019).
    public string? CommandKey { get; init; }

    // Where the customer's email links to (the company's portal address).
    public string? PortalSlug { get; init; }
}
