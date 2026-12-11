using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsCollectionAreaRepository.cs
//
// PURPOSE:
// Reads and adds the company's pickup areas (door pickup, 2026-12-01).
//
// RESPONSIBILITIES:
// - Implement IOperationsCollectionAreaRepository
//
// IMPORTANT NOTES:
// - The company filter of the context applies
// =========================================================
internal sealed class OperationsCollectionAreaRepository : IOperationsCollectionAreaRepository
{
    private readonly OperationsDbContext _context;

    public OperationsCollectionAreaRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsCollectionArea area) => _context.CollectionAreas.Add(area ?? throw new ArgumentNullException(nameof(area)));

    public async Task<IReadOnlyList<OperationsCollectionArea>> ListAsync(CancellationToken cancellationToken) =>
        await _context.CollectionAreas.AsNoTracking().OrderBy(area => area.Name).Take(OperationsCollectionArea.MaxAreas).ToListAsync(cancellationToken);

    public Task<OperationsCollectionArea?> GetAsync(Guid areaId, CancellationToken cancellationToken) =>
        _context.CollectionAreas.FirstOrDefaultAsync(area => area.Id == areaId, cancellationToken);

    public Task<bool> AnyActiveAsync(CancellationToken cancellationToken) => _context.CollectionAreas.AnyAsync(area => area.IsActive, cancellationToken);
}
