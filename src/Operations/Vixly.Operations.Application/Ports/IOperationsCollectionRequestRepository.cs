using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCollectionRequestRepository.cs
//
// PURPOSE:
// The company’s door pickup requests (door pickup design 2026-12-01, step 2).
//
// RESPONSIBILITIES:
// - Read, count and add requests
//
// IMPORTANT NOTES:
// - Tracked unless said; the caller saves through the unit of work
// =========================================================
public interface IOperationsCollectionRequestRepository
{
    void Add(OperationsCollectionRequest request);

    Task<OperationsCollectionRequest?> GetAsync(Guid requestId, CancellationToken cancellationToken);

    // Read only, newest pickup date first.
    Task<IReadOnlyList<OperationsCollectionRequest>> ListForCustomerAsync(Guid customerId, CancellationToken cancellationToken);

    // Read only, by date then number; any status, or only these.
    Task<IReadOnlyList<OperationsCollectionRequest>> ListAsync(DateOnly from, DateOnly to, Guid? areaId, CancellationToken cancellationToken,
        IReadOnlyCollection<OperationsCollectionStatus>? statuses = null);

    // Step 3: tracked, for a route's pickup stops.
    Task<IReadOnlyList<OperationsCollectionRequest>> ListByIdsForUpdateAsync(IReadOnlyCollection<Guid> requestIds, CancellationToken cancellationToken);

    // Step 3: read only; requested and on no route, at a warehouse, from a date on.
    Task<IReadOnlyList<OperationsCollectionRequest>> ListWaitingAsync(Guid warehouseId, DateOnly from, CancellationToken cancellationToken);

    // Step 3: tracked; a shipment's pickups (its booking waits for them; its invoice bills them).
    Task<IReadOnlyList<OperationsCollectionRequest>> ListForShipmentForUpdateAsync(Guid shipmentId, CancellationToken cancellationToken);

    // Step 3: tracked; requested and on no route (withdrawn when the plan loses door pickup).
    Task<IReadOnlyList<OperationsCollectionRequest>> ListRequestedForUpdateAsync(int take, CancellationToken cancellationToken);

    // Step 3: system scope; the companies with requests on no route.
    Task<IReadOnlyList<Guid>> ListTenantsWithRequestedAsync(CancellationToken cancellationToken);

    // Requests not cancelled, per date, for an area's capacity.
    Task<IReadOnlyDictionary<DateOnly, int>> CountByDateAsync(Guid areaId, DateOnly from, DateOnly to, CancellationToken cancellationToken);
}
