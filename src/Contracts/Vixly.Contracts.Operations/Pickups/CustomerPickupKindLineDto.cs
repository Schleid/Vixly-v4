namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupKindLineDto.cs
//
// PURPOSE:
// A line of a door pickup’s pieces by kind as the customer typed it: an item type and a count.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupKindLineDto(Guid ItemTypeId, int Count);
