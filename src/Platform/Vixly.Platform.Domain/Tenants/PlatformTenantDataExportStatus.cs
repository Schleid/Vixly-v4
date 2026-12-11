namespace Vixly.Platform.Domain.Tenants;

// =========================================================
// FILE: PlatformTenantDataExportStatus.cs
//
// PURPOSE:
// Where a data export asked for a closed company stands (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Name the states Control shows
//
// IMPORTANT NOTES:
// - Stored as a number; never renumber
// =========================================================
public enum PlatformTenantDataExportStatus
{
    Requested = 1,
    Ready = 2,
    Failed = 3
}
