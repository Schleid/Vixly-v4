using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformComplianceRecords.cs
//
// PURPOSE:
// Read side of the service providers, data requests and incidents (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - List and open the records with names resolved
// - Find a company by its code; list the active companies to tell
//
// IMPORTANT NOTES:
// - Read only; no tracking
// =========================================================
public interface IPlatformComplianceRecords
{
    Task<IReadOnlyList<PlatformServiceProviderItem>> ListProvidersAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PlatformPublicProviderItem>> ListPublicProvidersAsync(DateOnly today, CancellationToken cancellationToken);

    Task<PagedResult<PlatformDataRequestItem>> ListRequestsAsync(PlatformDataRequestStatus? status, bool overdueOnly, DateOnly today, PagedRequest page, CancellationToken cancellationToken);

    Task<PlatformDataRequestItem?> GetRequestAsync(Guid requestId, CancellationToken cancellationToken);

    Task<int> CountOverdueRequestsAsync(DateOnly today, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlatformComplianceEntryItem>> ListEntriesAsync(PlatformComplianceRecordKind record, Guid recordId, CancellationToken cancellationToken);

    Task<PlatformComplianceFile?> GetFileAsync(Guid entryId, CancellationToken cancellationToken);

    Task<PagedResult<PlatformIncidentItem>> ListIncidentsAsync(PagedRequest page, CancellationToken cancellationToken);

    Task<PlatformIncidentItem?> GetIncidentAsync(Guid incidentId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlatformIncidentCompanyItem>> ListIncidentCompaniesAsync(Guid incidentId, CancellationToken cancellationToken);

    Task<PlatformComplianceTenant?> FindTenantAsync(string? tenantCode, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListActiveTenantIdsAsync(CancellationToken cancellationToken);
}
