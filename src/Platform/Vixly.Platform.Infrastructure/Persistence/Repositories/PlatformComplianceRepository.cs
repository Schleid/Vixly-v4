using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Compliance;

namespace Vixly.Platform.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: PlatformComplianceRepository.cs
//
// PURPOSE:
// Write side of the service providers, data requests, incidents and the compliance settings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Add and load tracked records; the unit of work saves them
//
// IMPORTANT NOTES:
// - Records are never deleted
// =========================================================
internal sealed class PlatformComplianceRepository : IPlatformComplianceRepository
{
    private readonly PlatformDbContext _context;

    public PlatformComplianceRepository(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<PlatformComplianceSettings?> GetSettingsAsync(CancellationToken cancellationToken) =>
        _context.ComplianceSettings.Local.FirstOrDefault() ?? await _context.ComplianceSettings.FirstOrDefaultAsync(item => item.Key == PlatformComplianceSettings.SingletonKey, cancellationToken);

    public void AddSettings(PlatformComplianceSettings settings) => _context.ComplianceSettings.Add(settings);

    public void AddProvider(PlatformServiceProvider provider) => _context.ServiceProviders.Add(provider);

    public async Task<PlatformServiceProvider?> GetProviderAsync(Guid providerId, CancellationToken cancellationToken) =>
        _context.ServiceProviders.Local.FirstOrDefault(item => item.Id == providerId) ?? await _context.ServiceProviders.FirstOrDefaultAsync(item => item.Id == providerId, cancellationToken);

    public void AddObjection(PlatformProviderObjection objection) => _context.ProviderObjections.Add(objection);

    public void AddRequest(PlatformDataRequest request) => _context.DataRequests.Add(request);

    public async Task<PlatformDataRequest?> GetRequestAsync(Guid requestId, CancellationToken cancellationToken) =>
        _context.DataRequests.Local.FirstOrDefault(item => item.Id == requestId) ?? await _context.DataRequests.FirstOrDefaultAsync(item => item.Id == requestId, cancellationToken);

    public void AddEntry(PlatformComplianceEntry entry) => _context.ComplianceEntries.Add(entry);

    public void AddIncident(PlatformIncident incident) => _context.Incidents.Add(incident);

    public async Task<PlatformIncident?> GetIncidentAsync(Guid incidentId, CancellationToken cancellationToken) =>
        _context.Incidents.Local.FirstOrDefault(item => item.Id == incidentId) ?? await _context.Incidents.FirstOrDefaultAsync(item => item.Id == incidentId, cancellationToken);

    public void AddIncidentCompany(PlatformIncidentCompany company) => _context.IncidentCompanies.Add(company);

    public async Task<IReadOnlyList<PlatformIncidentCompany>> ListIncidentCompaniesAsync(Guid incidentId, CancellationToken cancellationToken)
    {
        List<PlatformIncidentCompany> stored = await _context.IncidentCompanies.Where(item => item.PlatformIncidentId == incidentId).ToListAsync(cancellationToken);
        return stored.Concat(_context.IncidentCompanies.Local.Where(item => item.PlatformIncidentId == incidentId && !stored.Contains(item))).ToArray();
    }
}
