using System.Text;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Infrastructure.Persistence;
using Vixly.Platform.Infrastructure.Persistence.Queries;
using Vixly.Platform.Infrastructure.Persistence.Repositories;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.Paging;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Platform.Infrastructure.Tests;

// =========================================================
// FILE: PlatformComplianceRecordsDatabaseTests.cs
//
// PURPOSE:
// Proves the service providers, data requests and incidents against SQL Server (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Round-trip a provider with an objection, a request with a filed line, an incident with a company told, and the settings
// - The public list shows only providers of company data in effect; overdue requests are counted
//
// IMPORTANT NOTES:
// - Needs VIXLY_TEST_SQL_SERVER; skipped otherwise
// - Shared database: each test uses its own labels
// =========================================================
public sealed class PlatformComplianceRecordsDatabaseTests : IClassFixture<PlatformDatabaseFixture>
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Today = new(2026, 12, 3);

    private readonly PlatformDatabaseFixture _database;

    public PlatformComplianceRecordsDatabaseTests(PlatformDatabaseFixture database)
    {
        _database = database;
    }

    [SqlServerFact]
    public async Task Records_RoundTrip_WithNamesFilesAndCounts()
    {
        Guid actor = _database.ActorUserId;
        string tag = Guid.NewGuid().ToString("N")[..8];
        PlatformTenant tenant = PlatformTenant.CreateByStaff("TEN-" + tag[..6].ToUpperInvariant(), "rec-" + tag,
            PlatformCompanyDetails.Create("Orbit Freight LLC", "Orbit " + tag, EmailAddress.Create("office@orbit.example"), PhoneNumber.Create("+1 305 555 0199"),
                PlatformPostalAddress.Create("1 Dock Road", null, "Miami", "FL", "33101", "US")),
            PlatformTenantContactDetails.Create(PlatformTenantContactRole.Owner, "Ada Byron", EmailAddress.Create("owner@orbit.example"), null), LanguageCode.En, "America/New_York", actor,
            Now.AddDays(-1)).Tenant;
        tenant.Activate(actor, Now.AddDays(-1));
        PlatformServiceProvider host = PlatformServiceProvider.Add("Host " + tag, "Hosting", "All company data", "US", PlatformProviderAccount.Vixly, null, true, Today.AddYears(-1), true, 30, actor, Now);
        PlatformServiceProvider later = PlatformServiceProvider.Add("Later " + tag, "Email", "Addresses", "US", PlatformProviderAccount.Vixly, null, true, Today.AddDays(40), false, 30, actor, Now);
        PlatformDataRequest request = PlatformDataRequest.Log(Today.AddDays(-40), "Ada " + tag, null, PlatformDataRequestChannel.Email, PlatformDataRequestKind.See, tenant.Id, "Copy please", 30,
            actor, Now);
        PlatformComplianceEntry filed = PlatformComplianceEntry.Write(PlatformComplianceRecordKind.DataRequest, request.Id, PlatformComplianceEntryKind.Note, "Letter received", actor, Now,
            "letter.pdf", "application/pdf", Encoding.ASCII.GetBytes("%PDF-1.7 letter"));
        PlatformIncident incident = PlatformIncident.Open(Now.AddHours(-3), "Incident " + tag, "What happened", null, 72, 30, actor, Now);
        PlatformIncidentCompany company = PlatformIncidentCompany.Add(incident.Id, tenant.Id, Now);
        company.Notified("We found a problem.", Now);

        await using (PlatformDbContext context = _database.NewContext())
        {
            context.Tenants.Add(tenant);
            PlatformComplianceRepository store = new(context);
            store.AddProvider(host);
            store.AddProvider(later);
            store.AddObjection(PlatformProviderObjection.Record(host.Id, tenant.Id, "We object", actor, Now));
            store.AddRequest(request);
            store.AddEntry(filed);
            store.AddIncident(incident);
            store.AddIncidentCompany(company);

            if (await store.GetSettingsAsync(CancellationToken.None) is null)
            {
                store.AddSettings(PlatformComplianceSettings.Defaults(Now));
            }

            Assert.True(await new PlatformUnitOfWork(context).SaveChangesAsync(CancellationToken.None));
        }

        await using (PlatformDbContext context = _database.NewContext())
        {
            PlatformComplianceRecords records = new(context);
            PlatformServiceProviderItem stored = Assert.Single(await records.ListProvidersAsync(CancellationToken.None), item => item.Id == host.Id);
            Assert.Equal(tenant.TenantCode, Assert.Single(stored.Objections).TenantCode);

            IReadOnlyList<PlatformPublicProviderItem> published = await records.ListPublicProvidersAsync(Today, CancellationToken.None);
            Assert.Contains(published, item => item.Name == host.Name);
            Assert.DoesNotContain(published, item => item.Name == later.Name);

            PagedResult<PlatformDataRequestItem> overdue = await records.ListRequestsAsync(null, true, Today, PagedRequest.Create(1, 200), CancellationToken.None);
            PlatformDataRequestItem item = Assert.Single(overdue.Items, row => row.Id == request.Id);
            Assert.Contains(tenant.TenantCode, item.TenantName);
            Assert.True(await records.CountOverdueRequestsAsync(Today, CancellationToken.None) >= 1);

            PlatformComplianceEntryItem line = Assert.Single(await records.ListEntriesAsync(PlatformComplianceRecordKind.DataRequest, request.Id, CancellationToken.None));
            Assert.Equal("letter.pdf", line.FileName);
            Assert.Equal("application/pdf", (await records.GetFileAsync(line.Id, CancellationToken.None))!.ContentType);

            PlatformIncidentItem opened = (await records.GetIncidentAsync(incident.Id, CancellationToken.None))!;
            Assert.Equal((1, 1), (opened.Companies, opened.Notified));
            Assert.Equal(incident.FoundUtc.AddHours(72), opened.TellCompaniesByUtc);
            Assert.Equal("We found a problem.", Assert.Single(await records.ListIncidentCompaniesAsync(incident.Id, CancellationToken.None)).NoticeText);
            Assert.Equal(tenant.Id, (await records.FindTenantAsync(tenant.TenantCode.ToLowerInvariant(), CancellationToken.None))!.Id);
            Assert.Contains(tenant.Id, await records.ListActiveTenantIdsAsync(CancellationToken.None));
            Assert.NotNull(await new PlatformComplianceRepository(context).GetSettingsAsync(CancellationToken.None));
        }
    }
}
