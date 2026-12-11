using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsCollectionRequestRepository.cs
//
// PURPOSE:
// Reads, counts and adds door pickup requests (door pickup step 2, 2026-12-02).
//
// RESPONSIBILITIES:
// - Implement IOperationsCollectionRequestRepository
//
// IMPORTANT NOTES:
// - The company filter of the context applies
// - Lists are capped
// =========================================================
internal sealed class OperationsCollectionRequestRepository : IOperationsCollectionRequestRepository
{
    private const int MaxRows = 500;

    private readonly OperationsDbContext _context;

    public OperationsCollectionRequestRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsCollectionRequest request) => _context.CollectionRequests.Add(request ?? throw new ArgumentNullException(nameof(request)));

    public Task<OperationsCollectionRequest?> GetAsync(Guid requestId, CancellationToken cancellationToken) =>
        _context.CollectionRequests.FirstOrDefaultAsync(request => request.Id == requestId, cancellationToken);

    public async Task<IReadOnlyList<OperationsCollectionRequest>> ListForCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        await _context.CollectionRequests.AsNoTracking().Where(request => request.CustomerId == customerId)
            .OrderByDescending(request => request.PickupDate).ThenByDescending(request => request.CreatedUtc).Take(100).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsCollectionRequest>> ListAsync(DateOnly from, DateOnly to, Guid? areaId, CancellationToken cancellationToken,
        IReadOnlyCollection<OperationsCollectionStatus>? statuses = null)
    {
        IQueryable<OperationsCollectionRequest> query = _context.CollectionRequests.AsNoTracking()
            .Where(request => request.PickupDate >= from && request.PickupDate <= to && (areaId == null || request.AreaId == areaId));

        if (statuses is { Count: > 0 })
        {
            List<OperationsCollectionStatus> wanted = statuses.ToList();
            query = query.Where(request => wanted.Contains(request.Status));
        }

        return await query.OrderBy(request => request.PickupDate).ThenBy(request => request.Number).Take(MaxRows).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OperationsCollectionRequest>> ListByIdsForUpdateAsync(IReadOnlyCollection<Guid> requestIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requestIds);

        if (requestIds.Count == 0)
        {
            return Array.Empty<OperationsCollectionRequest>();
        }

        List<Guid> ids = requestIds.Distinct().ToList();
        return await _context.CollectionRequests.Where(request => ids.Contains(request.Id)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OperationsCollectionRequest>> ListWaitingAsync(Guid warehouseId, DateOnly from, CancellationToken cancellationToken) =>
        await _context.CollectionRequests.AsNoTracking()
            .Where(request => request.WarehouseId == warehouseId && request.Status == OperationsCollectionStatus.Requested && request.RouteId == null && request.PickupDate >= from)
            .OrderBy(request => request.PickupDate).ThenBy(request => request.Number).Take(MaxRows).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsCollectionRequest>> ListForShipmentForUpdateAsync(Guid shipmentId, CancellationToken cancellationToken) =>
        await _context.CollectionRequests.Where(request => request.ShipmentId == shipmentId).OrderBy(request => request.CreatedUtc).Take(50).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsCollectionRequest>> ListRequestedForUpdateAsync(int take, CancellationToken cancellationToken) =>
        await _context.CollectionRequests.Where(request => request.Status == OperationsCollectionStatus.Requested && request.RouteId == null)
            .OrderBy(request => request.PickupDate).Take(Math.Clamp(take, 1, MaxRows)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListTenantsWithRequestedAsync(CancellationToken cancellationToken) =>
        await _context.CollectionRequests.AsNoTracking().Where(request => request.Status == OperationsCollectionStatus.Requested && request.RouteId == null)
            .Select(request => request.TenantId).Distinct().OrderBy(id => id).Take(10_000).ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<DateOnly, int>> CountByDateAsync(Guid areaId, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        await _context.CollectionRequests.AsNoTracking()
            .Where(request => request.AreaId == areaId && request.PickupDate >= from && request.PickupDate <= to && request.Status != OperationsCollectionStatus.Cancelled)
            .GroupBy(request => request.PickupDate)
            .Select(group => new { Date = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.Date, item => item.Count, cancellationToken);
}
