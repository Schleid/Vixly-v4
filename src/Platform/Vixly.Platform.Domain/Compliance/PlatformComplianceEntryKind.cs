namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformComplianceEntryKind.cs
//
// PURPOSE:
// What one line of a data request or incident record says (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the values
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum PlatformComplianceEntryKind
{
    Note = 1,
    Forwarded = 2,
    Answered = 3,
    Closed = 4,
    Decision = 5,
    Evidence = 6,
    Notified = 7,
    Reopened = 8
}
