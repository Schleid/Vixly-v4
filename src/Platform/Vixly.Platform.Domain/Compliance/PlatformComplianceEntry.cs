using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformComplianceEntry.cs
//
// PURPOSE:
// One line in a data request or incident record: a note, a step, a decision, a notification or a file (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Record what was done, by whom and when, with an optional file (PDF, PNG or JPEG)
//
// IMPORTANT NOTES:
// - Lines are added, never edited or removed: the record is evidence
// =========================================================
public sealed class PlatformComplianceEntry : AuditableEntity
{
    private PlatformComplianceEntry()
    {
        Text = string.Empty;
    }

    private PlatformComplianceEntry(PlatformComplianceRecordKind record, Guid recordId, PlatformComplianceEntryKind kind, string text, Guid userId, DateTimeOffset utcNow)
        : base(utcNow)
    {
        Record = record;
        RecordId = recordId;
        Kind = kind;
        Text = text;
        CreatedByUserId = userId;
    }

    public PlatformComplianceRecordKind Record { get; private set; }

    public Guid RecordId { get; private set; }

    public PlatformComplianceEntryKind Kind { get; private set; }

    public string Text { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public string? FileName { get; private set; }

    public string? FileContentType { get; private set; }

    public byte[]? FileContent { get; private set; }

    public static PlatformComplianceEntry Write(PlatformComplianceRecordKind record, Guid recordId, PlatformComplianceEntryKind kind, string? text, Guid userId, DateTimeOffset utcNow,
        string? fileName = null, string? fileContentType = null, byte[]? fileContent = null)
    {
        if (!Enum.IsDefined(record) || !Enum.IsDefined(kind) || recordId == Guid.Empty)
        {
            throw new DomainException(PlatformComplianceErrors.StepInvalid);
        }

        if (userId == Guid.Empty)
        {
            throw new DomainException(Vixly.Platform.Domain.Legal.PlatformLegalErrors.ActorRequired);
        }

        PlatformComplianceEntry entry = new(record, recordId, kind, PlatformComplianceText.Required(text, PlatformComplianceLimits.LongTextMaxLength, PlatformComplianceErrors.NoteRequired),
            userId, utcNow);

        if (fileContent is not null || kind == PlatformComplianceEntryKind.Evidence)
        {
            PlatformComplianceText.File(fileName, fileContentType, fileContent);
            entry.FileName = fileName!.Trim();
            entry.FileContentType = fileContentType;
            entry.FileContent = fileContent;
        }

        return entry;
    }
}
