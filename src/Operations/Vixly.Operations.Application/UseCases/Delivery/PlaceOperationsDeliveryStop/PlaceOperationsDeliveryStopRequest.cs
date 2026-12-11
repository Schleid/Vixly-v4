namespace Vixly.Operations.Application.UseCases.Delivery.PlaceOperationsDeliveryStop;

// =========================================================
// FILE: PlaceOperationsDeliveryStopRequest.cs
//
// PURPOSE:
// Puts a stop's address on the map by hand (driver and customer apps design 2026-12-10, section 4.1).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Degrees, as phones and maps give them
// =========================================================
public sealed class PlaceOperationsDeliveryStopRequest
{
    public Guid RouteId { get; init; }

    public Guid StopId { get; init; }

    public decimal Latitude { get; init; }

    public decimal Longitude { get; init; }
}
