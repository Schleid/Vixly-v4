using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantUsageCounts;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformUsageCountsUseCaseTests.cs
//
// PURPOSE:
// Checks the daily counts Operations reports to Control (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - A report lands only on the company in the token, and a day reported again replaces the first
// - Customer figures are kept only once customer counts are on; the answer says so
// - The answer lists the ended days of the last 30 that are missing, never before the company existed
// - Refusals: no day, a day twice, a day in the future or too old, a negative count, a company whose data is deleted
// - The clean-up removes days past their 3 years
//
// IMPORTANT NOTES:
// - The kit's clock is 2026-10-14 12:00 UTC; the companies are in America/Toronto, so their day is 2026-10-14
// =========================================================
public sealed class PlatformUsageCountsUseCaseTests
{
    private static readonly DateOnly Today = new(2026, 10, 14);

    private readonly TenantTestKit _kit = new();

    private readonly FakeUsageCountStore _usage = new();

    [Fact]
    public async Task ReportLandsOnTheTokenCompany_AndTheSameDayIsReplaced()
    {
        Guid first = _kit.Tenant("first", active: true).Id;
        Guid second = _kit.Tenant("second", active: true).Id;

        Assert.True((await Report(first, Day(Today, staff: 3, shipments: 5))).Succeeded);
        Assert.True((await Report(first, Day(Today, staff: 4, shipments: 9))).Succeeded);

        PlatformTenantUsageDay day = Assert.Single(_usage.Days);
        Assert.Equal(first, day.PlatformTenantId);
        Assert.Equal(4, day.Staff);
        Assert.Equal(9, day.Shipments);
        Assert.DoesNotContain(_usage.Days, item => item.PlatformTenantId == second);
    }

    [Fact]
    public async Task CustomerFigures_AreKeptOnlyOnceCustomerCountsAreOn()
    {
        Guid tenantId = _kit.Tenant("counts", active: true).Id;

        ReportTenantUsageCountsResponse off = await Report(tenantId, Day(Today, customers: 40));
        Assert.True(off.Succeeded);
        Assert.False(off.CountCustomers);
        Assert.Null(Assert.Single(_usage.Days).Customers);

        PlatformUsageSettings settings = PlatformUsageSettings.Create(_kit.Clock.GetUtcNow());
        settings.SetCountCustomers(true, Guid.NewGuid(), _kit.Clock.GetUtcNow());
        _usage.AddSettings(settings);

        ReportTenantUsageCountsResponse on = await Report(tenantId, Day(Today, customers: 40));
        Assert.True(on.Succeeded);
        Assert.True(on.CountCustomers);
        Assert.Equal(40, Assert.Single(_usage.Days).Customers);
        Assert.Equal(_kit.Clock.GetUtcNow(), settings.CountCustomersSinceUtc);
    }

    [Fact]
    public async Task MissingDays_AreTheEndedDaysSinceTheCompanyExists()
    {
        Guid tenantId = _kit.Tenant("missing", active: true).Id;
        _kit.Clock.Advance(TimeSpan.FromDays(5));
        DateOnly today = Today.AddDays(5);

        ReportTenantUsageCountsResponse response = await Report(tenantId, Day(today), Day(today.AddDays(-1)), Day(today.AddDays(-3)));

        Assert.True(response.Succeeded);
        Assert.Equal(new[] { Today, Today.AddDays(1), Today.AddDays(3) }, response.Missing);
    }

    [Fact]
    public async Task BadReports_AreRefused_AndNothingIsKept()
    {
        Guid tenantId = _kit.Tenant("refused", active: true).Id;

        Assert.Equal("platform.usage.days_invalid", (await Report(tenantId)).Error?.Code);
        Assert.Equal("platform.usage.days_invalid", (await Report(tenantId, Day(Today), Day(Today))).Error?.Code);
        Assert.Equal("platform.usage.day_invalid", (await Report(tenantId, Day(Today.AddDays(2)))).Error?.Code);
        Assert.Equal("platform.usage.day_invalid", (await Report(tenantId, Day(Today.AddDays(-40)))).Error?.Code);
        Assert.Equal("platform.usage.count_invalid", (await Report(tenantId, Day(Today, staff: -1))).Error?.Code);
        Assert.Empty(_usage.Days);
    }

    [Fact]
    public async Task ACompanyWhoseDataIsDeleted_ReportsNothingMore()
    {
        PlatformTenant tenant = _kit.Tenant("gone", active: true);
        tenant.Deactivate("closed", Guid.NewGuid(), _kit.Clock.GetUtcNow());
        tenant.ClearAfterDataDeletion(_kit.Clock.GetUtcNow());

        Assert.Equal(PlatformTenantErrors.DataDeleted.Code, (await Report(tenant.Id, Day(Today))).Error?.Code);
        Assert.Empty(_usage.Days);
    }

    [Fact]
    public async Task CleanUp_RemovesDaysPastThreeYears()
    {
        Guid tenantId = _kit.Tenant("old", active: true).Id;
        PlatformTenantUsageDay old = PlatformTenantUsageDay.Start(tenantId, Today.AddYears(-3).AddDays(-1), _kit.Clock.GetUtcNow());
        PlatformTenantUsageDay kept = PlatformTenantUsageDay.Start(tenantId, Today.AddYears(-3), _kit.Clock.GetUtcNow());
        _usage.Add(old);
        _usage.Add(kept);

        Assert.Equal(1, await new PlatformUsageCleanupClock(_usage, _kit.Clock).RunAsync(CancellationToken.None));
        Assert.Same(kept, Assert.Single(_usage.Days));
    }

    private static ReportTenantUsageDayInput Day(DateOnly day, int staff = 2, int? customers = null, int shipments = 0) =>
        new() { Day = day, Staff = staff, Invited = 1, ActiveStaff30 = 1, Agents = 0, Customers = customers, PortalCustomers = customers, NewCustomers = customers is null ? null : 1, Shipments = shipments };

    private Task<ReportTenantUsageCountsResponse> Report(Guid tenantId, params ReportTenantUsageDayInput[] days) =>
        new ReportTenantUsageCountsUseCase(_kit.Tenants, _usage, _kit.Store, _kit.Clock).ExecuteAsync(
            new PlatformTenantAuthorizationContext(tenantId, "ops", "Operations"),
            new ReportTenantUsageCountsRequest { Days = days },
            CancellationToken.None);
}
