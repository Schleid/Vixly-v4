using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.Tests.Fakes;

// =========================================================
// FILE: FakeComplianceRecords.cs
//
// PURPOSE:
// In-memory service providers, data requests and incidents for use case tests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the records added; answer the reads the use cases need
//
// IMPORTANT NOTES:
// - Test-only; the SQL reads are proven in the infrastructure tests
// =========================================================
internal sealed class FakeComplianceRecords : IPlatformComplianceRepository, IPlatformComplianceRecords
{
    public PlatformComplianceSettings? Settings { get; private set; }

    public List<PlatformServiceProvider> Providers { get; } = new();

    public List<PlatformProviderObjection> Objections { get; } = new();

    public List<PlatformDataRequest> Requests { get; } = new();

    public List<PlatformComplianceEntry> Entries { get; } = new();

    public List<PlatformIncident> Incidents { get; } = new();

    public List<PlatformIncidentCompany> Companies { get; } = new();

    public List<PlatformComplianceTenant> Tenants { get; } = new();

    public Task<PlatformComplianceSettings?> GetSettingsAsync(CancellationToken cancellationToken) => Task.FromResult(Settings);

    public void AddSettings(PlatformComplianceSettings settings) => Settings = settings;

    public void AddProvider(PlatformServiceProvider provider) => Providers.Add(provider);

    public Task<PlatformServiceProvider?> GetProviderAsync(Guid providerId, CancellationToken cancellationToken) => Task.FromResult(Providers.FirstOrDefault(item => item.Id == providerId));

    public void AddObjection(PlatformProviderObjection objection) => Objections.Add(objection);

    public void AddRequest(PlatformDataRequest request) => Requests.Add(request);

    public Task<PlatformDataRequest?> GetRequestAsync(Guid requestId, CancellationToken cancellationToken) => Task.FromResult(Requests.FirstOrDefault(item => item.Id == requestId));

    public void AddEntry(PlatformComplianceEntry entry) => Entries.Add(entry);

    public void AddIncident(PlatformIncident incident) => Incidents.Add(incident);

    public Task<PlatformIncident?> GetIncidentAsync(Guid incidentId, CancellationToken cancellationToken) => Task.FromResult(Incidents.FirstOrDefault(item => item.Id == incidentId));

    public void AddIncidentCompany(PlatformIncidentCompany company) => Companies.Add(company);

    public Task<IReadOnlyList<PlatformIncidentCompany>> ListIncidentCompaniesAsync(Guid incidentId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformIncidentCompany>>(Companies.Where(item => item.PlatformIncidentId == incidentId).ToArray());

    public Task<IReadOnlyList<PlatformServiceProviderItem>> ListProvidersAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformServiceProviderItem>>(Providers.Select(item => new PlatformServiceProviderItem(item.Id, item.Name, item.Purpose, item.DataReceived, item.Country,
            item.Account, item.ContractLink, item.ProcessesCompanyData, item.StartsOn, item.EndsOn, item.NoticeSentUtc, Array.Empty<PlatformProviderObjectionItem>())).ToArray());

    public Task<IReadOnlyList<PlatformPublicProviderItem>> ListPublicProvidersAsync(DateOnly today, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformPublicProviderItem>>(Providers.Where(item => item.ProcessesCompanyData && item.InEffect(today))
            .Select(item => new PlatformPublicProviderItem(item.Name, item.Purpose, item.Country, item.StartsOn)).ToArray());

    public Task<PagedResult<PlatformDataRequestItem>> ListRequestsAsync(PlatformDataRequestStatus? status, bool overdueOnly, DateOnly today, PagedRequest page, CancellationToken cancellationToken)
    {
        PlatformDataRequestItem[] items = Requests.Where(item => (status is null || item.Status == status) && (!overdueOnly || item.Overdue(today))).Select(Item).ToArray();
        return Task.FromResult(new PagedResult<PlatformDataRequestItem>(items, page, items.Length));
    }

    public Task<PlatformDataRequestItem?> GetRequestAsync(Guid requestId, CancellationToken cancellationToken, bool item = true) =>
        Task.FromResult(Requests.Where(request => request.Id == requestId).Select(Item).FirstOrDefault());

    Task<PlatformDataRequestItem?> IPlatformComplianceRecords.GetRequestAsync(Guid requestId, CancellationToken cancellationToken) => GetRequestAsync(requestId, cancellationToken, true);

    public Task<int> CountOverdueRequestsAsync(DateOnly today, CancellationToken cancellationToken) => Task.FromResult(Requests.Count(item => item.Overdue(today)));

    public Task<IReadOnlyList<PlatformComplianceEntryItem>> ListEntriesAsync(PlatformComplianceRecordKind record, Guid recordId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformComplianceEntryItem>>(Entries.Where(item => item.Record == record && item.RecordId == recordId)
            .Select(item => new PlatformComplianceEntryItem(item.Id, item.Kind, item.Text, item.CreatedUtc, "Legal", item.FileName)).ToArray());

    public Task<PlatformComplianceFile?> GetFileAsync(Guid entryId, CancellationToken cancellationToken) =>
        Task.FromResult(Entries.Where(item => item.Id == entryId && item.FileContent != null).Select(item => new PlatformComplianceFile(item.FileName!, item.FileContentType!, item.FileContent!)).FirstOrDefault());

    public Task<PagedResult<PlatformIncidentItem>> ListIncidentsAsync(PagedRequest page, CancellationToken cancellationToken)
    {
        PlatformIncidentItem[] items = Incidents.Select(Item).ToArray();
        return Task.FromResult(new PagedResult<PlatformIncidentItem>(items, page, items.Length));
    }

    Task<PlatformIncidentItem?> IPlatformComplianceRecords.GetIncidentAsync(Guid incidentId, CancellationToken cancellationToken) =>
        Task.FromResult(Incidents.Where(item => item.Id == incidentId).Select(Item).FirstOrDefault());

    Task<IReadOnlyList<PlatformIncidentCompanyItem>> IPlatformComplianceRecords.ListIncidentCompaniesAsync(Guid incidentId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformIncidentCompanyItem>>(Companies.Where(item => item.PlatformIncidentId == incidentId)
            .Select(item => new PlatformIncidentCompanyItem(item.PlatformTenantId, "Company", "TEN", item.NotifiedUtc, item.NoticeText)).ToArray());

    public Task<PlatformComplianceTenant?> FindTenantAsync(string? tenantCode, CancellationToken cancellationToken) =>
        Task.FromResult(Tenants.FirstOrDefault(item => item.Code == tenantCode?.Trim().ToUpperInvariant()));

    public Task<IReadOnlyList<Guid>> ListActiveTenantIdsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Guid>>(Tenants.Select(item => item.Id).ToArray());

    private static PlatformDataRequestItem Item(PlatformDataRequest item) => new(item.Id, item.ReceivedOn, item.RequesterName, item.RequesterContact, item.Channel, item.Kind,
        item.PlatformTenantId, null, item.Details, item.DueOn, item.Status, item.CreatedUtc);

    private PlatformIncidentItem Item(PlatformIncident item) => new(item.Id, item.FoundUtc, item.Title, item.WhatHappened, item.DataAffected, item.TellCompaniesByUtc,
        item.TellAuthoritiesByUtc, item.ClosedUtc, Companies.Count(company => company.PlatformIncidentId == item.Id),
        Companies.Count(company => company.PlatformIncidentId == item.Id && company.NotifiedUtc != null));
}
