using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Tests.Fakes;
using Vixly.Operations.Application.Usage;

namespace Vixly.Operations.Application.Tests;

// =========================================================
// FILE: OperationsUsageCountsReportTests.cs
//
// PURPOSE:
// Checks the hourly round that sends a company's daily counts to Control (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Yesterday and today are sent; the missing days Control names are sent too, never more than 30 days back
// - Customers are counted only once Control says so, and the days are sent again with them
// - Nothing is counted as sent when Platform cannot be reached
//
// IMPORTANT NOTES:
// - No company settings: the day is the UTC day
// =========================================================
public sealed class OperationsUsageCountsReportTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 15, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Today = new(2026, 12, 9);

    private readonly FakeCounter _counter = new();

    private readonly FakeReporter _reporter = new();

    private readonly OperationsUsageCountsState _state = new();

    [Fact]
    public async Task RecentDaysAndMissingDays_AreSent()
    {
        _reporter.Answer = new OperationsUsageCountsReceipt(false, new[] { Today.AddDays(-5), Today.AddDays(-1), Today.AddDays(-40) });

        Assert.Equal(3, await Report().RunAsync(Guid.NewGuid(), Now, CancellationToken.None));

        Assert.Equal(2, _reporter.Sent.Count);
        Assert.Equal(new[] { Today.AddDays(-1), Today }, _reporter.Sent[0].Select(day => day.Day));
        Assert.Equal(new[] { Today.AddDays(-5) }, _reporter.Sent[1].Select(day => day.Day));
        Assert.All(_reporter.Sent.SelectMany(days => days), day => Assert.Null(day.Customers));
    }

    [Fact]
    public async Task WhenControlCountsCustomers_TheDaysAreSentAgainWithThem()
    {
        _reporter.Answer = new OperationsUsageCountsReceipt(true, Array.Empty<DateOnly>());

        Assert.Equal(2, await Report().RunAsync(Guid.NewGuid(), Now, CancellationToken.None));

        Assert.Equal(2, _reporter.Sent.Count);
        Assert.All(_reporter.Sent[0], day => Assert.Null(day.Customers));
        Assert.All(_reporter.Sent[1], day => Assert.Equal(7, day.Customers));
        Assert.True(_state.CountCustomers);

        await Report().RunAsync(Guid.NewGuid(), Now, CancellationToken.None);
        Assert.Equal(3, _reporter.Sent.Count);
    }

    [Fact]
    public async Task WhenPlatformCannotBeReached_NothingIsSent()
    {
        _reporter.Answer = null;

        Assert.Equal(0, await Report().RunAsync(Guid.NewGuid(), Now, CancellationToken.None));
        Assert.Single(_reporter.Sent);
    }

    private OperationsUsageCountsReport Report() => new(_counter, _reporter, new FakeIdentityStore(), _state);

    private sealed class FakeCounter : IOperationsUsageCounter
    {
        public Task<OperationsUsageDayCounts> CountDayAsync(DateOnly day, DateTimeOffset startUtc, DateTimeOffset endUtc, bool countCustomers, CancellationToken cancellationToken) =>
            Task.FromResult(new OperationsUsageDayCounts(day, 3, 1, 2, 0, countCustomers ? 7 : null, countCustomers ? 4 : null, countCustomers ? 1 : null, 5));

        public Task<IReadOnlyList<Guid>> ListTenantsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Guid>>(Array.Empty<Guid>());
    }

    private sealed class FakeReporter : IOperationsUsageReporter
    {
        public OperationsUsageCountsReceipt? Answer { get; set; }

        public List<IReadOnlyList<OperationsUsageDayCounts>> Sent { get; } = new();

        public Task<bool> ReportShipmentsAsync(Guid tenantId, string month, int shipments, bool isFinal, CancellationToken cancellationToken) => Task.FromResult(true);

        public Task<OperationsUsageCountsReceipt?> ReportCountsAsync(Guid tenantId, IReadOnlyList<OperationsUsageDayCounts> days, CancellationToken cancellationToken)
        {
            Sent.Add(days);
            return Task.FromResult(Answer);
        }
    }
}
