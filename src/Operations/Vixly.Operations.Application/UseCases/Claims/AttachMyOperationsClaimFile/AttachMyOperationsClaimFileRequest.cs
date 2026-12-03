namespace Vixly.Operations.Application.UseCases.Claims.AttachMyOperationsClaimFile;

// =========================================================
// FILE: AttachMyOperationsClaimFileRequest.cs
//
// PURPOSE:
// The customer adds a file to one of its claims: photos, the purchase invoice, the receipt signed at delivery (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AttachMyOperationsClaimFileRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public Guid ClaimId { get; init; }

    public byte[]? Content { get; init; }

    public string? FileName { get; init; }

    // The form's key: the same form sent again changes nothing (ADR-0019).
    public string CommandKey { get; init; } = string.Empty;

}
