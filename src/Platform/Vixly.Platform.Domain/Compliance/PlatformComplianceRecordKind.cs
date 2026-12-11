namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformComplianceRecordKind.cs
//
// PURPOSE:
// Which record a compliance line belongs to (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the values
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum PlatformComplianceRecordKind
{
    DataRequest = 1,
    Incident = 2
}
