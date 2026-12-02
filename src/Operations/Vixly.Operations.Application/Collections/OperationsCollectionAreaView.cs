using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionAreaView.cs
//
// PURPOSE:
// A pickup area as screens and the website show it.
//
// RESPONSIBILITIES:
// - Carry an area's values and its warehouse's name
//
// IMPORTANT NOTES:
// - Built from the domain area; never changes it
// =========================================================
public sealed record OperationsCollectionAreaView(
    Guid Id,
    string Name,
    Guid WarehouseId,
    string WarehouseName,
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
    decimal? MissedFee,
    bool IsActive,
    IReadOnlyList<OperationsCollectionAreaDate> Dates)
{
    public static OperationsCollectionAreaView Of(OperationsCollectionArea area, string warehouseName)
    {
        ArgumentNullException.ThrowIfNull(area);

        return new OperationsCollectionAreaView(area.Id, area.Name, area.WarehouseId, warehouseName, area.PostalCodeList, area.CityList, area.Weekdays, area.WindowFrom, area.WindowTo,
            area.CutoffDays, area.CutoffTime, area.Capacity, area.Fee, area.FeeAmount, area.FreeFromPieces, area.MissedFee, area.IsActive, area.Dates.ToList());
    }
}
