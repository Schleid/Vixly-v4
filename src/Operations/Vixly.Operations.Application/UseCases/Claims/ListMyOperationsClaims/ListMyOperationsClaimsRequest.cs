namespace Vixly.Operations.Application.UseCases.Claims.ListMyOperationsClaims;

// =========================================================
// FILE: ListMyOperationsClaimsRequest.cs
//
// PURPOSE:
// The customer's claims on the portal, the newest first (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListMyOperationsClaimsRequest
{
    public string SessionToken { get; init; } = string.Empty;

}
