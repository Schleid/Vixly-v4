using Vixly.Contracts.Platform.Events;
using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantDataExport;
using Vixly.Platform.Application.UseCases.Tenants.ListPlatformTenantDataExports;
using Vixly.Platform.Application.UseCases.Tenants.RequestPlatformTenantDataExport;
using Vixly.Platform.Domain.Messaging;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformTenantDataExportTests.cs
//
// PURPOSE:
// Proves the data export Control asks for a company whose account ended (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Only those who close companies may ask; only for a closed company, within 30 days, one at a time
// - Asking writes the event Operations reads and the audit
// - The report from Operations records ready or failed once, for the company in the token
//
// IMPORTANT NOTES:
// - In memory; the Operations side is proved in OperationsDataExportHttpTests
// =========================================================
public sealed class PlatformTenantDataExportTests
{
    private readonly TenantTestKit _kit = new();

    private readonly FakeTenantDataExportStore _exports = new();

    private readonly Vixly.Platform.Application.Tests.Fakes.FakeCompanyData _data = new();

    [Fact]
    public async Task Request_IsForThoseWhoCloseCompanies_AndOnlyForAClosedCompany()
    {
        PlatformTenant tenant = _kit.Tenant(active: true);
        RequestPlatformTenantDataExportRequest request = new() { PlatformTenantId = tenant.Id };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Request().ExecuteAsync(_kit.Staff(PlatformPermissions.TenantsEdit), request, CancellationToken.None));

