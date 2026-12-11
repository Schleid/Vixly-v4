namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupKindDto.cs
//
// PURPOSE:
// One of the company’s item types for a door pickup’s pieces by kind (owner, 2026-12-02: optional).
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupKindDto(Guid Id, string Name);
