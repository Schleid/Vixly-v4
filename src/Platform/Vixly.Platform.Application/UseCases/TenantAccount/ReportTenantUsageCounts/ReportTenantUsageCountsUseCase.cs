using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Domain.Usage;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantUsageCounts;

// =========================================================
// FILE: ReportTenantUsageCountsUseCase.cs
//
// PURPOSE:
// Records a company's daily counts sent by Operations (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Store each day, replacing a day already reported
// - Keep the customer figures only while customer counts are on
// - Answer with whether customers are counted and the recent days still missing
//
// IMPORTANT NOTES:
// - The company is always the one in the token (S-13): a report can never land on another company
// - A company whose data is deleted reports nothing more
// - Counts only; the days follow the company's time zone
// =========================================================
public sealed class ReportTenantUsageCountsUseCase
{
    private readonly IPlatformTenantRepository _tenants;

    private readonly IPlatformUsageCountRepository _usage;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public ReportTenantUsageCountsUseCase(IPlatformTenantRepository tenants, IPlatformUsageCountRepository usage, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ReportTenantUsageCountsResponse> ExecuteAsync(
        PlatformTenantAuthorizationContext context,
        ReportTenantUsageCountsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        IReadOnlyList<ReportTenantUsageDayInput> days = request.Days ?? Array.Empty<ReportTenantUsageDayInput>();

        if (days.Count is 0 or > PlatformTenantUsageDay.MaxDaysPerReport || days.Select(item => item.Day).Distinct().Count() != days.Count)
        {
            return ReportTenantUsageCountsResponse.Failure(PlatformUsageErrors.DaysInvalid);
        }

        PlatformTenant? tenant = await _tenants.GetAsync(context.PlatformTenantId, cancellationToken);

        if (tenant is null)
        {
            return ReportTenantUsageCountsResponse.Failure(PlatformUsageErrors.TenantRequired);
        }

        if (tenant.DataDeleted)
        {
            return ReportTenantUsageCountsResponse.Failure(PlatformTenantErrors.DataDeleted);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        DateOnly today = PlatformUsageDays.Today(utcNow, tenant.TimeZone);
        DateOnly latestDay = PlatformUsageDays.LatestDay(utcNow);
        DateOnly firstDay = latestDay.AddDays(-PlatformUsageDays.MaxBackDays);

        // A day must have started somewhere on earth and be within the days Operations may still send.
        if (days.Any(item => item.Day > latestDay || item.Day < firstDay))
        {
            return ReportTenantUsageCountsResponse.Failure(PlatformUsageErrors.DayInvalid);
        }

        bool countCustomers = (await _usage.FindSettingsAsync(cancellationToken))?.CountCustomers ?? false;
        DateOnly from = days.Min(item => item.Day);
        DateOnly to = days.Max(item => item.Day);
        Dictionary<DateOnly, PlatformTenantUsageDay> stored = (await _usage.ListDaysAsync(tenant.Id, from, to, cancellationToken)).ToDictionary(item => item.Day);

        try
        {
            foreach (ReportTenantUsageDayInput input in days)
            {
                PlatformTenantUsageDay.CheckCounts(input.Staff, input.Invited, input.ActiveStaff30, input.Agents, input.Customers, input.PortalCustomers, input.NewCustomers, input.Shipments);
            }

            foreach (ReportTenantUsageDayInput input in days)
            {
                if (!stored.TryGetValue(input.Day, out PlatformTenantUsageDay? day))
                {
                    day = PlatformTenantUsageDay.Start(tenant.Id, input.Day, utcNow);
                    _usage.Add(day);
                    stored[input.Day] = day;
                }

                day.Report(input.Staff, input.Invited, input.ActiveStaff30, input.Agents,
                    countCustomers ? input.Customers : null,
                    countCustomers ? input.PortalCustomers : null,
                    countCustomers ? input.NewCustomers : null,
                    input.Shipments, utcNow, input.LastStaffSignInUtc);
            }
        }
        catch (DomainException exception)
        {
            return ReportTenantUsageCountsResponse.Failure(exception.Error);
        }

        if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return ReportTenantUsageCountsResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
        }

        return ReportTenantUsageCountsResponse.Success(countCustomers, await MissingAsync(tenant, today, cancellationToken));
    }

    // The ended days of the last 30 that Control lacks, never before the company existed.
    private async Task<IReadOnlyList<DateOnly>> MissingAsync(PlatformTenant tenant, DateOnly today, CancellationToken cancellationToken)
    {
        DateOnly created = PlatformUsageDays.Today(tenant.CreatedUtc, tenant.TimeZone);
        DateOnly from = today.AddDays(-PlatformUsageDays.MissingWindowDays);
        from = created > from ? created : from;
        DateOnly to = today.AddDays(-1);

        if (from > to)
        {
            return Array.Empty<DateOnly>();
        }

        HashSet<DateOnly> have = (await _usage.ListDaysAsync(tenant.Id, from, to, cancellationToken)).Select(item => item.Day).ToHashSet();
        List<DateOnly> missing = new();

        for (DateOnly day = from; day <= to; day = day.AddDays(1))
        {
            if (!have.Contains(day))
            {
                missing.Add(day);
            }
        }

        return missing;
    }
}