        RequestPlatformTenantDataExportResponse active = await Request().ExecuteAsync(_kit.Staff(PlatformPermissions.TenantsDeactivate), request, CancellationToken.None);
        Assert.Equal(PlatformTenantDataExportErrors.NotClosed.Code, active.Error?.Code);
        Assert.Empty(_exports.Exports);
        Assert.Empty(_kit.Tenants.Outbox);
    }

    [Fact]
    public async Task Request_ForAClosedCompany_TellsOperations_OnceAtATime_AndWithin30Days()
    {
        PlatformTenant tenant = Closed();
        PlatformAuthorizationContext staff = _kit.Staff(PlatformPermissions.TenantsDeactivate);
        RequestPlatformTenantDataExportRequest request = new() { PlatformTenantId = tenant.Id };

        RequestPlatformTenantDataExportResponse done = await Request().ExecuteAsync(staff, request, CancellationToken.None);

        Assert.True(done.Succeeded);
        PlatformTenantDataExport export = Assert.Single(_exports.Exports);
        Assert.Equal(PlatformTenantDataExportStatus.Requested, export.Status);
        PlatformOutboxMessage message = Assert.Single(_kit.Tenants.Outbox);
        Assert.Equal(PlatformMessageTypes.TenantDataExportRequested, message.Type);
        PlatformPublicEvent published = Assert.Single(PlatformPublicEvents.From(message));
        Assert.Equal(PlatformEventTypes.TenantDataExportRequested, published.Type);
        Assert.Equal(new PlatformTenantDataExportRequestedEvent(tenant.Id, export.Id, _kit.Clock.UtcNow), published.Data);
        Assert.Contains(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.tenants.export_requested");

        RequestPlatformTenantDataExportResponse twice = await Request().ExecuteAsync(staff, request, CancellationToken.None);
        Assert.Equal(PlatformTenantDataExportErrors.AlreadyOpen.Code, twice.Error?.Code);

        ListPlatformTenantDataExportsResponse list = await new ListPlatformTenantDataExportsUseCase(_kit.Gate(), _kit.Tenants, _exports, _kit.Clock, Rules())
            .ExecuteAsync(staff, new ListPlatformTenantDataExportsRequest { PlatformTenantId = tenant.Id }, CancellationToken.None);
        Assert.True(list.IsClosed);
        Assert.Equal(PlatformTenantDataExportErrors.AlreadyOpen.Code, list.Refusal?.Code);

        // The link expired a day ago and the account ended 31 days ago: too late for a new one.
        Assert.True(export.Report(true, "grace@example.test", _kit.Clock.UtcNow.AddDays(7), null, _kit.Clock.UtcNow));
        _kit.Clock.Advance(TimeSpan.FromDays(31));
        RequestPlatformTenantDataExportResponse late = await Request().ExecuteAsync(staff, request, CancellationToken.None);
        Assert.Equal(PlatformTenantDataExportErrors.WindowOverAfter(30).Code, late.Error?.Code);
    }

    // Owner, 2026-11-27: with the payment rule on, a closed company that owes money gets no export; once settled, the days to ask count from that day.
    [Fact]
    public async Task PaymentRule_RefusesWhileAnythingIsOwed_AndTheWindowRunsFromTheSettlement()
    {
        PlatformTenant tenant = Closed();
        PlatformAuthorizationContext staff = _kit.Staff(PlatformPermissions.TenantsDeactivate);
        RequestPlatformTenantDataExportRequest request = new() { PlatformTenantId = tenant.Id };
        _data.Debts[tenant.Id] = new Vixly.Platform.Application.Queries.PlatformTenantDebt([new("USD", 84m)], [], null);

        // The rule is off until the terms say so: the export goes ahead.
        Assert.True((await Request().ExecuteAsync(staff, request, CancellationToken.None)).Succeeded);
        _exports.Exports.Clear();

        Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings settings = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.Create(_kit.Clock.UtcNow);
        settings.Update(true, 30, false, 90, 365, 30, 7, Guid.NewGuid(), _kit.Clock.UtcNow);
        _data.Add(settings);
        RequestPlatformTenantDataExportResponse owed = await Request().ExecuteAsync(staff, request, CancellationToken.None);
        Assert.Equal(PlatformTenantDataExportErrors.BalanceOwed("84.00 USD"), owed.Error);
        Assert.Empty(_exports.Exports);

        // Paid on day 45: the export can be asked until day 75.
        _kit.Clock.Advance(TimeSpan.FromDays(45));
        _data.Debts[tenant.Id] = new Vixly.Platform.Application.Queries.PlatformTenantDebt([], [], _kit.Clock.UtcNow);
        Assert.True((await Request().ExecuteAsync(staff, request, CancellationToken.None)).Succeeded);
        _exports.Exports.Clear();
        _kit.Clock.Advance(TimeSpan.FromDays(31));
        Assert.Equal(PlatformTenantDataExportErrors.WindowOverAfter(30).Code, (await Request().ExecuteAsync(staff, request, CancellationToken.None)).Error?.Code);
    }

    [Fact]
    public async Task Report_RecordsTheResultOnce_ForTheCompanyInTheToken()
    {
        PlatformTenant tenant = Closed();
        await Request().ExecuteAsync(_kit.Staff(PlatformPermissions.TenantsDeactivate), new RequestPlatformTenantDataExportRequest { PlatformTenantId = tenant.Id }, CancellationToken.None);
        PlatformTenantDataExport export = Assert.Single(_exports.Exports);
        ReportTenantDataExportUseCase report = new(_exports, _kit.Audit(), _kit.Store, _kit.Clock);

        ReportTenantDataExportResponse stranger = await report.ExecuteAsync(new PlatformTenantAuthorizationContext(Guid.NewGuid(), "ops", "Operations"),
            new ReportTenantDataExportRequest { ExportId = export.Id, Status = "ready", SentTo = "x@example.test", ExpiresUtc = _kit.Clock.UtcNow.AddDays(7) }, CancellationToken.None);
        Assert.Equal(PlatformTenantDataExportErrors.NotFound.Code, stranger.Error?.Code);

        PlatformTenantAuthorizationContext operations = new(tenant.Id, "ops", "Operations");
        ReportTenantDataExportResponse empty = await report.ExecuteAsync(operations,
            new ReportTenantDataExportRequest { ExportId = export.Id, Status = "ready" }, CancellationToken.None);
        Assert.Equal(PlatformTenantDataExportErrors.ResultInvalid.Code, empty.Error?.Code);

        ReportTenantDataExportResponse ready = await report.ExecuteAsync(operations,
            new ReportTenantDataExportRequest { ExportId = export.Id, Status = "ready", SentTo = "grace@example.test", ExpiresUtc = _kit.Clock.UtcNow.AddDays(7) }, CancellationToken.None);
        Assert.True(ready.Succeeded);
        Assert.Equal(PlatformTenantDataExportStatus.Ready, export.Status);
        Assert.Equal("grace@example.test", export.SentTo);

        ReportTenantDataExportResponse again = await report.ExecuteAsync(operations,
            new ReportTenantDataExportRequest { ExportId = export.Id, Status = "failed", FailureCode = "ops.exports.failed" }, CancellationToken.None);
        Assert.True(again.Succeeded);
        Assert.Equal(PlatformTenantDataExportStatus.Ready, export.Status);
    }

    private RequestPlatformTenantDataExportUseCase Request() => new(_kit.Gate(), _kit.Tenants, _exports, _kit.Outbox(), _kit.Audit(), _kit.Store, _kit.Clock, Rules());

    private Vixly.Platform.Application.CompanyData.PlatformCompanyDataRules Rules() => new(_data, _data);

    private PlatformTenant Closed()
    {
        PlatformTenant tenant = _kit.Tenant(active: true);
        tenant.Deactivate("Account ended", Guid.NewGuid(), _kit.Clock.UtcNow);
        return tenant;
    }
}
