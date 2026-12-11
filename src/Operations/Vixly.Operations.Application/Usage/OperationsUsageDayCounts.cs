namespace Vixly.Operations.Application.Usage;

// =========================================================
// FILE: OperationsUsageDayCounts.cs
//
// PURPOSE:
// A company's counts for one day, sent to Control (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the day (company's time zone) and its counts
//
// IMPORTANT NOTES:
// - Counts only, never a name or a detail; the latest staff sign-in is a time without a name (trial emails, 4.0.326)
// - Customer figures are null while Control does not count customers (owner, 2026-12-09: only once the 2026.12 Terms are in force)
// =========================================================
public sealed record OperationsUsageDayCounts(
    DateOnly Day,
    int Staff,
    int Invited,
    int ActiveStaff30,
    int Agents,
    int? Customers,
    int? PortalCustomers,
    int? NewCustomers,
    int Shipments,
    DateTimeOffset? LastStaffSignInUtc = null);
