using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionOptions.cs
//
// PURPOSE:
// What a door pickup can be booked for at an address: the area, its dates and the customer’s shipments.
//
// RESPONSIBILITIES:
// - Carry the choices of the booking form
//
// IMPORTANT NOTES:
// - Area null with NotCovered when no area in use serves the address
// =========================================================
public sealed record OperationsCollectionOptions(
    OperationsCollectionAreaView? Area,
    IReadOnlyList<OperationsCollectionDate> Dates,
    IReadOnlyList<OperationsCollectionShipmentChoice> Shipments,
    bool NotCovered,
    string CurrencyCode)
{
    // Owner, 2026-12-02: the company's item types, for the pieces by kind (none: the form asks only for the number of pieces).
    public IReadOnlyList<OperationsCollectionKindChoice> Kinds { get; init; } = Array.Empty<OperationsCollectionKindChoice>();
}
