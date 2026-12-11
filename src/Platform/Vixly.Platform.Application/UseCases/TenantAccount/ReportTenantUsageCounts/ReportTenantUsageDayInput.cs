namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantUsageCounts;

// =========================================================
// FILE: ReportTenantUsageDayInput.cs
//
// PURPOSE:
// One day of a company's counts, as Operations sends it (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the day and its counts
//
// IMPORTANT NOTES:
// - Customer figures are null when Operations did not count customers
// =========================================================
public sealed class ReportTenantUsageDayInput
{
    public DateOnly Day { get; init; }

    public int Staff { get; init; }

    public int Invited { get; init; }

    public int ActiveStaff30 { get; init; }

    public int Agents { get; init; }

    public int? Customers { get; init; }

    public int? PortalCustomers { get; init; }

    public int? NewCustomers { get; init; }

    public int Shipments { get; init; }

    public DateTimeOffset? LastStaffSignInUtc { get; init; }
}
