using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Infrastructure.Persistence;
using OtpNet;
using Vixly.Operations.Application.Exports;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Web.Hosting;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsDataExportHttpTests.cs
//
// PURPOSE:
// Proves Company → Export your data end to end (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - The Owner starts an export; the job prepares a ZIP of CSV files with a README; the Owner downloads it
// - The ZIP holds this company only and no secret column
// - Emails tell the Owner when it starts and when it is ready
// - Other staff never see the tab and are refused
// - After the account ends, Control asks; the Owner on file gets a link that works while the site is closed; Control is told
//
// IMPORTANT NOTES:
// - Real pipeline, real database (VIXLY_TEST_SQL_SERVER); the job is run by hand
// =========================================================
public sealed class OperationsDataExportHttpTests : IClassFixture<OperationsWebDatabase>, IAsyncLifetime
{
    private const string Password = "harbour lights at dawn";

    private static readonly Regex ManualKey = new("<code>(?<key>[A-Z2-7]{16,})</code>", RegexOptions.CultureInvariant);

    private static readonly Regex DownloadLink = new("href=\"(?<link>/staff/company/export/[0-9a-f-]{36}/download)\"", RegexOptions.CultureInvariant);

    private readonly OperationsWebDatabase _database;

    private OperationsWebTestHost _host = null!;

    private string _ownerKey = string.Empty;

    public OperationsDataExportHttpTests(OperationsWebDatabase database)
    {
        _database = database;
    }

