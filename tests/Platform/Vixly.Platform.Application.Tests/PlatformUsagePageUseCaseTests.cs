using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Application.UseCases.Usage.ChangePlatformUsageSettings;
using Vixly.Platform.Application.UseCases.Usage.ExportPlatformUsage;
using Vixly.Platform.Application.UseCases.Usage.GetPlatformUsage;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformUsagePageUseCaseTests.cs
//
// PURPOSE:
// Checks the Usage page of Control (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Only holders of platform.usage.view read it; only holders of platform.usage.configure turn customer counts on or off
// - The filters keep the right companies and the overall figures follow them
// - A reversed or too long range is refused; an export is audited; a change of the setting is audited
// - The Technical and Marketing roles hold only the usage counts; the Administrator holds both rights
//
// IMPORTANT NOTES:
// - The kit's clock is 2026-10-14 12:00 UTC
// =========================================================
public sealed class PlatformUsagePageUseCaseTests
{
    private static readonly DateOnly Today = new(2026, 10, 14);

    private readonly TenantTestKit _kit = new();

    private readonly FakeUsageCountStore _store = new();

    private readonly FakeUsageQueries _queries = new();

    [Fact]
    public async Task OnlyHoldersOfTheRight_SeeTheCounts()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Get(_kit.Staff(PlatformPermissions.TenantsView), new GetPlatformUsageRequest()));

        GetPlatformUsageResponse viewer = await Get(_kit.Staff(PlatformPermissions.UsageView), new GetPlatformUsageRequest());
        Assert.True(viewer.Succeeded);
        Assert.False(viewer.CanConfigure);
        Assert.Equal(Today.AddDays(-29), viewer.Filter!.From);
        Assert.Equal(Today, viewer.Filter.To);

        Assert.True((await Get(_kit.Staff(PlatformPermissions.UsageView, PlatformPermissions.UsageConfigure), new GetPlatformUsageRequest())).CanConfigure);
    }

    [Fact]
    public async Task Filters_KeepTheRightCompanies_AndTheTotalsFollow()
    {
        _queries.Rows.Add(Row("Alpha", PlatformSubscriptionStatus.Trialing, TenantTestKit.Now.AddDays(3), staff: (2, 5), customers: (10, 30), shipments: 40));
        _queries.Rows.Add(Row("Bravo", PlatformSubscriptionStatus.Trialing, TenantTestKit.Now.AddDays(20), staff: (1, 1), customers: (null, null), shipments: 2));
        _queries.Rows.Add(Row("Charlie", PlatformSubscriptionStatus.Active, null, staff: (8, 9), customers: (100, 120), shipments: 500));
        PlatformAuthorizationContext viewer = _kit.Staff(PlatformPermissions.UsageView);

        GetPlatformUsageResponse all = await Get(viewer, new GetPlatformUsageRequest());
        Assert.Equal(3, all.Totals!.Companies);
        Assert.Equal(2, all.Totals.InTrial);
        Assert.Equal(15, all.Totals.Staff);
        Assert.Equal(4, all.Totals.StaffChange);
        Assert.Equal(150, all.Totals.Customers);
        Assert.Equal(40, all.Totals.CustomersChange);
        Assert.Equal(542, all.Totals.Shipments);

        GetPlatformUsageResponse trial = await Get(viewer, new GetPlatformUsageRequest { TrialOnly = true });
        Assert.Equal(new[] { "Alpha", "Bravo" }, trial.Rows.Select(row => row.TenantName));
        Assert.Equal(42, trial.Totals!.Shipments);

        GetPlatformUsageResponse soon = await Get(viewer, new GetPlatformUsageRequest { TrialEndingSoon = true });
        Assert.Equal("Alpha", Assert.Single(soon.Rows).TenantName);

        GetPlatformUsageResponse active = await Get(viewer, new GetPlatformUsageRequest { Status = "Active", Search = "char" });
        Assert.Equal("Charlie", Assert.Single(active.Rows).TenantName);
    }

    [Fact]
    public async Task BadRanges_AreRefused()
    {
        PlatformAuthorizationContext viewer = _kit.Staff(PlatformPermissions.UsageView);

        Assert.Equal("platform.usage.range_invalid", (await Get(viewer, new GetPlatformUsageRequest { From = Today, To = Today.AddDays(-1) })).Error?.Code);
        Assert.Equal("platform.usage.range_invalid", (await Get(viewer, new GetPlatformUsageRequest { From = Today.AddYears(-4), To = Today })).Error?.Code);
        Assert.Equal("platform.usage.range_invalid", (await Get(viewer, new GetPlatformUsageRequest { To = Today.AddDays(5) })).Error?.Code);
        Assert.Equal("platform.common.request_invalid", (await Get(viewer, new GetPlatformUsageRequest { Status = "1" })).Error?.Code);
    }

    [Fact]
    public async Task AnExport_IsAudited()
    {
        _queries.Rows.Add(Row("Alpha", PlatformSubscriptionStatus.Active, null, staff: (1, 2), customers: (null, null), shipments: 3));

        ExportPlatformUsageResponse response = await new ExportPlatformUsageUseCase(Administration()).ExecuteAsync(_kit.Staff(PlatformPermissions.UsageView), new ExportPlatformUsageRequest(),
            CancellationToken.None);

        Assert.True(response.Succeeded);
        Assert.Single(response.Rows);
        Assert.Contains(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.usage.exported");
        string csv = System.Text.Encoding.UTF8.GetString(PlatformUsageCsv.Write(response.Filter!, response.Today, response.Rows, response.Totals!, PlatformUsageCsv.Columns, "All", _ => "Active"));
        Assert.Contains("\"Alpha\"", csv, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CustomerCounts_AreTurnedOnOnlyWithTheRight_AndAudited()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Change(_kit.Staff(PlatformPermissions.UsageView), true));

        Assert.True((await Change(_kit.Staff(PlatformPermissions.UsageView, PlatformPermissions.UsageConfigure), true)).Succeeded);

        Assert.True(_store.Settings!.CountCustomers);
        Assert.Equal(TenantTestKit.Now, _store.Settings.CountCustomersSinceUtc);
        Assert.Contains(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.usage.settings_changed");
    }

    [Fact]
    public void Roles_GiveTheUsageCountsAsAgreed()
    {
        Assert.Equal(new[] { PlatformPermissions.UsageView }, PlatformSystemRoles.Definitions[PlatformSystemRoles.Technical]);
        Assert.Equal(new[] { PlatformPermissions.UsageView }, PlatformSystemRoles.Definitions[PlatformSystemRoles.Marketing]);
        Assert.Contains(PlatformPermissions.UsageView, PlatformSystemRoles.Definitions[PlatformSystemRoles.Administrator]);
        Assert.Contains(PlatformPermissions.UsageConfigure, PlatformSystemRoles.Definitions[PlatformSystemRoles.Administrator]);
        Assert.True(PlatformPermissions.IsGrantable(PlatformPermissions.UsageView));
        Assert.DoesNotContain(PlatformPermissions.UsageView, PlatformSystemRoles.Definitions[PlatformSystemRoles.Salesperson]);
    }

    private PlatformUsageAdministration Administration() =>
        new(_kit.Gate(), _kit.Store, _queries, _store, _kit.Audit(), _kit.Store, _kit.Clock);

    private Task<GetPlatformUsageResponse> Get(PlatformAuthorizationContext context, GetPlatformUsageRequest request) =>
        new GetPlatformUsageUseCase(Administration()).ExecuteAsync(context, request, CancellationToken.None);

    private Task<ChangePlatformUsageSettingsResponse> Change(PlatformAuthorizationContext context, bool on) =>
        new ChangePlatformUsageSettingsUseCase(Administration()).ExecuteAsync(context, new ChangePlatformUsageSettingsRequest { CountCustomers = on }, CancellationToken.None);

    private PlatformUsageRow Row(string name, PlatformSubscriptionStatus status, DateTimeOffset? trialEnds, (int First, int Last) staff, (int? First, int? Last) customers, int shipments) =>
        new(Guid.NewGuid(), name.ToUpperInvariant()[..3], name, "US", PlatformTenantStatus.Active, TenantTestKit.Now.AddDays(-90), Guid.NewGuid(), "Plan", status, trialEnds, null,
            new PlatformUsageFigures(Today.AddDays(-29), staff.First, 0, staff.First, 0, customers.First, customers.First),
            new PlatformUsageFigures(Today, staff.Last, 0, staff.Last, 0, customers.Last, customers.Last),
            customers.Last is null ? null : 3, shipments, 30);

    private sealed class FakeUsageQueries : IPlatformUsageQueries
    {
        public List<PlatformUsageRow> Rows { get; } = new();

        public Task<IReadOnlyList<PlatformUsageRow>> ListRowsAsync(DateOnly from, DateOnly to, string language, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PlatformUsageRow>>(Rows);

        public Task<IReadOnlyList<PlatformUsageDayTotal>> DailyTotalsAsync(DateOnly from, DateOnly to, IReadOnlyCollection<Guid> platformTenantIds, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PlatformUsageDayTotal>>(Array.Empty<PlatformUsageDayTotal>());

        public Task<IReadOnlySet<Guid>> WithSavedCardAsync(IReadOnlyCollection<Guid> platformTenantIds, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlySet<Guid>>(new HashSet<Guid>());
    }
}
