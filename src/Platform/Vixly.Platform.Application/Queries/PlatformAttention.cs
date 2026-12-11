namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformAttention.cs
//
// PURPOSE:
// What waits for Control staff, counted beside the menu (owner, 2026-11-04).
//
// RESPONSIBILITIES:
// - Name the counted pages: approvals, Zelle reports, company changes
//
// IMPORTANT NOTES:
// - One count per menu entry
// =========================================================
public enum PlatformAttention
{
    Approvals = 0,
    Zelle = 1,
    TenantChanges = 2,

    // Contact requests not yet answered (owner, 2026-11-08).
    Leads = 3,

    // Companies active with no Terms acceptance on record (owner, 2026-12-03, audit A2.1).
    LegalMissing = 4,

    // Data requests past their deadline and not answered (owner, 2026-12-03).
    DataRequestsOverdue = 5
}
