using Vixly.Platform.Domain.Compliance;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformComplianceRepository.cs
//
// PURPOSE:
// Write side of the service providers, data requests, incidents and the compliance settings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Add and load the records; the unit of work saves them
//
// IMPORTANT NOTES:
// - Records are never deleted
// =========================================================
public interface IPlatformComplianceRepository
{
    Task<PlatformComplianceSettings?> GetSettingsAsync(CancellationToken cancellationToken);

    void AddSettings(PlatformComplianceSettings settings);

    void AddProvider(PlatformServiceProvider provider);

    Task<PlatformServiceProvider?> GetProviderAsync(Guid providerId, CancellationToken cancellationToken);

    void AddObjection(PlatformProviderObjection objection);

    void AddRequest(PlatformDataRequest request);

    Task<PlatformDataRequest?> GetRequestAsync(Guid requestId, CancellationToken cancellationToken);

    void AddEntry(PlatformComplianceEntry entry);

    void AddIncident(PlatformIncident incident);

    Task<PlatformIncident?> GetIncidentAsync(Guid incidentId, CancellationToken cancellationToken);

    void AddIncidentCompany(PlatformIncidentCompany company);

    Task<IReadOnlyList<PlatformIncidentCompany>> ListIncidentCompaniesAsync(Guid incidentId, CancellationToken cancellationToken);
}
