namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageTotals.cs
//
// PURPOSE:
// The overall figures at the top of the Usage page, for the companies the filters keep (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Companies: listed, in trial, active, started in the range, ended in the range
// - Standing counts at the end of the range with their change since its start; sums over the range
//
// IMPORTANT NOTES:
// - Customer figures are null while no company in the list has customers counted
// =========================================================
public sealed record PlatformUsageTotals(
    int Companies,
    int InTrial,
    int Active,
    int Started,
    int Ended,
    int Staff,
    int StaffChange,
    int ActiveStaff30,
    int Agents,
    int Invited,
    int? Customers,
    int? CustomersChange,
    int? PortalCustomers,
    int? NewCustomers,
    int Shipments);
