namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupShipmentDto.cs
//
// PURPOSE:
// One of the customer’s shipments a pickup can be for.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupShipmentDto(Guid Id, string Label);
