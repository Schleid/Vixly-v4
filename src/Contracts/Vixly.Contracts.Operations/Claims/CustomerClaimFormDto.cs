namespace Vixly.Contracts.Operations.Claims;

// =========================================================
// FILE: CustomerClaimFormDto.cs
//
// PURPOSE:
// The form to open a claim on one of the customer's shipments (Claims step 3, owner 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the shipment, its parcels to choose from and the currency of the amount
//
// IMPORTANT NOTES:
// - Only the customer's own booked shipment
// =========================================================
public sealed record CustomerClaimFormDto(Guid ShipmentId, string Shipment, IReadOnlyList<Vixly.Contracts.Operations.Packages.CustomerChoiceDto> Parcels, string CurrencyCode);
