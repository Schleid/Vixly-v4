namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantUsageCounts;

// =========================================================
// FILE: ReportTenantUsageCountsRequest.cs
//
// PURPOSE:
// Records a company's daily counts sent by Operations (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ReportTenantUsageCountsRequest
{
    public IReadOnlyList<ReportTenantUsageDayInput> Days { get; init; } = Array.Empty<ReportTenantUsageDayInput>();
}
