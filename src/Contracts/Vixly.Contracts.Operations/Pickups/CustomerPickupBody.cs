namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupBody.cs
//
// PURPOSE:
// A door pickup the customer books.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupBody(Guid ShipmentId, string? Line1, string? Line2, string? City, string? Region, string? PostalCode, string? CountryCode, DateOnly Date,
    TimeOnly ReadyFrom, string? Phone, int Pieces, decimal? Weight, string? Contents, string? Note, Guid? RequestKey, string? PortalSlug,
    IReadOnlyList<CustomerPickupKindLineDto>? Kinds = null);
