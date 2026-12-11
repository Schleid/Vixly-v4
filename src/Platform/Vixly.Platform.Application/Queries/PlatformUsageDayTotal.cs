namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformUsageDayTotal.cs
//
// PURPOSE:
// The counts of several companies added up for one day, for the Usage chart (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the day and the sums
//
// IMPORTANT NOTES:
// - Customer sums are null when no company had customers counted that day
// =========================================================
public sealed record PlatformUsageDayTotal(
    DateOnly Day,
    int Companies,
    int Staff,
    int ActiveStaff30,
    int Agents,
    int? Customers,
    int? PortalCustomers,
    int? NewCustomers,
    int Shipments);
