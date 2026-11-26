namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimSummaryDto.cs
//
// PURPOSE:
// One claim in the customer's list (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the number, the step, the kind, the shipment and when it was opened
//
// IMPORTANT NOTES:
// - Status and Kind are lowercase codes the portal words; the step is the customer's view (no insurer step)
// =========================================================
public sealed record CustomerClaimSummaryDto(Guid ClaimId, string Number, string Status, string Kind, string Shipment, DateTimeOffset OpenedUtc);