    public async Task InitializeAsync()
    {
        _host = await OperationsWebTestHost.StartAsync(_database.ConnectionString);
        _host.Devices.AutoApprove = true;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [SqlServerFact]
    public async Task TheOwner_ExportsTheCompanysData_AsCsvFiles_WithoutSecrets()
    {
        NewTenant("otherexp", "Other Export");
        using CookieClient other = await OwnerAsync("otherexp");
        NewTenant("expco", "Export Co");
        using CookieClient owner = await OwnerAsync("expco");

        (HttpResponseMessage _, string company) = await owner.GetAsync("/staff/company");
        Assert.Contains("href=\"/staff/company/export\"", company, StringComparison.Ordinal);
        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/company/export");
        Assert.Contains("Prepare the export", page, StringComparison.Ordinal);
        Assert.Contains("Left out: passwords", page, StringComparison.Ordinal);

        (HttpResponseMessage asked, string _) = await owner.PostAsync("/staff/company/export", page);

        if (asked.Headers.Location?.OriginalString.StartsWith("/staff/confirm", StringComparison.Ordinal) == true)
        {
            (HttpResponseMessage _, string confirm) = await owner.GetAsync(asked.Headers.Location.OriginalString);
            await owner.PostAsync("/staff/confirm", confirm, ("code", Code(_ownerKey, DateTime.UtcNow.AddSeconds(30))), ("returnUrl", "/staff/company/export"));
            (asked, _) = await owner.PostAsync("/staff/company/export", page);
        }

        Assert.Equal("/staff/company/export?done=asked", asked.Headers.Location?.OriginalString);

        (HttpResponseMessage _, string waiting) = await owner.GetAsync("/staff/company/export");
        Assert.Contains("The export is being prepared.", waiting, StringComparison.Ordinal);
        Assert.DoesNotContain("Prepare the export", waiting, StringComparison.Ordinal);
        (HttpResponseMessage _, string twice) = await owner.PostAsync("/staff/company/export", page);
        Assert.Contains("An export is already being prepared.", twice, StringComparison.Ordinal);

        int done = await _host.Services.GetRequiredService<OperationsDataExportWorker>().RunAsync(CancellationToken.None);
        Assert.True(done >= 1);
        Assert.Contains(_host.Mailer.DataExports, mail => mail.Kind == "started" && mail.ToAddress == "grace@expco.example");
        Assert.Contains(_host.Mailer.DataExports, mail => mail.Kind == "ready" && mail.Link.EndsWith("/staff/company/export", StringComparison.Ordinal));
        Assert.DoesNotContain(_host.Mailer.DataExports, mail => mail.ToAddress == "grace@otherexp.example");

        (HttpResponseMessage _, string ready) = await owner.GetAsync("/staff/company/export");
        string link = DownloadLink.Match(ready).Groups["link"].Value;
        Assert.NotEmpty(link);

        (HttpResponseMessage file, string _) = await owner.GetAsync(link);
        Assert.Equal("application/zip", file.Content.Headers.ContentType?.MediaType);
        Assert.Contains("no-store", file.Headers.CacheControl?.ToString() ?? string.Empty, StringComparison.Ordinal);
        Assert.StartsWith("expco-data-", file.Content.Headers.ContentDisposition?.FileNameStar ?? file.Content.Headers.ContentDisposition?.FileName ?? string.Empty, StringComparison.Ordinal);

        using ZipArchive zip = new(new MemoryStream(await file.Content.ReadAsByteArrayAsync()), ZipArchiveMode.Read);
        Dictionary<string, string> files = zip.Entries.ToDictionary(entry => entry.FullName, Read, StringComparer.Ordinal);
        Assert.Contains("README.txt", files.Keys);
        Assert.Contains("Data export of Export Co", files["README.txt"], StringComparison.Ordinal);
        Assert.Contains("Customers.csv", files.Keys);
        Assert.Contains("grace@expco.example", files["Users.csv"], StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(files.Values, text => text.Contains("PasswordHash", StringComparison.Ordinal) || text.Contains("SecretHash", StringComparison.Ordinal));
        Assert.DoesNotContain(files.Keys, name => name.StartsWith("UserSessions", StringComparison.Ordinal) || name.StartsWith("DataExports", StringComparison.Ordinal));
        Assert.DoesNotContain(files.Values, text => text.Contains("otherexp", StringComparison.OrdinalIgnoreCase));

        (HttpResponseMessage _, string history) = await owner.GetAsync("/staff/audit");
        Assert.Contains("ops.exports.downloaded", history, StringComparison.Ordinal);
    }

    [SqlServerFact]
    public async Task OtherStaff_NeverSeeTheExport_AndAreRefused()
    {
        NewTenant("expstaff", "Export Staff");
        using CookieClient owner = await OwnerAsync("expstaff");
        using CookieClient ada = await StaffAsync(owner, "expstaff");

        (HttpResponseMessage _, string company) = await ada.GetAsync("/staff/company");
        Assert.DoesNotContain("/staff/company/export", company, StringComparison.Ordinal);
        (HttpResponseMessage _, string page) = await ada.GetAsync("/staff/company/export");
        Assert.DoesNotContain("Prepare the export", page, StringComparison.Ordinal);
        (HttpResponseMessage refused, string _) = await ada.PostAsync("/staff/company/export", page);
        Assert.Null(refused.Headers.Location);
        (HttpResponseMessage download, string _) = await ada.GetAsync("/staff/company/export/" + Guid.NewGuid() + "/download");
        Assert.NotEqual("application/zip", download.Content.Headers.ContentType?.MediaType);
        Assert.Empty(_host.Mailer.DataExports);
    }

    // Owner, 2026-11-27: the payment rule, decided by Control: while an invoice is overdue the Owner is sent to Billing and the export is refused;
    // when Control cannot answer, the export waits.
    [SqlServerFact]
    public async Task TheOwner_CannotExport_WhileAnInvoiceIsOverdue()
    {
        Guid tenant = NewTenant("expdue", "Export Due");
        using CookieClient owner = await OwnerAsync("expdue");
        _host.DataExportAllowance.Answers[tenant] = new Vixly.Operations.Application.Ports.OperationsDataExportAllowance(false,
            new[] { new Vixly.Operations.Application.Ports.OperationsDataExportOverdue("USD", 84m) }, false);

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/company/export");
        Assert.Contains("Overdue invoices (84.00 USD) must be paid before the data can be exported.", System.Net.WebUtility.HtmlDecode(page), StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/billing\"", page, StringComparison.Ordinal);
        Assert.DoesNotContain("Prepare the export", page, StringComparison.Ordinal);

        (HttpResponseMessage asked, string answer) = await owner.PostAsync("/staff/company/export", page);

        if (asked.Headers.Location?.OriginalString.StartsWith("/staff/confirm", StringComparison.Ordinal) == true)
        {
            (HttpResponseMessage _, string confirm) = await owner.GetAsync(asked.Headers.Location.OriginalString);
            await owner.PostAsync("/staff/confirm", confirm, ("code", Code(_ownerKey, DateTime.UtcNow.AddSeconds(30))), ("returnUrl", "/staff/company/export"));
            (asked, answer) = await owner.PostAsync("/staff/company/export", page);
        }

        Assert.Null(asked.Headers.Location);
        Assert.Contains("84.00 USD", System.Net.WebUtility.HtmlDecode(answer), StringComparison.Ordinal);

        _host.DataExportAllowance.Answers[tenant] = Vixly.Operations.Application.Ports.OperationsDataExportAllowance.NotAnswered;
        Assert.Contains("Try again in a few minutes.", (await owner.GetAsync("/staff/company/export")).Html, StringComparison.Ordinal);
        Assert.Empty(_host.Mailer.DataExports);
    }

    // Owner, 2026-11-26: after the account ends, Control asks; the Owner on file gets a 7-day link that works while the site is closed.
    [SqlServerFact]
    public async Task Control_AsksForAClosedCompanysData_TheOwnerGetsALink_AndControlIsTold()
    {
        Guid tenant = NewTenant("closedexp", "Closed Export");
        using CookieClient owner = await OwnerAsync("closedexp");
        Guid request = Guid.NewGuid();
        long sequence = DateTime.UtcNow.Ticks;

        _host.Platform.Tenant("closedexp", tenant, "deactivated");
        _host.Platform.Events.Add(new OperationsPlatformEvent(sequence, OperationsPlatformEventTypes.TenantStatusChanged, tenant));
        _host.Platform.Events.Add(new OperationsPlatformEvent(sequence + 1, OperationsPlatformEventTypes.TenantDataExportRequested, tenant, request));
        await FeedAsync();

        Assert.True(await _host.Services.GetRequiredService<OperationsDataExportWorker>().RunAsync(CancellationToken.None) >= 1);
        await DeliverAsync();

        Vixly.Operations.Application.Ports.OperationsDataExportMail mail = Assert.Single(_host.Mailer.DataExports, item => item.Kind == "link");
        Assert.Equal("grace@closedexp.example", mail.ToAddress);
        Assert.DoesNotContain(_host.Mailer.DataExports, item => item.Kind == "started");
        (Guid reportedTenant, OperationsDataExportReport report) = Assert.Single(_host.DataExportReports.Reports);
        Assert.Equal(tenant, reportedTenant);
        Assert.Equal(request, report.RequestId);
        Assert.Equal(OperationsDataExportReport.Ready, report.Status);
        Assert.Equal("grace@closedexp.example", report.SentTo);
        Assert.NotNull(report.ExpiresUtc);

        // The site is closed, but the link works without signing in.
        using CookieClient anyone = _host.Browser("closedexp.techcrafters.ltd");
        (HttpResponseMessage closed, string _) = await anyone.GetAsync("/staff/sign-in");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, closed.StatusCode);

        string path = new Uri(mail.Link).AbsolutePath;
        Assert.StartsWith("/data-export/" + tenant.ToString("N"), path, StringComparison.Ordinal);
        (HttpResponseMessage file, string _) = await anyone.GetAsync(path);
        Assert.Equal("application/zip", file.Content.Headers.ContentType?.MediaType);
        Assert.Contains("no-store", file.Headers.CacheControl?.ToString() ?? string.Empty, StringComparison.Ordinal);
        using (ZipArchive zip = new(new MemoryStream(await file.Content.ReadAsByteArrayAsync()), ZipArchiveMode.Read))
        {
            Assert.Contains("grace@closedexp.example", Read(zip.GetEntry("Users.csv")!), StringComparison.OrdinalIgnoreCase);
        }

        // A changed link, or one naming another company, finds nothing.
        string wrong = path[..^1] + (path[^1] == 'a' ? 'b' : 'a');
        (HttpResponseMessage refused, string text) = await anyone.GetAsync(wrong);
        Assert.Equal(System.Net.HttpStatusCode.NotFound, refused.StatusCode);
        Assert.Contains("This link has expired or is not valid.", text, StringComparison.Ordinal);
        (HttpResponseMessage other, string _) = await anyone.GetAsync("/data-export/" + Guid.NewGuid().ToString("N") + path[(("/data-export/").Length + 32)..]);
        Assert.Equal(System.Net.HttpStatusCode.NotFound, other.StatusCode);

        // A replayed request never makes a second export.
        _host.Platform.Events.Add(new OperationsPlatformEvent(sequence + 2, OperationsPlatformEventTypes.TenantDataExportRequested, tenant, request));
        await FeedAsync();
        await _host.Services.GetRequiredService<OperationsDataExportWorker>().RunAsync(CancellationToken.None);
        Assert.Single(_host.Mailer.DataExports, item => item.Kind == "link");
    }

    // Owner, 2026-11-27: Control asks to delete a closed company's data: every row of the company and its files go, the other company keeps everything,
    // the record of the deletion stays, Control is told once, and a replayed request deletes nothing more.
    [SqlServerFact]
    public async Task Control_DeletesAClosedCompanysData_AndNothingOfAnotherCompany()
    {
        Guid keep = NewTenant("keepco", "Keep Co");
        using CookieClient keeper = await OwnerAsync("keepco");
        Guid tenant = NewTenant("goneco", "Gone Co");
        using CookieClient owner = await OwnerAsync("goneco");
        string fileKey;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            fileKey = await scope.ServiceProvider.GetRequiredService<IOperationsFileStore>().SaveAsync(tenant, "terms", Png(), "image/png", CancellationToken.None);
        }

        Assert.True(await CountAsync(tenant) > 0);
        long kept = await CountAsync(keep);
        Guid request = Guid.NewGuid();
        long sequence = DateTime.UtcNow.Ticks;
        _host.Platform.Tenant("goneco", tenant, "deactivated");
        _host.Platform.Events.Add(new OperationsPlatformEvent(sequence, OperationsPlatformEventTypes.TenantDataDeleteRequested, tenant, request));
        await FeedAsync();

        OperationsDataDeletionWorker worker = _host.Services.GetRequiredService<OperationsDataDeletionWorker>();
        Assert.Equal(1, await worker.RunAsync(CancellationToken.None));
        await DeliverAsync();

        Assert.Equal(0, await CountAsync(tenant));
        Assert.Equal(kept, await CountAsync(keep));
        (Guid reportedTenant, Vixly.Operations.Application.Deletions.OperationsDataDeletionReport report) = Assert.Single(_host.DataDeletionReports.Reports);
        Assert.Equal((tenant, request), (reportedTenant, report.RequestId));
        Assert.True(report.Rows > 0);
        Assert.True(report.Files >= 1);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Null(await scope.ServiceProvider.GetRequiredService<IOperationsFileStore>().ReadAsync(tenant, fileKey, CancellationToken.None));
            Vixly.Operations.Domain.Deletions.OperationsDataDeletion record = Assert.Single(await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().DataDeletions.ToListAsync());
            Assert.Equal(Vixly.Operations.Domain.Deletions.OperationsDataDeletionStatus.Done, record.Status);
        }

