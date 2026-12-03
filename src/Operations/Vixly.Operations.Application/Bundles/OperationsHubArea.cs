using Vixly.Operations.Domain.Bundles;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Shipments;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.Bundles;

// =========================================================
// FILE: OperationsHubArea.cs
//
// PURPOSE:
// A hub's service area and the refusals that name it (owner, 2026-11-05, H-2, H-4).
//
// RESPONSIBILITIES:
// - The area: the hub and every warehouse served through it
// - Why a shipment does not belong in a bundle, naming the town and the hub that serves it
//
// IMPORTANT NOTES:
// - Read from the company's warehouse list, remembered per request (P-3): no query per scan
// - A destination bundle answers as it always did
// =========================================================
public static class OperationsHubArea
{
    public static IReadOnlySet<Guid> Of(Guid hubId, IEnumerable<OperationsWarehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        HashSet<Guid> area = warehouses.Where(warehouse => warehouse.HubWarehouseId == hubId).Select(warehouse => warehouse.Id).ToHashSet();
        area.Add(hubId);
        return area;
    }

    public static IReadOnlySet<Guid> Of(OperationsBundle bundle, IEnumerable<OperationsWarehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        return bundle.IsHub && bundle.DestinationWarehouseId is { } hub ? Of(hub, warehouses) : new HashSet<Guid>();
    }

    // The bundle's own answer, with the town and its hub named when a hub bundle refuses it for its destination (H-4).
    public static Error? Refuses(OperationsBundle bundle, OperationsShipment shipment, IReadOnlyCollection<OperationsWarehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(shipment);
        ArgumentNullException.ThrowIfNull(warehouses);

        if (!bundle.IsHub)
        {
            return bundle.Refuses(shipment);
        }

        Error? refused = bundle.Refuses(shipment, Of(bundle, warehouses));
        return OperationsBundleErrors.WrongDestination.Equals(refused) ? Named(shipment.DestinationWarehouseId, warehouses) : refused;
    }

    // A small bundle refused for its destination, named the same way.
    public static Error Named(Guid? destinationWarehouseId, IReadOnlyCollection<OperationsWarehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(warehouses);

        if (destinationWarehouseId is not { } to || warehouses.FirstOrDefault(item => item.Id == to) is not { } town)
        {
            return OperationsBundleErrors.OutsideArea;
        }

        return town.HubWarehouseId is { } hubId && warehouses.FirstOrDefault(item => item.Id == hubId) is { } hub
            ? OperationsBundleErrors.WrongArea(town.Name, hub.Name)
            : OperationsBundleErrors.TownOutsideArea(town.Name);
    }
}
