using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Exports;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsDataExportRepository.cs
//
// PURPOSE:
// The company data exports (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Implement IOperationsDataExportRepository with EF Core
//
// IMPORTANT NOTES:
// - Scoped to the company by the context's filters, except the system-scope list and the link look-up
// =========================================================
internal sealed class OperationsDataExportRepository : IOperationsDataExportRepository
{
    private readonly OperationsDbContext _context;

    public OperationsDataExportRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsDataExport export) => _context.DataExports.Add(export ?? throw new ArgumentNullException(nameof(export)));

    public Task<OperationsDataExport?> GetAsync(Guid exportId, CancellationToken cancellationToken) =>
        _context.DataExports.FirstOrDefaultAsync(item => item.Id == exportId, cancellationToken);

    public Task<OperationsDataExport?> LatestAsync(CancellationToken cancellationToken) =>
        _context.DataExports.AsNoTracking().Where(item => item.RequestedByUserId != null).OrderByDescending(item => item.CreatedUtc).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsDataExport>> ListOpenAsync(CancellationToken cancellationToken) =>
        await _context.DataExports.Where(item => item.Status == OperationsDataExportStatus.Waiting || item.Status == OperationsDataExportStatus.Building)
            .OrderBy(item => item.CreatedUtc).Take(20).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsDataExport>> ListExpiredAsync(DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        await _context.DataExports.Where(item => item.Status == OperationsDataExportStatus.Ready && item.ExpiresUtc <= utcNow).Take(50).ToListAsync(cancellationToken);

    public Task<OperationsDataExport?> FindByPlatformRequestAsync(Guid platformRequestId, CancellationToken cancellationToken) =>
        _context.DataExports.AsNoTracking().FirstOrDefaultAsync(item => item.PlatformRequestId == platformRequestId, cancellationToken);

    // The link names its company, so the company filter stays on.
    public Task<OperationsDataExport?> FindByLinkHashAsync(string linkHash, CancellationToken cancellationToken) =>
        _context.DataExports.FirstOrDefaultAsync(item => item.LinkHash == linkHash, cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListTenantsWithWorkAsync(DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        await _context.DataExports.AsNoTracking()
            .Where(item => item.Status == OperationsDataExportStatus.Waiting || item.Status == OperationsDataExportStatus.Building
                || (item.Status == OperationsDataExportStatus.Ready && item.ExpiresUtc <= utcNow))
            .Select(item => item.TenantId).Distinct().Take(1000).ToListAsync(cancellationToken);
}
