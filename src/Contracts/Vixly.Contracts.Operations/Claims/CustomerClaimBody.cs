namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimBody.cs
//
// PURPOSE:
// What the customer enters to open a claim (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the shipment, the parcel if one, the kind, when it was found, what happened, the amount and a first file
//
// IMPORTANT NOTES:
// - Kind: loss, damage, shortage or delay; Key: the form's key (ADR-0019)
// - The file is checked by Operations (PDF, PNG or JPEG, 10 MB)
// =========================================================
public sealed record CustomerClaimBody(Guid ShipmentId, Guid? ParcelId, string Kind, DateOnly? FoundOn, string? Description, decimal? AmountClaimed, byte[]? File, string? FileName, string? Key);
