namespace Vixly.Operations.Application.UseCases.Delivery.ChangeOperationsDeliveryRoute;

// =========================================================
// FILE: ChangeOperationsDeliveryRouteRequest.cs
//
// PURPOSE:
// Change a planned route: add shipments waiting, take a stop off, move a stop up or down (Slice 7 step 3, R-7).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ChangeOperationsDeliveryRouteRequest
{
    public Guid RouteId { get; init; }

    public IReadOnlyList<Guid> AddShipmentIds { get; init; } = Array.Empty<Guid>();

    // Door pickup step 3: pickups of the route's date at its warehouse.
    public IReadOnlyList<Guid> AddPickupIds { get; init; } = Array.Empty<Guid>();

    public Guid? RemoveStopId { get; init; }

    public Guid? MoveStopId { get; init; }

    public bool Up { get; init; }

    // Driver and customer apps (2026-12-10): order the stops from the closest to the farthest.
    public bool Order { get; init; }
}
