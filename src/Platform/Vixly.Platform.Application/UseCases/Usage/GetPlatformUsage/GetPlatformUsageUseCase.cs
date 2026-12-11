using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.UseCases.Usage.GetPlatformUsage;

// =========================================================
// FILE: GetPlatformUsageUseCase.cs
//
// PURPOSE:
// The Usage page: overall and per-company counts for a range, with filters (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Check the right first (gate), then read
// - Keep the companies the filters ask for; add up the overall figures and the daily sums for those companies
// - Say whether customers are counted and whether the user may turn that on or off
//
// IMPORTANT NOTES:
// - platform.usage.view; viewing is not audited (numbers only, owner 2026-12-09)
// =========================================================
public sealed class GetPlatformUsageUseCase
{
    private readonly PlatformUsageAdministration _usage;

    public GetPlatformUsageUseCase(PlatformUsageAdministration usage)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
    }

    public async Task<GetPlatformUsageResponse> ExecuteAsync(PlatformAuthorizationContext context, GetPlatformUsageRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _usage.AuthorizeAsync(context, PlatformPermissions.UsageView, cancellationToken);

        DateOnly today = _usage.Today;
        (PlatformUsageFilter? filter, Shared.Kernel.Errors.Error? error) = PlatformUsageFilters.From(request.From, request.To, request.TrialOnly, request.TrialEndingSoon,
            request.PlatformPlanId, request.Status, request.Country, request.Search, today);

        if (filter is null)
        {
            return GetPlatformUsageResponse.Failure(error!);
        }

        (IReadOnlyList<PlatformUsageRow> rows, PlatformUsageTotals totals, IReadOnlyList<PlatformUsageRow> all) = await _usage.ReadAsync(filter, request.Language, cancellationToken);
        IReadOnlyList<PlatformUsageDayTotal> days = rows.Count == 0
            ? Array.Empty<PlatformUsageDayTotal>()
            : await _usage.Queries.DailyTotalsAsync(filter.From, filter.To, rows.Select(row => row.PlatformTenantId).ToList(), cancellationToken);
        PlatformUsageSettings? settings = await _usage.FindSettingsAsync(cancellationToken);

        return GetPlatformUsageResponse.Success(
            filter,
            today,
            rows,
            totals,
            days,
            all.Where(row => row.PlatformPlanId is not null).GroupBy(row => row.PlatformPlanId!.Value)
                .Select(group => new PlatformUsagePlanOption(group.Key, group.First().PlanName ?? string.Empty)).OrderBy(plan => plan.Name, StringComparer.CurrentCultureIgnoreCase).ToList(),
            all.Select(row => row.CountryCode).Where(code => code.Length == 2).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(code => code, StringComparer.Ordinal).ToList(),
            settings?.CountCustomers ?? false,
            settings?.CountCustomersSinceUtc,
            await _usage.HoldsAsync(context, PlatformPermissions.UsageConfigure, cancellationToken));
    }
}
