using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: FakeTenantDataExportStore.cs
//
// PURPOSE:
// In-memory data export requests for the tests (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Keep the requests in a list
//
// IMPORTANT NOTES:
// - Saving is the shared fake store
// =========================================================
internal sealed class FakeTenantDataExportStore : IPlatformTenantDataExportRepository
{
    public List<PlatformTenantDataExport> Exports { get; } = new();

    public void Add(PlatformTenantDataExport export) => Exports.Add(export);

    public Task<PlatformTenantDataExport?> GetAsync(Guid platformTenantId, Guid exportId, CancellationToken cancellationToken) =>
        Task.FromResult(Exports.FirstOrDefault(item => item.Id == exportId && item.PlatformTenantId == platformTenantId));

    public Task<IReadOnlyList<PlatformTenantDataExport>> ListAsync(Guid platformTenantId, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformTenantDataExport>>(Exports.Where(item => item.PlatformTenantId == platformTenantId)
            .OrderByDescending(item => item.CreatedUtc).Take(take).ToList());
}
