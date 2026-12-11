using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionRow.cs
//
// PURPOSE:
// A door pickup request as lists show it (portal and pickup desk).
//
// RESPONSIBILITIES:
// - Carry the request’s values, its area and customer names, and whether it can still be changed
//
// IMPORTANT NOTES:
// - The fee is the one fixed at booking, for the pieces booked
// =========================================================
public sealed record OperationsCollectionRow(
    Guid Id,
    string Number,
    DateOnly PickupDate,
    TimeOnly ReadyFrom,
    TimeOnly WindowTo,
    string AreaName,
    string Address,
    string Phone,
    int Pieces,
    decimal? Weight,
    string Contents,
    string? Note,
    OperationsCollectionStatus Status,
    string? CancelReason,
    decimal Fee,
    string CurrencyCode,
    string CustomerName,
    string? CustomerCode,
    string? ShipmentNumber,
    bool Changeable)
{
    // Step 3 (2026-12-02).
    public int? PiecesTaken { get; init; }

    public string? MissReason { get; init; }

    public string? MissNote { get; init; }

    public bool Withdrawn { get; init; }

    public Guid ShipmentId { get; init; }

    public bool OnRoute { get; init; }

    public bool Billed { get; init; }

    // Owner, 2026-12-02: the pieces by kind ("2 Barrel, 1 Box"), and whether the fee was paid to the driver.
    public string? Kinds { get; init; }

    public bool PaidAtDoor { get; init; }
}
