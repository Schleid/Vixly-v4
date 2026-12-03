namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupDateDto.cs
//
// PURPOSE:
// A date a pickup can be booked on, and whether it is full.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupDateDto(DateOnly Date, bool Full);
