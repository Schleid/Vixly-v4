namespace Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPickupCalendar;

// =========================================================
// FILE: GetOperationsPublicPickupCalendarRequest.cs
//
// PURPOSE:
// The website's Pickup calendar: the company's pickup areas and, for a postal code or an area, the next dates (door pickup design 2026-12-01, section 4.2).
//
// RESPONSIBILITIES:
// - Carry the visitor's postal code or chosen area
//
// IMPORTANT NOTES:
// - Anonymous; the postal code is never stored
// =========================================================
public sealed class GetOperationsPublicPickupCalendarRequest
{
    public string? PostalCode { get; init; }

    public Guid? AreaId { get; init; }
}
