using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: PlatformTenantDeletionRepository.cs
//
// PURPOSE:
// The deletions of closed companies’ data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Implement IPlatformTenantDeletionRepository with EF Core
//
// IMPORTANT NOTES:
// - Every list is capped; the job runs again within the hour
// =========================================================
internal sealed class PlatformTenantDeletionRepository : IPlatformTenantDeletionRepository
{
    private static readonly PlatformTenantDeletionStatus[] Closed = { PlatformTenantDeletionStatus.Deleted, PlatformTenantDeletionStatus.Cancelled };

    private readonly PlatformDbContext _context;

    public PlatformTenantDeletionRepository(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(PlatformTenantDeletion deletion) => _context.TenantDeletions.Add(deletion ?? throw new ArgumentNullException(nameof(deletion)));

    public Task<PlatformTenantDeletion?> GetAsync(Guid deletionId, CancellationToken cancellationToken) =>
        _context.TenantDeletions.FirstOrDefaultAsync(item => item.Id == deletionId, cancellationToken);

    public Task<PlatformTenantDeletion?> GetOpenAsync(Guid platformTenantId, CancellationToken cancellationToken) =>
        _context.TenantDeletions.FirstOrDefaultAsync(item => item.PlatformTenantId == platformTenantId && !Closed.Contains(item.Status), cancellationToken);

    public async Task<IReadOnlyList<PlatformTenantDeletion>> ListAsync(Guid platformTenantId, int take, CancellationToken cancellationToken) =>
        await _context.TenantDeletions.AsNoTracking().Where(item => item.PlatformTenantId == platformTenantId).OrderByDescending(item => item.CreatedUtc)
            .Take(Math.Clamp(take, 1, 100)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListOpenIdsAsync(int take, CancellationToken cancellationToken) =>
        await _context.TenantDeletions.AsNoTracking().Where(item => !Closed.Contains(item.Status)).OrderBy(item => item.DueUtc).Select(item => item.Id)
            .Take(Math.Clamp(take, 1, 1000)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListDeletedNotClearedIdsAsync(int take, CancellationToken cancellationToken) =>
        await _context.TenantDeletions.AsNoTracking().Where(item => item.Status == PlatformTenantDeletionStatus.Deleted && item.CleanedUtc == null)
            .OrderBy(item => item.DeletedUtc).Select(item => item.Id).Take(Math.Clamp(take, 1, 1000)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListClosedWithoutDeletionAsync(int take, CancellationToken cancellationToken) =>
        await _context.Tenants.AsNoTracking()
            .Where(tenant => (tenant.Status == PlatformTenantStatus.Deactivated || tenant.Status == PlatformTenantStatus.Banned)
                && !_context.TenantDeletions.Any(item => item.PlatformTenantId == tenant.Id && item.Status != PlatformTenantDeletionStatus.Cancelled))
            .OrderBy(tenant => tenant.StatusChangedUtc).Select(tenant => tenant.Id).Take(Math.Clamp(take, 1, 1000)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListSubscriptionEndedAsync(DateTimeOffset cutoffUtc, int take, CancellationToken cancellationToken) =>
        await _context.Tenants.AsNoTracking()
            .Where(tenant => tenant.Status == PlatformTenantStatus.Active
                && _context.Subscriptions.Any(item => item.PlatformTenantId == tenant.Id)
                && !_context.Subscriptions.Any(item => item.PlatformTenantId == tenant.Id && (item.Status != PlatformSubscriptionStatus.Ended || item.EndedUtc > cutoffUtc)))
            .OrderBy(tenant => tenant.Id).Select(tenant => tenant.Id).Take(Math.Clamp(take, 1, 1000)).ToListAsync(cancellationToken);
}
