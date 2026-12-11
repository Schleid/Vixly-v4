namespace Vixly.Operations.Application.UseCases.Claims.GetMyOperationsClaim;

// =========================================================
// FILE: GetMyOperationsClaimRequest.cs
//
// PURPOSE:
// One of the customer's claims: what it claims, its step, the messages, its files and the decision (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetMyOperationsClaimRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public Guid ClaimId { get; init; }

}
