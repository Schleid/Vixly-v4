namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupBookedDto.cs
//
// PURPOSE:
// The door pickup just booked.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupBookedDto(Guid RequestId, string Number);
