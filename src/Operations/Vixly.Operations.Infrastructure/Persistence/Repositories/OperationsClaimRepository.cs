using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsClaimRepository.cs
//
// PURPOSE:
// EF Core store for claim cases (Slice 5B step 2 (built 2026-11-06)).
//
// RESPONSIBILITIES:
// - Implement IOperationsClaimRepository
//
// IMPORTANT NOTES:
// - The tenant query filter scopes every read
// =========================================================
internal sealed class OperationsClaimRepository : IOperationsClaimRepository
{
    private readonly OperationsDbContext _context;

    public OperationsClaimRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsClaim claim) => _context.Claims.Add(claim ?? throw new ArgumentNullException(nameof(claim)));

    public Task<OperationsClaim?> GetAsync(Guid claimId, CancellationToken cancellationToken) =>
        _context.Claims.FirstOrDefaultAsync(item => item.Id == claimId, cancellationToken);

    public async Task<IReadOnlyList<OperationsClaim>> ListOpenAsync(Guid shipmentId, OperationsClaimKind kind, CancellationToken cancellationToken) =>
        await _context.Claims.AsNoTracking().Where(item => item.ShipmentId == shipmentId && item.Kind == kind && item.Status != OperationsClaimStatus.Closed)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsClaim>> ListForCustomerAsync(Guid customerId, int max, CancellationToken cancellationToken) =>
        await _context.Claims.AsNoTracking().Where(item => item.CustomerId == customerId).OrderByDescending(item => item.CreatedUtc).Take(max).ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<OperationsClaim> Items, int TotalCount)> ListAsync(IReadOnlyCollection<Guid> warehouseIds, OperationsClaimFilter filter, int page, int pageSize,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouseIds);
        ArgumentNullException.ThrowIfNull(filter);
        List<Guid> warehouses = warehouseIds.ToList();
        List<OperationsClaimStatus> statuses = filter.Statuses.ToList();
        IQueryable<OperationsClaim> query = _context.Claims.AsNoTracking().Where(item => warehouses.Contains(item.WarehouseId) && statuses.Contains(item.Status));

        if (filter.WarehouseId is { } warehouse)
        {
            query = query.Where(item => item.WarehouseId == warehouse);
        }

        if (filter.CustomerId is { } customer)
        {
            query = query.Where(item => item.CustomerId == customer);
        }

        int total = await query.CountAsync(cancellationToken);
        List<OperationsClaim> items = await query.OrderBy(item => item.DeadlineOn == null).ThenBy(item => item.DeadlineOn).ThenBy(item => item.CreatedUtc)
            .Skip((Math.Max(page, 1) - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }
}
