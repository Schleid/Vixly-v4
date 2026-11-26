namespace Vixly.Operations.Application.Bundles;

// =========================================================
// FILE: OperationsForwardItem.cs
//
// PURPOSE:
// A package or a closed bundle waiting at a hub to go on to its town (owner, 2026-11-05, H-10).
//
// RESPONSIBILITIES:
// - Carry its number, its shipment for a package, its pieces, its weight and since when it waits
//
// IMPORTANT NOTES:
// - Weight in kilograms; the page shows the company's unit
// =========================================================
public sealed record OperationsForwardItem(Guid Id, string Number, string? ShipmentNumber, int Pieces, decimal WeightKg, DateTimeOffset? Since)
{
    // Held (customs, a hold, an inspection): it waits here until released (H-12).
    public bool Held { get; init; }
}
