using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Application.Usage;

// =========================================================
// FILE: OperationsUsageCountsReport.cs
//
// PURPOSE:
// The hourly round of one company: sends its daily counts to Control (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Count yesterday and today in the company's time zone and send them (a day sent again replaces the one Control has)
// - Count customers only once Control says it counts them; when its answer changes, send the days again with the right figures
// - Send the days Control says are missing, up to 30 days back
//
// IMPORTANT NOTES:
// - Counts only; nothing else is sent
// - Returns the number of days Control accepted (0 when Platform cannot be reached: the next hour tries again)
// =========================================================
public sealed class OperationsUsageCountsReport
{
    public const int MissingMaxDays = 30;

    private readonly IOperationsUsageCounter _counter;

    private readonly IOperationsUsageReporter _reporter;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsUsageCountsState _state;

    public OperationsUsageCountsReport(IOperationsUsageCounter counter, IOperationsUsageReporter reporter, IOperationsSettingsRepository settings, OperationsUsageCountsState state)
    {
        _counter = counter ?? throw new ArgumentNullException(nameof(counter));
        _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _state = state ?? throw new ArgumentNullException(nameof(state));
    }

    public async Task<int> RunAsync(Guid tenantId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        string? timeZone = (await _settings.FindAsync(cancellationToken))?.TimeZone;
        DateOnly today = OperationsTimeZones.Today(utcNow, timeZone);
        DateOnly[] recent = { today.AddDays(-1), today };
        bool countCustomers = _state.CountCustomers;

        OperationsUsageCountsReceipt? receipt = await SendAsync(tenantId, recent, timeZone, countCustomers, cancellationToken);

        if (receipt is null)
        {
            return 0;
        }

        int sent = recent.Length;

        if (receipt.CountCustomers != countCustomers)
        {
            countCustomers = receipt.CountCustomers;
            _state.Remember(countCustomers);
            receipt = await SendAsync(tenantId, recent, timeZone, countCustomers, cancellationToken) ?? receipt;
        }

        DateOnly oldest = today.AddDays(-MissingMaxDays);
        DateOnly[] missing = receipt.Missing.Where(day => day >= oldest && day < recent[0]).Distinct().OrderBy(day => day).ToArray();

        if (missing.Length > 0 && await SendAsync(tenantId, missing, timeZone, countCustomers, cancellationToken) is not null)
        {
            sent += missing.Length;
        }

        return sent;
    }

    private async Task<OperationsUsageCountsReceipt?> SendAsync(Guid tenantId, IReadOnlyList<DateOnly> days, string? timeZone, bool countCustomers, CancellationToken cancellationToken)
    {
        List<OperationsUsageDayCounts> counts = new(days.Count);

        foreach (DateOnly day in days)
        {
            counts.Add(await _counter.CountDayAsync(day, OperationsTimeZones.StartOfDay(day, timeZone), OperationsTimeZones.StartOfDay(day.AddDays(1), timeZone), countCustomers,
                cancellationToken));
        }

        return await _reporter.ReportCountsAsync(tenantId, counts, cancellationToken);
    }
}
