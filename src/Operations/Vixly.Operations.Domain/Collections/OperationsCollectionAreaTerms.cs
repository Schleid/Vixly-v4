namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionAreaTerms.cs
//
// PURPOSE:
// What staff enter for a pickup area (door pickup design 2026-12-01, sections 4.1 and 5).
//
// RESPONSIBILITIES:
// - Carry the values; the area checks them
//
// IMPORTANT NOTES:
// - Postal codes and cities as typed; the area normalizes them
// =========================================================
public sealed record OperationsCollectionAreaTerms(
    string? Name,
    Guid WarehouseId,
    IReadOnlyList<string> PostalCodes,
    IReadOnlyList<string> Cities,
    OperationsCollectionWeekdays Weekdays,
    TimeOnly WindowFrom,
    TimeOnly WindowTo,
    int CutoffDays,
    TimeOnly CutoffTime,
    int? Capacity,
    OperationsCollectionFee Fee,
    decimal FeeAmount,
    int? FreeFromPieces,
    decimal? MissedFee);
