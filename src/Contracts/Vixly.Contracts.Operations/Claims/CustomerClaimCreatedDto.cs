namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimCreatedDto.cs
//
// PURPOSE:
// The claim the customer just opened (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry its id and number
//
// IMPORTANT NOTES:
// - None
// =========================================================
public sealed record CustomerClaimCreatedDto(Guid ClaimId, string Number);
