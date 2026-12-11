using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.CompanyData;

namespace Vixly.Platform.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: PlatformCompanyDataSettingsRepository.cs
//
// PURPOSE:
// The one row of company data settings (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Implement IPlatformCompanyDataSettingsRepository with EF Core
//
// IMPORTANT NOTES:
// - A row added in this unit of work is found before it is saved
// =========================================================
internal sealed class PlatformCompanyDataSettingsRepository : IPlatformCompanyDataSettingsRepository
{
    private readonly PlatformDbContext _context;

    public PlatformCompanyDataSettingsRepository(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<PlatformCompanyDataSettings?> FindAsync(CancellationToken cancellationToken) =>
        _context.CompanyDataSettings.Local.FirstOrDefault(item => item.Key == PlatformCompanyDataSettings.SingletonKey)
        ?? await _context.CompanyDataSettings.FirstOrDefaultAsync(item => item.Key == PlatformCompanyDataSettings.SingletonKey, cancellationToken);

    public void Add(PlatformCompanyDataSettings settings) => _context.CompanyDataSettings.Add(settings ?? throw new ArgumentNullException(nameof(settings)));
}
