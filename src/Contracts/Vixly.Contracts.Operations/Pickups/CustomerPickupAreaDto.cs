namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupAreaDto.cs
//
// PURPOSE:
// A pickup area as the customer’s booking form shows it (door pickup, 2026-12-02).
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupAreaDto(string Name, TimeOnly WindowFrom, TimeOnly WindowTo, int CutoffDays, TimeOnly CutoffTime, string Fee, decimal FeeAmount, int? FreeFromPieces,
    decimal? MissedFee, string CurrencyCode);
