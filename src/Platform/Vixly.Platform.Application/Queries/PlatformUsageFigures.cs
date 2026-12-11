namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformUsageFigures.cs
//
// PURPOSE:
// A company's standing counts on one day: the first or the last day reported in a range (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the day and the counts that stand at its end
//
// IMPORTANT NOTES:
// - Customer figures are null when customers were not counted that day
// =========================================================
public sealed record PlatformUsageFigures(
    DateOnly Day,
    int Staff,
    int Invited,
    int ActiveStaff30,
    int Agents,
    int? Customers,
    int? PortalCustomers);
