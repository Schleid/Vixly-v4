using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformIncident.cs
//
// PURPOSE:
// One security incident (owner, 2026-12-03, DPA §8, Florida §501.171).
//
// RESPONSIBILITIES:
// - Record when it was found, what happened and which data it touched
// - Work out the deadlines to tell the companies and the authorities from the periods in Control's settings
// - Close and reopen; never delete
//
// IMPORTANT NOTES:
// - Notes, decisions, files and notifications are lines in the record (PlatformComplianceEntry)
// - Only platform.compliance.manage opens or changes an incident (use cases)
// =========================================================
public sealed class PlatformIncident : AuditableEntity
{
    private PlatformIncident()
    {
        Title = string.Empty;
        WhatHappened = string.Empty;
    }

    private PlatformIncident(DateTimeOffset utcNow)
        : base(utcNow)
    {
        Title = string.Empty;
        WhatHappened = string.Empty;
    }

    public DateTimeOffset FoundUtc { get; private set; }

    public string Title { get; private set; }

    public string WhatHappened { get; private set; }

    public string? DataAffected { get; private set; }

    // The periods in force when the incident was opened, so its deadlines never move.
    public int CompanyHours { get; private set; }

    public int AuthorityDays { get; private set; }

    public DateTimeOffset? ClosedUtc { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public DateTimeOffset TellCompaniesByUtc => FoundUtc.AddHours(CompanyHours);

    public DateTimeOffset TellAuthoritiesByUtc => FoundUtc.AddDays(AuthorityDays);

    public static PlatformIncident Open(DateTimeOffset foundUtc, string? title, string? whatHappened, string? dataAffected, int companyHours, int authorityDays, Guid userId, DateTimeOffset utcNow)
    {
        if (foundUtc > utcNow || foundUtc.Offset != TimeSpan.Zero)
        {
            throw new DomainException(PlatformComplianceErrors.FoundInFuture);
        }

        if (userId == Guid.Empty)
        {
            throw new DomainException(Vixly.Platform.Domain.Legal.PlatformLegalErrors.ActorRequired);
        }

        return new PlatformIncident(utcNow)
        {
            FoundUtc = foundUtc,
            Title = PlatformComplianceText.Required(title, PlatformComplianceLimits.NameMaxLength, PlatformComplianceErrors.TitleRequired),
            WhatHappened = PlatformComplianceText.Required(whatHappened, PlatformComplianceLimits.LongTextMaxLength, PlatformComplianceErrors.NoteRequired),
            DataAffected = PlatformComplianceText.Optional(dataAffected, PlatformComplianceLimits.LongTextMaxLength),
            CompanyHours = Math.Clamp(companyHours, 1, PlatformComplianceLimits.MaxPeriodHours),
            AuthorityDays = Math.Clamp(authorityDays, 1, PlatformComplianceLimits.MaxPeriodDays),
            CreatedByUserId = userId
        };
    }

    public void EnsureOpen()
    {
        if (ClosedUtc is not null)
        {
            throw new DomainException(PlatformComplianceErrors.Closed);
        }
    }

    public void Close(DateTimeOffset utcNow)
    {
        EnsureOpen();
        ClosedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    public void Reopen(DateTimeOffset utcNow)
    {
        if (ClosedUtc is null)
        {
            throw new DomainException(PlatformComplianceErrors.StepInvalid);
        }

        ClosedUtc = null;
        MarkAsModified(utcNow);
    }
}
