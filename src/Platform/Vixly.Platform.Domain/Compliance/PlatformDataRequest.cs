using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformDataRequest.cs
//
// PURPOSE:
// A request about personal data that reached TechCrafters (owner, 2026-12-03, DPA §7.1, Privacy Policy §9).
//
// RESPONSIBILITIES:
// - Record who asked, how, what, about which company (or TechCrafters' own data), when it arrived and its deadline
// - Move through forwarded, answered and closed; a closed request can be reopened
//
// IMPORTANT NOTES:
// - The deadline comes from Control's settings when the request is logged
// - Every step is also a line in the record (PlatformComplianceEntry), never edited
// =========================================================
public sealed class PlatformDataRequest : AuditableEntity
{
    private PlatformDataRequest()
    {
        RequesterName = string.Empty;
        Details = string.Empty;
    }

    private PlatformDataRequest(DateTimeOffset utcNow)
        : base(utcNow)
    {
        RequesterName = string.Empty;
        Details = string.Empty;
    }

    public DateOnly ReceivedOn { get; private set; }

    public string RequesterName { get; private set; }

    public string? RequesterContact { get; private set; }

    public PlatformDataRequestChannel Channel { get; private set; }

    public PlatformDataRequestKind Kind { get; private set; }

    // Null: about TechCrafters' own data (Privacy Policy §9); set: about a company's data (forwarded to it, DPA §7.1).
    public Guid? PlatformTenantId { get; private set; }

    public string Details { get; private set; }

    public DateOnly DueOn { get; private set; }

    public PlatformDataRequestStatus Status { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public bool Overdue(DateOnly today) => Status != PlatformDataRequestStatus.Closed && Status != PlatformDataRequestStatus.Answered && DueOn < today;

    public static PlatformDataRequest Log(DateOnly receivedOn, string? requesterName, string? requesterContact, PlatformDataRequestChannel channel, PlatformDataRequestKind kind,
        Guid? tenantId, string? details, int answerDays, Guid userId, DateTimeOffset utcNow)
    {
        if (!Enum.IsDefined(channel) || !Enum.IsDefined(kind) || userId == Guid.Empty || tenantId == Guid.Empty)
        {
            throw new DomainException(PlatformComplianceErrors.StepInvalid);
        }

        if (receivedOn > DateOnly.FromDateTime(utcNow.UtcDateTime))
        {
            throw new DomainException(PlatformComplianceErrors.FoundInFuture);
        }

        return new PlatformDataRequest(utcNow)
        {
            ReceivedOn = receivedOn,
            RequesterName = PlatformComplianceText.Required(requesterName, PlatformComplianceLimits.NameMaxLength, PlatformComplianceErrors.RequesterRequired),
            RequesterContact = PlatformComplianceText.Optional(requesterContact, PlatformComplianceLimits.ShortTextMaxLength),
            Channel = channel,
            Kind = kind,
            PlatformTenantId = tenantId,
            Details = PlatformComplianceText.Required(details, PlatformComplianceLimits.LongTextMaxLength, PlatformComplianceErrors.NoteRequired),
            DueOn = receivedOn.AddDays(Math.Clamp(answerDays, 1, PlatformComplianceLimits.MaxPeriodDays)),
            Status = PlatformDataRequestStatus.Open,
            CreatedByUserId = userId
        };
    }

    // A step moves the request on; a plain note changes nothing.
    public void Step(PlatformComplianceEntryKind step, DateTimeOffset utcNow)
    {
        PlatformDataRequestStatus next = step switch
        {
            PlatformComplianceEntryKind.Note => Status,
            PlatformComplianceEntryKind.Forwarded when PlatformTenantId is not null && Status == PlatformDataRequestStatus.Open => PlatformDataRequestStatus.Forwarded,
            PlatformComplianceEntryKind.Answered when Status is PlatformDataRequestStatus.Open or PlatformDataRequestStatus.Forwarded => PlatformDataRequestStatus.Answered,
            PlatformComplianceEntryKind.Closed when Status != PlatformDataRequestStatus.Closed => PlatformDataRequestStatus.Closed,
            PlatformComplianceEntryKind.Reopened when Status == PlatformDataRequestStatus.Closed => PlatformDataRequestStatus.Open,
            _ => throw new DomainException(PlatformComplianceErrors.StepInvalid)
        };

        Status = next;
        MarkAsModified(utcNow);
    }
}
