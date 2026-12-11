namespace Vixly.Operations.Application.Bundles;

// =========================================================
// FILE: OperationsInnerBundleRow.cs
//
// PURPOSE:
// A small bundle inside a hub bundle, as the bundle pages list it (owner, 2026-11-05, H-4, H-6).
//
// RESPONSIBILITIES:
// - Carry its number, its town, its parcels and its weight as closed
//
// IMPORTANT NOTES:
// - Weight in kilograms; the page shows the company's unit
// =========================================================
public sealed record OperationsInnerBundleRow(Guid BundleId, string Number, string Destination, int ParcelCount, decimal? WeightKg);
