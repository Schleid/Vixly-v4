using Vixly.Operations.Domain.Exports;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsDataExportRepository.cs
//
// PURPOSE:
// The company data exports (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Read and add exports
//
// IMPORTANT NOTES:
// - Tracked unless said; the caller saves through the unit of work
// =========================================================
public interface IOperationsDataExportRepository
{
    void Add(OperationsDataExport export);

    Task<OperationsDataExport?> GetAsync(Guid exportId, CancellationToken cancellationToken);

    // The newest, read only.
    Task<OperationsDataExport?> LatestAsync(CancellationToken cancellationToken);

    // Waiting or building, tracked.
    Task<IReadOnlyList<OperationsDataExport>> ListOpenAsync(CancellationToken cancellationToken);

    // Ready whose time is up, tracked.
    Task<IReadOnlyList<OperationsDataExport>> ListExpiredAsync(DateTimeOffset utcNow, CancellationToken cancellationToken);

    Task<OperationsDataExport?> FindByLinkHashAsync(string linkHash, CancellationToken cancellationToken);

    // The export made for one of Control's requests, if any.
    Task<OperationsDataExport?> FindByPlatformRequestAsync(Guid platformRequestId, CancellationToken cancellationToken);

    // System scope: companies with an export waiting, or one to expire.
    Task<IReadOnlyList<Guid>> ListTenantsWithWorkAsync(DateTimeOffset utcNow, CancellationToken cancellationToken);
}
