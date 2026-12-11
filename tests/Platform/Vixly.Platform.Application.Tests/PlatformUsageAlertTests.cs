using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Application.UseCases.Usage.ChangeMyUsageAlerts;
using Vixly.Platform.Application.UseCases.Usage.GetMyUsageAlerts;
using Vixly.Platform.Application.UseCases.Usage.UpdatePlatformUsageAlertSettings;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformUsageAlertTests.cs
//
// PURPOSE:
// Checks the trial emails (usage counts, owner 2026-12-09, design section 8.1).
//
// RESPONSIBILITIES:
// - Only staff who chose them and hold See usage counts receive them; nothing is recorded while nobody does
// - Each alert goes once per company and trial; going cold goes again only after a new sign-in
// - The weekly summary goes on Monday from the set hour, once
// - The settings are checked; the person's own switch needs the right to turn on
//
// IMPORTANT NOTES:
// - The kit's clock is 2026-10-14 12:00 UTC, a Wednesday
// =========================================================
public sealed class PlatformUsageAlertTests
{
    private static readonly DateOnly Today = new(2026, 10, 14);

    private readonly TenantTestKit _kit = new();

    private readonly FakeUsageCountStore _store = new();

    private readonly RowsQueries _queries = new();

    private readonly RecordingMailer _mailer = new();

    [Fact]
    public async Task NobodyChose_NothingIsSentOrRecorded()
    {
        _queries.Rows.Add(Trial("Alpha", lastSignIn: TenantTestKit.Now.AddDays(-9), ends: TenantTestKit.Now.AddDays(2), shipments: 4, customers: 12));
        _kit.Staff(PlatformPermissions.UsageView);

        Assert.Equal(0, await Clock().RunAsync(CancellationToken.None));
        Assert.Empty(_store.Alerts);
    }

    [Fact]
    public async Task Alerts_GoOnceToThoseWhoChoseAndHoldTheRight()
    {
        _queries.Rows.Add(Trial("Alpha", lastSignIn: TenantTestKit.Now.AddDays(-9), ends: TenantTestKit.Now.AddDays(2), shipments: 4, customers: 12));
        _queries.Rows.Add(Trial("Bravo", lastSignIn: TenantTestKit.Now.AddHours(-3), ends: TenantTestKit.Now.AddDays(20), shipments: 0, customers: 2));
        Guid viewer = UserOf(_kit.Staff(PlatformPermissions.UsageView));
        Guid other = UserOf(_kit.Staff(PlatformPermissions.TenantsView));
        _store.AddRecipient(PlatformUsageAlertRecipient.Start(viewer, TenantTestKit.Now));
        _store.AddRecipient(PlatformUsageAlertRecipient.Start(other, TenantTestKit.Now));

        Assert.Equal(4, await Clock().RunAsync(CancellationToken.None));

        Assert.All(_mailer.Sent, item => Assert.Equal(viewer, item.Recipient));
        Assert.Equal(new[] { "customers", "ending_soon", "first_shipment", "going_cold" }, _mailer.Sent.Select(item => item.Kind).Order());
        Assert.All(_mailer.Sent, item => Assert.Equal("Alpha", item.Company));

        Assert.Equal(0, await Clock().RunAsync(CancellationToken.None));
        Assert.Equal(4, _store.Alerts.Count);
    }

    [Fact]
    public async Task WeeklySummary_GoesOnMondayOnce_FlaggedFirst()
    {
        _kit.Clock.Advance(TimeSpan.FromDays(5));
        _queries.Rows.Add(Trial("Calm", lastSignIn: TenantTestKit.Now.AddDays(5).AddHours(-1), ends: TenantTestKit.Now.AddDays(25), shipments: 0, customers: null));
        _queries.Rows.Add(Trial("Busy", lastSignIn: TenantTestKit.Now.AddDays(5).AddHours(-1), ends: TenantTestKit.Now.AddDays(25), shipments: 3, customers: null));
        Guid viewer = UserOf(_kit.Staff(PlatformPermissions.UsageView));
        _store.AddRecipient(PlatformUsageAlertRecipient.Start(viewer, TenantTestKit.Now));

        await Clock().RunAsync(CancellationToken.None);

        IReadOnlyList<PlatformUsageAlertLine> lines = Assert.Single(_mailer.Summaries);
        Assert.Equal(new[] { "Busy", "Calm" }, lines.Select(line => line.TenantName));
        Assert.Equal(new DateOnly(2026, 10, 19), _store.Settings!.WeeklySummarySentFor);

        await Clock().RunAsync(CancellationToken.None);
        Assert.Single(_mailer.Summaries);
    }

    [Fact]
    public void GoingCold_GoesAgainOnlyAfterANewSignIn()
    {
        PlatformUsageSettings settings = PlatformUsageSettings.Create(TenantTestKit.Now);
        PlatformUsageRow row = Trial("Alpha", lastSignIn: TenantTestKit.Now.AddDays(-6), ends: null, shipments: 0, customers: null);
        PlatformUsageRow later = row with { LastStaffSignInUtc = TenantTestKit.Now.AddDays(-5).AddHours(-1) };

        string first = Assert.Single(PlatformUsageAlertClock.Due(row, settings, TenantTestKit.Now)).Key;
        string second = Assert.Single(PlatformUsageAlertClock.Due(later, settings, TenantTestKit.Now)).Key;

        Assert.NotEqual(first, second);
        Assert.Empty(PlatformUsageAlertClock.Due(row with { LastStaffSignInUtc = TenantTestKit.Now.AddDays(-1) }, settings, TenantTestKit.Now));
    }

