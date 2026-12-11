using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformIncidentCompany.cs
//
// PURPOSE:
// A company affected by an incident, and when and how it was told (owner, 2026-12-03, DPA §8).
//
// RESPONSIBILITIES:
// - Name the company; keep the time and the exact text of the notice once sent
//
// IMPORTANT NOTES:
// - A company is told once; the notice text is kept as sent
// =========================================================
public sealed class PlatformIncidentCompany : AuditableEntity
{
    private PlatformIncidentCompany()
    {
    }

    private PlatformIncidentCompany(Guid incidentId, Guid tenantId, DateTimeOffset utcNow)
        : base(utcNow)
    {
        PlatformIncidentId = incidentId;
        PlatformTenantId = tenantId;
    }

    public Guid PlatformIncidentId { get; private set; }

    public Guid PlatformTenantId { get; private set; }

    public DateTimeOffset? NotifiedUtc { get; private set; }

    public string? NoticeText { get; private set; }

    public static PlatformIncidentCompany Add(Guid incidentId, Guid tenantId, DateTimeOffset utcNow)
    {
        if (incidentId == Guid.Empty || tenantId == Guid.Empty)
        {
            throw new DomainException(PlatformComplianceErrors.CompanyRequired);
        }

        return new PlatformIncidentCompany(incidentId, tenantId, utcNow);
    }

    public void Notified(string? text, DateTimeOffset utcNow)
    {
        if (NotifiedUtc is not null)
        {
            return;
        }

        NoticeText = PlatformComplianceText.Required(text, PlatformComplianceLimits.LongTextMaxLength, PlatformComplianceErrors.NoticeRequired);
        NotifiedUtc = utcNow;
        MarkAsModified(utcNow);
    }
}
