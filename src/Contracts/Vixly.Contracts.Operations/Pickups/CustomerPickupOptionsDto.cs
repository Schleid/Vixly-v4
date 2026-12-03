namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupOptionsDto.cs
//
// PURPOSE:
// The customer’s door pickup form: the area of the address, its dates, the customer’s shipments, and the address and phone to start from.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupOptionsDto(CustomerPickupAreaDto? Area, IReadOnlyList<CustomerPickupDateDto> Dates, IReadOnlyList<CustomerPickupShipmentDto> Shipments, bool NotCovered,
    string Line1, string? Line2, string City, string? Region, string? PostalCode, string CountryCode, string Phone,
    IReadOnlyList<CustomerPickupKindDto>? Kinds = null);
