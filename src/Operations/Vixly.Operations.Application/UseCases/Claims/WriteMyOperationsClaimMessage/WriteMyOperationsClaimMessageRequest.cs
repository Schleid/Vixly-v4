namespace Vixly.Operations.Application.UseCases.Claims.WriteMyOperationsClaimMessage;

// =========================================================
// FILE: WriteMyOperationsClaimMessageRequest.cs
//
// PURPOSE:
// The customer writes on one of its claims; a claim waiting for the customer goes back to the handler (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class WriteMyOperationsClaimMessageRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public Guid ClaimId { get; init; }

    public string? Text { get; init; }

    // The form's key: the same form sent again changes nothing (ADR-0019).
    public string CommandKey { get; init; } = string.Empty;

}
