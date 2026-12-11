namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformDataRequestStatus.cs
//
// PURPOSE:
// Where a data request stands (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the values
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum PlatformDataRequestStatus
{
    Open = 1,
    Forwarded = 2,
    Answered = 3,
    Closed = 4
}
