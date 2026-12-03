using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPickupCalendar;

// =========================================================
// FILE: GetOperationsPublicPickupCalendarResponse.cs
//
// PURPOSE:
// The result of: the website's Pickup calendar: the company's pickup areas and, for a postal code or an area, the next dates (door pickup design 2026-12-01, section 4.2).
//
// RESPONSIBILITIES:
// - Carry the areas, the area found and its dates
//
// IMPORTANT NOTES:
// - Not found while the page is not shown (plan, setting or no active area)
// =========================================================
public sealed class GetOperationsPublicPickupCalendarResponse
{
    private GetOperationsPublicPickupCalendarResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsCollectionAreaView> Areas { get; private init; } = Array.Empty<OperationsCollectionAreaView>();

    // The area of the postal code, or the one chosen; null when none was asked or none covers it.
    public OperationsCollectionAreaView? Area { get; private init; }

    public IReadOnlyList<DateOnly> Dates { get; private init; } = Array.Empty<DateOnly>();

    // A postal code was typed and no area serves it.
    public bool NotCovered { get; private init; }

    public string CurrencyCode { get; private init; } = string.Empty;

    public static GetOperationsPublicPickupCalendarResponse Success(IReadOnlyList<OperationsCollectionAreaView> areas, OperationsCollectionAreaView? area, IReadOnlyList<DateOnly> dates,
        bool notCovered, string currencyCode)
    {
        return new GetOperationsPublicPickupCalendarResponse { Succeeded = true, Areas = areas, Area = area, Dates = dates, NotCovered = notCovered, CurrencyCode = currencyCode };
    }

    public static GetOperationsPublicPickupCalendarResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsPublicPickupCalendarResponse { Error = error };
    }
}
