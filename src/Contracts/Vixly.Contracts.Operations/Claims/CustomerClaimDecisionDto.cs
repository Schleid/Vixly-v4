namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimDecisionDto.cs
//
// PURPOSE:
// The decision on a customer's claim (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the outcome, the reason the customer sees and the amounts
//
// IMPORTANT NOTES:
// - Outcome: accepted, partly_accepted or denied
// =========================================================
public sealed record CustomerClaimDecisionDto(string Outcome, string? Reason, decimal? Deductible, decimal? Reduction, decimal? Offered, DateTimeOffset? DecidedUtc);
