using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.UseCases.Usage.ExportPlatformUsage;

// =========================================================
// FILE: ExportPlatformUsageUseCase.cs
//
// PURPOSE:
// The Usage page's rows and overall figures as a file, for the same range and filters (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Check the right first (gate), read with the page's filters, record who took the file
//
// IMPORTANT NOTES:
// - platform.usage.view; every export is audited (platform.usage.exported, owner 2026-12-09)
// =========================================================
public sealed class ExportPlatformUsageUseCase
{
    private readonly PlatformUsageAdministration _usage;

    public ExportPlatformUsageUseCase(PlatformUsageAdministration usage)
    {
        _usage = usage ?? throw new ArgumentNullException(nameof(usage));
    }

    public async Task<ExportPlatformUsageResponse> ExecuteAsync(PlatformAuthorizationContext context, ExportPlatformUsageRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _usage.AuthorizeAsync(context, PlatformPermissions.UsageView, cancellationToken);

        DateOnly today = _usage.Today;
        (PlatformUsageFilter? filter, Shared.Kernel.Errors.Error? error) = PlatformUsageFilters.From(request.From, request.To, request.TrialOnly, request.TrialEndingSoon,
            request.PlatformPlanId, request.Status, request.Country, request.Search, today);

        if (filter is null)
        {
            return ExportPlatformUsageResponse.Failure(error!);
        }

        (IReadOnlyList<PlatformUsageRow> rows, PlatformUsageTotals totals, _) = await _usage.ReadAsync(filter, request.Language, cancellationToken);

        _usage.Audit(context.PlatformUserId, "platform.usage.exported", PlatformPermissions.UsageView, nameof(PlatformTenantUsageDay), null, after: new
        {
            from = filter.From.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            to = filter.To.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            trial = filter.TrialOnly,
            endingSoon = filter.TrialEndingSoon,
            plan = filter.PlatformPlanId,
            status = filter.Status?.ToString(),
            country = filter.CountryCode,
            search = filter.Search,
            count = rows.Count
        });

        return await _usage.SaveAsync(cancellationToken)
            ? ExportPlatformUsageResponse.Success(filter, today, rows, totals)
            : ExportPlatformUsageResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