    [Fact]
    public async Task Settings_AreChecked_AndTheOwnSwitchNeedsTheRight()
    {
        PlatformUsageAdministration administration = new(_kit.Gate(), _kit.Store, _queries, _store, _kit.Audit(), _kit.Store, _kit.Clock);
        PlatformAuthorizationContext admin = _kit.Staff(PlatformPermissions.UsageView, PlatformPermissions.UsageConfigure);

        UpdatePlatformUsageAlertSettingsResponse bad = await new UpdatePlatformUsageAlertSettingsUseCase(administration).ExecuteAsync(admin,
            new UpdatePlatformUsageAlertSettingsRequest { GoingColdDays = 0, EndingSoonDays = 3, TakingOffCustomers = 10, SummaryTimeZone = "America/New_York", SummaryHour = 8 }, CancellationToken.None);
        Assert.Equal("platform.usage.alert_days_invalid", bad.Error?.Code);

        Assert.True((await new UpdatePlatformUsageAlertSettingsUseCase(administration).ExecuteAsync(admin, new UpdatePlatformUsageAlertSettingsRequest
        {
            WeeklySummaryOn = false, GoingColdOn = true, GoingColdDays = 7, EndingSoonOn = true, EndingSoonDays = 2, TakingOffOn = false, TakingOffCustomers = 25,
            SummaryTimeZone = "Europe/Paris", SummaryHour = 9
        }, CancellationToken.None)).Succeeded);
        Assert.Equal(7, _store.Settings!.GoingColdDays);
        Assert.Contains(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.usage.alerts_changed");

        PlatformAuthorizationContext outsider = _kit.Staff(PlatformPermissions.TenantsView);
        Assert.False((await new GetMyUsageAlertsUseCase(administration).ExecuteAsync(outsider, new GetMyUsageAlertsRequest(), CancellationToken.None)).Allowed);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => new ChangeMyUsageAlertsUseCase(administration).ExecuteAsync(outsider, new ChangeMyUsageAlertsRequest { On = true }, CancellationToken.None));

        PlatformAuthorizationContext viewer = _kit.Staff(PlatformPermissions.UsageView);
        Assert.True((await new ChangeMyUsageAlertsUseCase(administration).ExecuteAsync(viewer, new ChangeMyUsageAlertsRequest { On = true }, CancellationToken.None)).Succeeded);
        Assert.True((await new GetMyUsageAlertsUseCase(administration).ExecuteAsync(viewer, new GetMyUsageAlertsRequest(), CancellationToken.None)).On);
        Assert.True((await new ChangeMyUsageAlertsUseCase(administration).ExecuteAsync(viewer, new ChangeMyUsageAlertsRequest { On = false }, CancellationToken.None)).Succeeded);
        Assert.Empty(_store.Recipients);
    }

    private PlatformUsageAlertClock Clock() => new(_store, _queries, _kit.Store, _mailer, _kit.Store, _kit.Clock);

    private static Guid UserOf(PlatformAuthorizationContext context) => context.PlatformUserId;

    private static PlatformUsageRow Trial(string name, DateTimeOffset? lastSignIn, DateTimeOffset? ends, int shipments, int? customers) =>
        new(Guid.NewGuid(), name.ToUpperInvariant(), name, "US", PlatformTenantStatus.Active, TenantTestKit.Now.AddDays(-20), Guid.NewGuid(), "Plan",
            PlatformSubscriptionStatus.Trialing, ends, null,
            new PlatformUsageFigures(Today.AddDays(-29), 2, 0, 1, 0, customers, customers),
            new PlatformUsageFigures(Today, 2, 0, 1, 0, customers, customers),
            customers is null ? null : 1, shipments, 20, Guid.NewGuid(), lastSignIn);

    private sealed class RowsQueries : IPlatformUsageQueries
    {
        public List<PlatformUsageRow> Rows { get; } = new();

        public Task<IReadOnlyList<PlatformUsageRow>> ListRowsAsync(DateOnly from, DateOnly to, string language, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PlatformUsageRow>>(Rows);

        public Task<IReadOnlyList<PlatformUsageDayTotal>> DailyTotalsAsync(DateOnly from, DateOnly to, IReadOnlyCollection<Guid> platformTenantIds, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PlatformUsageDayTotal>>(Array.Empty<PlatformUsageDayTotal>());

        public Task<IReadOnlySet<Guid>> WithSavedCardAsync(IReadOnlyCollection<Guid> platformTenantIds, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlySet<Guid>>(new HashSet<Guid>());
    }

    private sealed class RecordingMailer : IPlatformUsageMailer
    {
        public List<(Guid Recipient, string Kind, string Company)> Sent { get; } = new();

        public List<IReadOnlyList<PlatformUsageAlertLine>> Summaries { get; } = new();

        public Task SendWeeklySummaryAsync(PlatformPermissionHolderItem recipient, IReadOnlyList<PlatformUsageAlertLine> lines, CancellationToken cancellationToken)
        {
            Summaries.Add(lines);
            return Task.CompletedTask;
        }

        public Task SendAlertAsync(PlatformPermissionHolderItem recipient, string kind, PlatformUsageAlertLine line, int threshold, CancellationToken cancellationToken)
        {
            Sent.Add((recipient.PlatformUserId, kind, line.TenantName));
            return Task.CompletedTask;
        }
    }
}
