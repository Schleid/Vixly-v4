using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantUsageCounts;

// =========================================================
// FILE: ReportTenantUsageCountsResponse.cs
//
// PURPOSE:
// Records a company's daily counts sent by Operations (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Report success with whether customers are counted and the recent days still missing, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ReportTenantUsageCountsResponse
{
    private ReportTenantUsageCountsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public bool CountCustomers { get; private init; }

    public IReadOnlyList<DateOnly> Missing { get; private init; } = Array.Empty<DateOnly>();

    public Error? Error { get; private init; }

    public static ReportTenantUsageCountsResponse Success(bool countCustomers, IReadOnlyList<DateOnly> missing)
    {
        ArgumentNullException.ThrowIfNull(missing);

        return new ReportTenantUsageCountsResponse { Succeeded = true, CountCustomers = countCustomers, Missing = missing };
    }

    public static ReportTenantUsageCountsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ReportTenantUsageCountsResponse { Error = error };
    }
}
