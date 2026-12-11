using Vixly.Platform.Domain.CompanyData;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformCompanyDataSettingsRepository.cs
//
// PURPOSE:
// The one row of company data settings (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Find and add the row
//
// IMPORTANT NOTES:
// - Tracked; the caller saves through the unit of work
// =========================================================
public interface IPlatformCompanyDataSettingsRepository
{
    Task<PlatformCompanyDataSettings?> FindAsync(CancellationToken cancellationToken);

    void Add(PlatformCompanyDataSettings settings);
}
