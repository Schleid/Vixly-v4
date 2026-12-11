using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformProviderObjection.cs
//
// PURPOSE:
// A company's objection to a service provider (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Record which company objected to which provider, the note and who recorded it
//
// IMPORTANT NOTES:
// - Added, never changed; the DPA lets the company cancel with a refund, handled in billing
// =========================================================
public sealed class PlatformProviderObjection : AuditableEntity
{
    private PlatformProviderObjection()
    {
        Note = string.Empty;
    }

    private PlatformProviderObjection(Guid providerId, Guid tenantId, string note, Guid userId, DateTimeOffset utcNow)
        : base(utcNow)
    {
        PlatformServiceProviderId = providerId;
        PlatformTenantId = tenantId;
        Note = note;
        RecordedByUserId = userId;
    }

    public Guid PlatformServiceProviderId { get; private set; }

    public Guid PlatformTenantId { get; private set; }

    public string Note { get; private set; }

    public Guid RecordedByUserId { get; private set; }

    public static PlatformProviderObjection Record(Guid providerId, Guid tenantId, string? note, Guid userId, DateTimeOffset utcNow)
    {
        if (tenantId == Guid.Empty)
        {
            throw new DomainException(PlatformComplianceErrors.CompanyRequired);
        }

        return new PlatformProviderObjection(providerId, tenantId, PlatformComplianceText.Required(note, PlatformComplianceLimits.LongTextMaxLength, PlatformComplianceErrors.NoteRequired),
            userId == Guid.Empty ? throw new DomainException(Vixly.Platform.Domain.Legal.PlatformLegalErrors.ActorRequired) : userId, utcNow);
    }
}
