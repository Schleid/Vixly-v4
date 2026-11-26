namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimDto.cs
//
// PURPOSE:
// One of the customer's claims, as the customer sees it (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry what it claims, its step, the decision and settlement once made, the messages and the customer's own files
//
// IMPORTANT NOTES:
// - Never internal notes, staff names, the reserve, recoveries or the insurer's details
// - Open: whether the customer can still write or add files
// =========================================================
public sealed record CustomerClaimDto(Guid ClaimId, string Number, string Status, string Kind, string Shipment, IReadOnlyList<string> Parcels, DateOnly FoundOn, string Description,
    decimal? AmountClaimed, string CurrencyCode, DateTimeOffset OpenedUtc, bool Open, CustomerClaimDecisionDto? Decision, CustomerClaimSettlementDto? Settlement,
    IReadOnlyList<CustomerClaimMessageDto> Messages, IReadOnlyList<CustomerClaimFileDto> Files);
