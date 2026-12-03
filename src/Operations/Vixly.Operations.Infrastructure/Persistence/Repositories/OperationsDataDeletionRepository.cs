using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Deletions;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsDataDeletionRepository.cs
//
// PURPOSE:
// The deletions of closed companies’ data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Implement IOperationsDataDeletionRepository with EF Core
//
// IMPORTANT NOTES:
// - Scoped to the company by the context’s filters; the list of companies with work runs in the system scope
// =========================================================
internal sealed class OperationsDataDeletionRepository : IOperationsDataDeletionRepository
{
    private readonly OperationsDbContext _context;

    public OperationsDataDeletionRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsDataDeletion deletion) => _context.DataDeletions.Add(deletion ?? throw new ArgumentNullException(nameof(deletion)));

    public Task<OperationsDataDeletion?> FindByPlatformRequestAsync(Guid platformRequestId, CancellationToken cancellationToken) =>
        _context.DataDeletions.FirstOrDefaultAsync(item => item.PlatformRequestId == platformRequestId, cancellationToken);

    public Task<OperationsDataDeletion?> FindOpenAsync(CancellationToken cancellationToken) =>
        _context.DataDeletions.OrderBy(item => item.CreatedUtc).FirstOrDefaultAsync(item => item.Status != OperationsDataDeletionStatus.Done, cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListTenantsWithWorkAsync(CancellationToken cancellationToken) =>
        await _context.DataDeletions.AsNoTracking().Where(item => item.Status != OperationsDataDeletionStatus.Done)
            .Select(item => item.TenantId).Distinct().Take(100).ToListAsync(cancellationToken);
}
