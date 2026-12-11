namespace Vixly.Operations.Application.UseCases.Claims.AttachOperationsClaimFile;

// =========================================================
// FILE: AttachOperationsClaimFileRequest.cs
//
// PURPOSE:
// A handler adds evidence to a claim: photos, the purchase invoice, the receipt signed at delivery (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AttachOperationsClaimFileRequest
{
    public Guid ClaimId { get; init; }

    public byte[]? Content { get; init; }

    public string? FileName { get; init; }

    // The form sent again (a double click) changes nothing (ADR-0019).
    public string? CommandKey { get; init; }
}
