using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: PlatformTenantDataExportRepository.cs
//
// PURPOSE:
// Stores the data exports Control asked for (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - EF Core implementation of IPlatformTenantDataExportRepository
//
// IMPORTANT NOTES:
// - A company’s export is only ever found with its company
// =========================================================
internal sealed class PlatformTenantDataExportRepository : IPlatformTenantDataExportRepository
{
    private readonly PlatformDbContext _context;

    public PlatformTenantDataExportRepository(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(PlatformTenantDataExport export)
    {
        ArgumentNullException.ThrowIfNull(export);

        _context.TenantDataExports.Add(export);
    }

    public Task<PlatformTenantDataExport?> GetAsync(Guid platformTenantId, Guid exportId, CancellationToken cancellationToken) =>
        _context.TenantDataExports.FirstOrDefaultAsync(item => item.Id == exportId && item.PlatformTenantId == platformTenantId, cancellationToken);

    public async Task<IReadOnlyList<PlatformTenantDataExport>> ListAsync(Guid platformTenantId, int take, CancellationToken cancellationToken) =>
        await _context.TenantDataExports.AsNoTracking().Where(item => item.PlatformTenantId == platformTenantId)
            .OrderByDescending(item => item.CreatedUtc).Take(Math.Clamp(take, 1, 50)).ToListAsync(cancellationToken);
}
