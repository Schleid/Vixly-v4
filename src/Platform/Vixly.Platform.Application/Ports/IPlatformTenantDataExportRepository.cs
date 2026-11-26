using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformTenantDataExportRepository.cs
//
// PURPOSE:
// Stores the data exports Control asked for (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Add one; find one of a company; list a company’s newest
//
// IMPORTANT NOTES:
// - Tracked unless said; the caller saves
// =========================================================
public interface IPlatformTenantDataExportRepository
{
    void Add(PlatformTenantDataExport export);

    Task<PlatformTenantDataExport?> GetAsync(Guid platformTenantId, Guid exportId, CancellationToken cancellationToken);

    // Newest first, read only.
    Task<IReadOnlyList<PlatformTenantDataExport>> ListAsync(Guid platformTenantId, int take, CancellationToken cancellationToken);
}