        _host.Platform.Events.Add(new OperationsPlatformEvent(sequence + 1, OperationsPlatformEventTypes.TenantDataDeleteRequested, tenant, request));
        await FeedAsync();
        Assert.Equal(0, await worker.RunAsync(CancellationToken.None));
        Assert.Single(_host.DataDeletionReports.Reports);
        Assert.Equal(kept, await CountAsync(keep));
    }

    // Every row carrying the company's id, in every table but the deletion records, the system's and the feed's. The outbox is left out:
    // the report to Control is written there once everything else is gone.
    private async Task<long> CountAsync(Guid tenantId)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        System.Data.Common.DbConnection connection = context.Database.GetDbConnection();
        await connection.OpenAsync();
        List<string> tables = new();

        await using (System.Data.Common.DbCommand list = connection.CreateCommand())
        {
            list.CommandText = "SELECT TABLE_SCHEMA + '.' + TABLE_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'TenantId' AND TABLE_SCHEMA = 'ops' "
                + "AND TABLE_NAME NOT IN ('DataDeletions', 'DataProtectionKeys', 'JobRuns', 'PlatformFeedPositions', 'OutboxMessages')";
            await using System.Data.Common.DbDataReader reader = await list.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                tables.Add(reader.GetString(0));
            }
        }

        long total = 0;

        foreach (string table in tables)
        {
            await using System.Data.Common.DbCommand count = connection.CreateCommand();
            count.CommandText = "SELECT COUNT_BIG(*) FROM " + string.Join('.', table.Split('.').Select(part => "[" + part + "]")) + " WHERE TenantId = @tenant";
            count.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@tenant", tenantId));
            total += (long)(await count.ExecuteScalarAsync())!;
        }

        return total;
    }

    private static byte[] Png() => Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=");

    // Nobody to send it to: Control is told at once.
    [SqlServerFact]
    public async Task Control_IsTold_WhenThereIsNoOwnerToSendTheExportTo()
    {
        Guid tenant = NewTenant("noownerexp", "No Owner Export");
        _host.Platform.Accounts[tenant] = _host.Platform.Accounts[tenant] with { OwnerEmail = null };
        Guid request = Guid.NewGuid();
        _host.Platform.Events.Add(new OperationsPlatformEvent(DateTime.UtcNow.Ticks, OperationsPlatformEventTypes.TenantDataExportRequested, tenant, request));
        await FeedAsync();
        await DeliverAsync();

        (Guid _, OperationsDataExportReport report) = Assert.Single(_host.DataExportReports.Reports, item => item.Report.RequestId == request);
        Assert.Equal(OperationsDataExportReport.Failed, report.Status);
        Assert.Equal("ops.exports.no_owner", report.FailureCode);
        Assert.Empty(_host.Mailer.DataExports);
    }

    private static string Read(ZipArchiveEntry entry)
    {
        using StreamReader reader = new(entry.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static string Code(string manualKey, DateTime at) => new Totp(Base32Encoding.ToBytes(manualKey)).ComputeTotp(at);

    private Guid NewTenant(string slug, string company)
    {
        Guid tenant = Guid.NewGuid();
        _host.Platform.Tenant(slug, tenant, "active");
        _host.Platform.Accounts[tenant] = new OperationsTenantAccount(tenant, slug, company + " LLC", company, "en", "Grace Hopper", "grace@" + slug + ".example");
        return tenant;
    }

    // The feed, then every message it queued, each in its own scope as the hosted workers do.
    private async Task FeedAsync()
    {
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<OperationsPlatformFeedClock>().RunAsync(CancellationToken.None);
        }

        await DeliverAsync();
    }

    private async Task DeliverAsync()
    {
        IReadOnlyList<Guid> due;

        await using (AsyncServiceScope lease = _host.Services.CreateAsyncScope())
        {
            due = await lease.ServiceProvider.GetRequiredService<OperationsOutboxDispatcher>().LeaseAsync(CancellationToken.None);
        }

        foreach (Guid messageId in due)
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<OperationsOutboxDispatcher>().HandleAsync(messageId, null, CancellationToken.None);
        }
    }

    private static async Task EnrolAsync(CookieClient browser)
    {
        (HttpResponseMessage _, string page) = await browser.GetAsync("/devices/enrol");
        await browser.PostAsync("/devices/enrol", page, ("name", "Laptop"), ("kind", "pc"));
        Assert.NotNull(browser.Cookie(OperationsCookies.Device));
    }

    // Ada, invited by the Owner with a role that edits the website only.
    private async Task<CookieClient> StaffAsync(CookieClient owner, string slug)
    {
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", form, ("name", "Website editor"), ("permissions", "ops.brand.view"), ("permissions", "ops.brand.edit"));
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Website editor</option>").Groups["id"].Value;
        await owner.PostAsync("/staff/people/invite", people, ("fullName", "Ada Lovelace"), ("email", "ada@" + slug + ".example"), ("language", "en"), ("roleId", role), ("scope", "tenant"));

        string link = _host.Mailer.Invitations.Last().Link;
        CookieClient ada = _host.Browser(slug + ".techcrafters.ltd");
        await ada.AcceptInvitationAsync(link, Password);
        await EnrolAsync(ada);
        return ada;
    }

    private async Task<CookieClient> OwnerAsync(string slug)
    {
        Guid tenant = _host.Platform.Portals[slug].TenantId!.Value;
        await _host.InviteOwnerAsync(tenant);
        CookieClient browser = _host.Browser(slug + ".techcrafters.ltd");
        string link = _host.Mailer.Invitations.Last(invitation => invitation.Link.Contains(slug, StringComparison.Ordinal)).Link;
        (HttpResponseMessage _, string invitation) = await browser.GetAsync(new Uri(link).PathAndQuery);
        (HttpResponseMessage accepted, string _) = await browser.PostAsync("/invitation", invitation, ("token", Uri.UnescapeDataString(link.Split("token=")[1])), ("password", Password));
        (HttpResponseMessage _, string enrol) = await browser.GetAsync(accepted.Headers.Location!.OriginalString);
        _ownerKey = ManualKey.Match(enrol).Groups["key"].Value;
        await browser.PostAsync("/staff/sign-in/enrol", enrol, ("code", Code(_ownerKey, DateTime.UtcNow)));
        Assert.NotNull(browser.Cookie(OperationsCookies.Session));
        await EnrolAsync(browser);
        return browser;
    }
}
