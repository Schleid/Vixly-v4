using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;

namespace Vixly.Operations.Application.Delivery;

// =========================================================
// FILE: OperationsDeliveryRouteView.cs
//
// PURPOSE:
// A delivery route loaded for a change (Slice 7 step 3).
//
// RESPONSIBILITIES:
// - The route, its warehouse, its stops, their shipments and the parcels on the route (all tracked)
// - Door pickup step 3: its pickup stops' requests (tracked); Shipments holds the delivery stops' shipments only
//
// IMPORTANT NOTES:
// - Built by the delivery desk only
// =========================================================
public sealed record OperationsDeliveryRouteView(OperationsDeliveryRoute Route, OperationsWarehouse Warehouse, IReadOnlyList<OperationsDeliveryStop> Stops,
    IReadOnlyDictionary<Guid, OperationsShipment> Shipments, IReadOnlyList<OperationsParcel> Parcels)
{
    public IReadOnlyDictionary<Guid, Vixly.Operations.Domain.Collections.OperationsCollectionRequest> Pickups { get; init; } =
        new Dictionary<Guid, Vixly.Operations.Domain.Collections.OperationsCollectionRequest>();

    public IReadOnlyList<OperationsDeliveryStop> DeliveryStops => Stops.Where(stop => !stop.IsPickup).ToList();

    public Vixly.Operations.Domain.Collections.OperationsCollectionRequest? PickupOf(OperationsDeliveryStop stop) =>
        stop.CollectionRequestId is { } id ? Pickups.GetValueOrDefault(id) : null;

    public IReadOnlyList<OperationsParcel> ParcelsOf(Guid shipmentId) => Parcels.Where(parcel => parcel.ShipmentId == shipmentId).ToList();
}
