namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionDraft.cs
//
// PURPOSE:
// What a customer or staff member enters to book a door pickup.
//
// RESPONSIBILITIES:
// - Carry the shipment, the address, the date and what is picked up
//
// IMPORTANT NOTES:
// - Checked by the booking and the domain
// =========================================================
public sealed record OperationsCollectionDraft(
    Guid ShipmentId,
    string? Line1,
    string? Line2,
    string? City,
    string? Region,
    string? PostalCode,
    string? CountryCode,
    DateOnly Date,
    TimeOnly ReadyFrom,
    string? Phone,
    int Pieces,
    decimal? Weight,
    string? Contents,
    string? Note,
    Guid? RequestKey)
{
    // Owner, 2026-12-02: the pieces by kind (optional); when given, the pieces are their total.
    public IReadOnlyList<OperationsCollectionKindDraft> Kinds { get; init; } = Array.Empty<OperationsCollectionKindDraft>();
}
