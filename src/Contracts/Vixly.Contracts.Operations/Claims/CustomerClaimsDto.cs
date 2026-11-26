namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimsDto.cs
//
// PURPOSE:
// The customer's claims on the portal (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the claims, the newest first, and whether the customer may open one
//
// IMPORTANT NOTES:
// - MayOpen follows the company setting (off by default)
// =========================================================
public sealed record CustomerClaimsDto(IReadOnlyList<CustomerClaimSummaryDto> Claims, bool MayOpen);
