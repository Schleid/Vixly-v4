namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimSettlementDto.cs
//
// PURPOSE:
// How a customer's claim was settled (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the way it was paid, the amount and when
//
// IMPORTANT NOTES:
// - Method: credit_on_account, refund or other
// =========================================================
public sealed record CustomerClaimSettlementDto(string Method, decimal Amount, DateTimeOffset? SettledUtc);
