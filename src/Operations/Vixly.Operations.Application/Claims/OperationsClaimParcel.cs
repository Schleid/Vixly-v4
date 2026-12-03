namespace Vixly.Operations.Application.Claims;

// =========================================================
// FILE: OperationsClaimParcel.cs
//
// PURPOSE:
// What Vixly already knows about a parcel of a claim, shown beside the customer's evidence (Slice 5B step 2 (built 2026-11-06), design section 5).
//
// RESPONSIBILITIES:
// - Its number, what was declared and its value, its weight, whether it was received damaged, how many photos it has
//
// IMPORTANT NOTES:
// - Read-only; the parcel page holds the photos and every scan
// =========================================================
public sealed record OperationsClaimParcel(Guid Id, string? Number, string? Contents, decimal? DeclaredValue, decimal? WeightKg, bool ArrivedDamaged, int Photos, bool Concerned);
