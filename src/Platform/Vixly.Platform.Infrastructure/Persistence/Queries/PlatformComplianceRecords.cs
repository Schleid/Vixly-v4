using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Infrastructure.Persistence.Queries;

// =========================================================
// FILE: PlatformComplianceRecords.cs
//
// PURPOSE:
// Read side of the service providers, data requests and incidents (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - List and open the records with company and staff names
// - Find a company by its code; list the active companies
//
// IMPORTANT NOTES:
// - No tracking; files are read only when asked for
// =========================================================
internal sealed class PlatformComplianceRecords : IPlatformComplianceRecords
{
    private readonly PlatformDbContext _context;

    public PlatformComplianceRecords(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<PlatformServiceProviderItem>> ListProvidersAsync(CancellationToken cancellationToken)
    {
        List<PlatformServiceProvider> providers = await _context.ServiceProviders.AsNoTracking().OrderBy(item => item.EndsOn != null).ThenBy(item => item.Name).ToListAsync(cancellationToken);
        var objections = await (from objection in _context.ProviderObjections.AsNoTracking()
                                join tenant in _context.Tenants.AsNoTracking() on objection.PlatformTenantId equals tenant.Id
                                join user in _context.Users.AsNoTracking() on objection.RecordedByUserId equals user.Id into users
                                from user in users.DefaultIfEmpty()
                                orderby objection.CreatedUtc descending
                                select new PlatformProviderObjectionItem(objection.PlatformServiceProviderId, tenant.Id, tenant.Company.TradingName ?? tenant.Company.LegalName, tenant.TenantCode,
                                    objection.Note, objection.CreatedUtc, user == null ? null : user.FirstName + " " + user.LastName))
            .ToListAsync(cancellationToken);

        return providers.Select(item => new PlatformServiceProviderItem(item.Id, item.Name, item.Purpose, item.DataReceived, item.Country, item.Account, item.ContractLink,
            item.ProcessesCompanyData, item.StartsOn, item.EndsOn, item.NoticeSentUtc, objections.Where(objection => objection.ProviderId == item.Id).ToArray())).ToArray();
    }

    public async Task<IReadOnlyList<PlatformPublicProviderItem>> ListPublicProvidersAsync(DateOnly today, CancellationToken cancellationToken)
    {
        return await _context.ServiceProviders.AsNoTracking()
            .Where(item => item.ProcessesCompanyData && item.StartsOn <= today && (item.EndsOn == null || item.EndsOn > today))
            .OrderBy(item => item.Name)
            .Select(item => new PlatformPublicProviderItem(item.Name, item.Purpose, item.Country, item.StartsOn))
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<PlatformDataRequestItem>> ListRequestsAsync(PlatformDataRequestStatus? status, bool overdueOnly, DateOnly today, PagedRequest page,
        CancellationToken cancellationToken)
    {
        IQueryable<PlatformDataRequest> requests = _context.DataRequests.AsNoTracking();

        if (status is { } value)
        {
            requests = requests.Where(item => item.Status == value);
        }

        if (overdueOnly)
        {
            requests = Overdue(requests, today);
        }

        int total = await requests.CountAsync(cancellationToken);
        List<PlatformDataRequestItem> items = await Items(requests.OrderBy(item => item.Status == PlatformDataRequestStatus.Closed).ThenBy(item => item.DueOn).Skip(page.Skip).Take(page.PageSize))
            .ToListAsync(cancellationToken);
        return new PagedResult<PlatformDataRequestItem>(items, page, total);
    }

    public Task<PlatformDataRequestItem?> GetRequestAsync(Guid requestId, CancellationToken cancellationToken) =>
        Items(_context.DataRequests.AsNoTracking().Where(item => item.Id == requestId)).FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountOverdueRequestsAsync(DateOnly today, CancellationToken cancellationToken) =>
        Overdue(_context.DataRequests.AsNoTracking(), today).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<PlatformComplianceEntryItem>> ListEntriesAsync(PlatformComplianceRecordKind record, Guid recordId, CancellationToken cancellationToken)
    {
        return await (from entry in _context.ComplianceEntries.AsNoTracking()
                      join user in _context.Users.AsNoTracking() on entry.CreatedByUserId equals user.Id into users
                      from user in users.DefaultIfEmpty()
                      where entry.Record == record && entry.RecordId == recordId
                      orderby entry.CreatedUtc, entry.Id
                      select new PlatformComplianceEntryItem(entry.Id, entry.Kind, entry.Text, entry.CreatedUtc, user == null ? null : user.FirstName + " " + user.LastName, entry.FileName))
            .ToListAsync(cancellationToken);
    }

    public async Task<PlatformComplianceFile?> GetFileAsync(Guid entryId, CancellationToken cancellationToken)
    {
        var file = await _context.ComplianceEntries.AsNoTracking().Where(item => item.Id == entryId && item.FileContent != null)
            .Select(item => new { item.FileName, item.FileContentType, item.FileContent }).FirstOrDefaultAsync(cancellationToken);
        return file is null ? null : new PlatformComplianceFile(file.FileName!, file.FileContentType!, file.FileContent!);
    }

    public async Task<PagedResult<PlatformIncidentItem>> ListIncidentsAsync(PagedRequest page, CancellationToken cancellationToken)
    {
        int total = await _context.Incidents.CountAsync(cancellationToken);
        List<PlatformIncident> incidents = await _context.Incidents.AsNoTracking().OrderBy(item => item.ClosedUtc != null).ThenByDescending(item => item.FoundUtc)
            .Skip(page.Skip).Take(page.PageSize).ToListAsync(cancellationToken);
        return new PagedResult<PlatformIncidentItem>(await ItemsAsync(incidents, cancellationToken), page, total);
    }

    public async Task<PlatformIncidentItem?> GetIncidentAsync(Guid incidentId, CancellationToken cancellationToken)
    {
        List<PlatformIncident> incidents = await _context.Incidents.AsNoTracking().Where(item => item.Id == incidentId).ToListAsync(cancellationToken);
        return (await ItemsAsync(incidents, cancellationToken)).FirstOrDefault();
    }

    public async Task<IReadOnlyList<PlatformIncidentCompanyItem>> ListIncidentCompaniesAsync(Guid incidentId, CancellationToken cancellationToken)
    {
        return await (from company in _context.IncidentCompanies.AsNoTracking()
                      join tenant in _context.Tenants.AsNoTracking() on company.PlatformTenantId equals tenant.Id
                      where company.PlatformIncidentId == incidentId
                      orderby tenant.TenantCode
                      select new PlatformIncidentCompanyItem(tenant.Id, tenant.Company.TradingName ?? tenant.Company.LegalName, tenant.TenantCode, company.NotifiedUtc, company.NoticeText))
            .ToListAsync(cancellationToken);
    }

    public async Task<PlatformComplianceTenant?> FindTenantAsync(string? tenantCode, CancellationToken cancellationToken)
    {
        string code = tenantCode?.Trim().ToUpperInvariant() ?? string.Empty;
        return code.Length == 0 ? null : await _context.Tenants.AsNoTracking().Where(tenant => tenant.TenantCode == code)
            .Select(tenant => new PlatformComplianceTenant(tenant.Id, tenant.Company.TradingName ?? tenant.Company.LegalName, tenant.TenantCode)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> ListActiveTenantIdsAsync(CancellationToken cancellationToken)
    {
        return await _context.Tenants.AsNoTracking().Where(tenant => tenant.Status == PlatformTenantStatus.Active || tenant.Status == PlatformTenantStatus.Suspended)
            .Select(tenant => tenant.Id).ToListAsync(cancellationToken);
    }

    private static IQueryable<PlatformDataRequest> Overdue(IQueryable<PlatformDataRequest> requests, DateOnly today) =>
        requests.Where(item => item.Status != PlatformDataRequestStatus.Answered && item.Status != PlatformDataRequestStatus.Closed && item.DueOn < today);

    private IQueryable<PlatformDataRequestItem> Items(IQueryable<PlatformDataRequest> requests) =>
        from request in requests
        join tenant in _context.Tenants.AsNoTracking() on request.PlatformTenantId equals tenant.Id into tenants
        from tenant in tenants.DefaultIfEmpty()
        select new PlatformDataRequestItem(request.Id, request.ReceivedOn, request.RequesterName, request.RequesterContact, request.Channel, request.Kind, request.PlatformTenantId,
            tenant == null ? null : (tenant.Company.TradingName ?? tenant.Company.LegalName) + " (" + tenant.TenantCode + ")", request.Details, request.DueOn, request.Status, request.CreatedUtc);

    private async Task<IReadOnlyList<PlatformIncidentItem>> ItemsAsync(IReadOnlyList<PlatformIncident> incidents, CancellationToken cancellationToken)
    {
        List<Guid> ids = incidents.Select(item => item.Id).ToList();
        var counts = await _context.IncidentCompanies.AsNoTracking().Where(item => ids.Contains(item.PlatformIncidentId))
            .GroupBy(item => item.PlatformIncidentId)
            .Select(group => new { Id = group.Key, Companies = group.Count(), Notified = group.Count(item => item.NotifiedUtc != null) })
            .ToListAsync(cancellationToken);

        return incidents.Select(item =>
        {
            var count = counts.FirstOrDefault(row => row.Id == item.Id);
            return new PlatformIncidentItem(item.Id, item.FoundUtc, item.Title, item.WhatHappened, item.DataAffected, item.TellCompaniesByUtc, item.TellAuthoritiesByUtc, item.ClosedUtc,
                count?.Companies ?? 0, count?.Notified ?? 0);
        }).ToArray();
    }
}
