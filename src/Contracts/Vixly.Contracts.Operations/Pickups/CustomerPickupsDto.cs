namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupsDto.cs
//
// PURPOSE:
// The customer’s door pickups, newest first, and whether a new one can be booked.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupsDto(IReadOnlyList<CustomerPickupDto> Pickups, bool Offered);
