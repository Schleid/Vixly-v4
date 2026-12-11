using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vixly.Operations.Application.Plans;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Operations.Web.Hosting.Training;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsParcelHttpTests.cs
//
// PURPOSE:
// Proves training data (owner, 2026-11-06): staging only, a company tagged `training`, its administrator; four weeks in every area; a reset.
//
// RESPONSIBILITIES:
// - Production maps no Training data page; staging hides it from a company without the tag
// - The load fills an empty company, every area of the menu has data, and the portal passwords show once
// - The reset needs the company's address typed, puts the company back and leaves another company alone
// - A company's own branch holding a code the training needs stops the load with words, not a bare code (owner, 2026-11-06)
// - An unexpected error names the story's own step, not the database helper it went through
// - The random inspection draw picks every parcel it may: the load still finishes (owner, 2026-11-06)
// - A plan without every module refuses to start and lists what is missing; the progress answers while it runs (owner, 2026-12-10)
// - A load into a company a stopped load left half-filled (shelf A-01 already there) empties the leftovers first (owner, 2026-12-10)
// - The reset uses its own login where the site's database user may not delete the history, as the global script sets it;
//   without it, it says so in words; a login to another database or that cannot connect touches nothing
//
// IMPORTANT NOTES:
// - A second host, started as Staging, for these tests only
// =========================================================
public sealed partial class OperationsParcelHttpTests
{
    [SqlServerFact]
    public async Task TrainingData_LoadsFourWeeksInEveryArea_OnStagingOnly_AndResetsForTheNextGroup()
    {
        // Production: no page at all.
        Guid production = NewTenant("prodco", "Prod Co");
        using (CookieClient prodOwner = await OwnerAsync("prodco"))
        {
            Assert.Equal(HttpStatusCode.NotFound, (await prodOwner.GetAsync("/staff/settings/training-data")).Response.StatusCode);
            Assert.IsNotType<OperationsTrainingClock>(_host.Services.GetRequiredService<TimeProvider>());
            Assert.Null(_host.Services.GetService<OperationsTrainingDesk>());
        }

        OperationsWebTestHost productionHost = _host;
        _host = await OperationsWebTestHost.StartAsync(_database.ConnectionString, "Staging");
        _host.Devices.AutoApprove = true;

        // On a real server about one counter parcel in twenty is set aside at random (owner, 2026-11-06): the load must not depend on luck.
        _host.Draw.Picks = true;

        try
        {
            Guid other = NewTenant("otherco", "Other Co");
            (Guid otherCustomer, string _) = await CustomerAsync(other, "kept@otherco.example");
            Guid tenant = NewTenant("hdl", "Harbour Demo Logistics");
            (CookieClient owner, string _) = await OwnerWithKeyAsync("hdl");
            using CookieClient _owner = owner;
            const string Path = "/staff/settings/training-data";

            // Not tagged yet: not found, and not in the menu.
            Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(Path)).Response.StatusCode);
            Assert.DoesNotContain(Path, (await owner.GetAsync("/staff")).Html, StringComparison.Ordinal);
            _host.Platform.Portals["hdl"] = _host.Platform.Portals["hdl"] with { Training = true };
            _host.Services.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>().Remove("vixly:training-gate:" + tenant.ToString("N"));

            (HttpResponseMessage _, string page) = await owner.GetAsync(Path);
            Assert.Contains("/staff/settings/training-data/load", page, StringComparison.Ordinal);
            Assert.Equal(Path + "?done=1", (await owner.PostAsync(Path + "/load", page)).Response.Headers.Location?.OriginalString);
            OperationsTrainingDesk desk = _host.Services.GetRequiredService<OperationsTrainingDesk>();
            await desk.Last(tenant)!.Work;
            OperationsTrainingRun run = desk.Last(tenant)!;
            Assert.True(run.StoppedAt is null, run.StoppedAt + ": " + run.StoppedCode);
            Assert.True(run.Customers >= 25 && run.Shipments >= 40, run.Customers + " customers, " + run.Shipments + " shipments");

            // The random share was 0 during the load, and is the default again for the trainees.
            await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
                Assert.Equal(Vixly.Operations.Domain.Settings.OperationsTenantSettings.DefaultInspectionPercent,
                    (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().TenantSettings.AsNoTracking().SingleAsync()).InspectionPercent);
            }

            // The portal passwords once, then never again.
            string done = WebUtility.HtmlDecode((await owner.GetAsync(Path)).Html);
            Assert.Contains("ana@training.invalid", done, StringComparison.Ordinal);
            Assert.DoesNotContain("ana@training.invalid", WebUtility.HtmlDecode((await owner.GetAsync(Path)).Html), StringComparison.Ordinal);

            // Every area of the menu opens with something in it.
            string menu = (await owner.GetAsync("/staff")).Html;
            Assert.Contains(Path, menu, StringComparison.Ordinal);

            // Today's work waits at each desk: the hub (two flights coming, parcels to forward), Miragoâne's run, the inspection queue, payments to verify.
            Dictionary<string, Guid> places;

            await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
                places = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Warehouses.AsNoTracking().ToDictionaryAsync(item => item.Code, item => item.Id);
            }

            // Every area of the menu opens with something in it (owner, 2026-12-03): a new area fails here until the story fills it.
            IReadOnlyList<string> gaps = await OperationsTrainingCoverage.GapsAsync(owner, places.Values.ToList());
            Assert.True(gaps.Count == 0, "Empty after the training load:\n" + string.Join("\n", gaps));

            Assert.Contains("On their way here (2)", WebUtility.HtmlDecode((await owner.GetAsync("/staff/arrivals?warehouse=" + places["CAY"])).Html), StringComparison.Ordinal);
            Assert.Contains("Plan a dispatch to Miragoâne", WebUtility.HtmlDecode((await owner.GetAsync("/staff/forward?warehouse=" + places["CAY"])).Html), StringComparison.Ordinal);
            Assert.DoesNotContain("No route yet.", WebUtility.HtmlDecode((await owner.GetAsync("/staff/delivery?warehouse=" + places["MIR"])).Html), StringComparison.Ordinal);
            Assert.Contains("iPhone 16", (await owner.GetAsync("/staff/inspection/queue")).Html, StringComparison.Ordinal);
            Assert.Contains("Bank transfer", WebUtility.HtmlDecode((await owner.GetAsync("/staff/cashier/verify")).Html), StringComparison.Ordinal);

            // Claims (Slice 5B step 2): one under review, one waiting for the administrator's approval, one closed.
            string claims = WebUtility.HtmlDecode((await owner.GetAsync("/staff/claims?group=all")).Html);
            Assert.Contains("Under review", claims, StringComparison.Ordinal);
            Assert.Contains("Needs approval", claims, StringComparison.Ordinal);
            Assert.Contains("Closed", claims, StringComparison.Ordinal);

            // Reset: the address must be typed; then the same start again, and the other company untouched.
            (HttpResponseMessage _, string resetPage) = await owner.GetAsync(Path);
            Assert.Contains("Type the company", WebUtility.HtmlDecode((await owner.PostAsync(Path + "/reset", resetPage, ("slug", "nope"))).Html), StringComparison.Ordinal);
            int before;

            await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
                before = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Shipments.CountAsync();
            }

            Assert.Equal(Path + "?done=1", (await owner.PostAsync(Path + "/reset", resetPage, ("slug", "hdl"))).Response.Headers.Location?.OriginalString);
            await desk.Last(tenant)!.Work;
            Assert.True(desk.Last(tenant)!.StoppedAt is null, desk.Last(tenant)!.StoppedAt + ": " + desk.Last(tenant)!.StoppedCode);

            await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
                OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
                Assert.Equal(before, await context.Shipments.CountAsync());
                Assert.Equal(1, (await context.Users.AsNoTracking().ToListAsync()).Count(item => !item.Email.Value.EndsWith("@training.invalid", StringComparison.Ordinal)));
            }

            Assert.Contains("Harbour Demo Logistics", (await owner.GetAsync("/staff")).Html, StringComparison.Ordinal);
            await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(other);
                Assert.True(await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Customers.AnyAsync(item => item.Id == otherCustomer));
            }
        }
        finally
        {
            await _host.DisposeAsync();
            _host = productionHost;
        }

        _ = production;
    }

    [SqlServerFact]
    public async Task TrainingData_Reset_UsesItsOwnLogin_WhenTheSitesUserMayNotDeleteTheHistory()
    {
        OperationsWebTestHost productionHost = _host;
        _host = await OperationsWebTestHost.StartAsync(_database.ConnectionString, "Staging");
        _host.Devices.AutoApprove = true;
        string suffix = Guid.NewGuid().ToString("N")[..8];
        string appLogin = "t_ops_app_" + suffix;
        string appPassword = "Ap!" + Guid.NewGuid().ToString("N");
        string resetPassword = "Rs!" + Guid.NewGuid().ToString("N");

        try
        {
            Guid tenant = NewTenant("hdl", "Harbour Demo Logistics");
            (CookieClient owner, string _) = await OwnerWithKeyAsync("hdl");
            using CookieClient _owner = owner;
            _host.Platform.Portals["hdl"] = _host.Platform.Portals["hdl"] with { Training = true };
            _host.Services.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>().Remove("vixly:training-gate:" + tenant.ToString("N"));
            const string Path = "/staff/settings/training-data";
            (HttpResponseMessage _, string page) = await owner.GetAsync(Path);
            await owner.PostAsync(Path + "/load", page);
            OperationsTrainingDesk desk = _host.Services.GetRequiredService<OperationsTrainingDesk>();
            await desk.Last(tenant)!.Work;
            Assert.True(desk.Last(tenant)!.StoppedAt is null, desk.Last(tenant)!.StoppedAt + ": " + desk.Last(tenant)!.StoppedCode);

            // The site's database user exactly as the global script sets it (section 5b): the history is append-only.
            Microsoft.Data.SqlClient.SqlConnectionStringBuilder admin = new(_database.ConnectionString);
            await SqlAsync(admin.ConnectionString,
                "CREATE LOGIN [" + appLogin + "] WITH PASSWORD = '" + appPassword + "', CHECK_POLICY = OFF; CREATE USER [vixly_operations_app] FOR LOGIN [" + appLogin + "];"
                + " GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[ops] TO [vixly_operations_app];"
                + " DENY UPDATE, DELETE ON OBJECT::[ops].[AuditEntries] TO [vixly_operations_app]; DENY UPDATE, DELETE ON OBJECT::[ops].[TrackingEvents] TO [vixly_operations_app];"
                + " DENY UPDATE, DELETE ON OBJECT::[ops].[WarehouseReceipts] TO [vixly_operations_app];");
            string site = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(admin.ConnectionString) { UserID = appLogin, Password = appPassword, IntegratedSecurity = false }.ConnectionString;
            string reset = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(admin.ConnectionString) { UserID = "vixly_training_reset", Password = resetPassword, IntegratedSecurity = false }.ConnectionString;

            async Task<string?> ResetAsync(string? resetConnection)
            {
                await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
                OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
                context.Database.SetConnectionString(site);

                try
                {
                    await new OperationsTrainingReset(context, tenant, Guid.Empty, resetConnection).RunAsync(CancellationToken.None);
                    return null;
                }
                catch (OperationsTrainingStopped stopped)
                {
                    return stopped.Code;
                }
            }

            // No reset login: the database refuses, and the reset says what to set.
            Assert.Equal("ops.training.reset_not_allowed", await ResetAsync(null));

            // The login, made by the staging script as it is written.
            string script = await File.ReadAllTextAsync(System.IO.Path.Combine(RepositoryRoot(), "build", "scripts", "sql", "one-off", "2026-11-06-staging-training-reset-login.sql"));
            await SqlAsync(admin.ConnectionString, script.Replace("DECLARE @Password nvarchar(128) = N'';", "DECLARE @Password nvarchar(128) = N'" + resetPassword + "';", StringComparison.Ordinal));

            // A login for another database, or one that cannot connect: nothing is touched.
            Assert.Equal("ops.training.reset_other_database", await ResetAsync(new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(reset) { InitialCatalog = "master" }.ConnectionString));
            Assert.Equal("ops.training.reset_login_failed", await ResetAsync(new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(reset) { Password = "wrong-" + suffix }.ConnectionString));
            Assert.True(await CountAsync(admin.ConnectionString, "SELECT COUNT(*) FROM [ops].[Shipments] WHERE [TenantId] = '" + tenant + "'") > 0);

            // With it: the company is cleared, the history too, while the site's user still may not delete it.
            Assert.Null(await ResetAsync(reset));
            Assert.Equal(0, await CountAsync(admin.ConnectionString, "SELECT COUNT(*) FROM [ops].[Shipments] WHERE [TenantId] = '" + tenant + "'"));
            Assert.Equal(0, await CountAsync(admin.ConnectionString, "SELECT COUNT(*) FROM [ops].[TrackingEvents] WHERE [TenantId] = '" + tenant + "'"));
            Assert.Equal(0, await CountAsync(admin.ConnectionString, "SELECT COUNT(*) FROM [ops].[WarehouseReceipts] WHERE [TenantId] = '" + tenant + "'"));

            // The reset login reads and deletes, nothing else.
            Microsoft.Data.SqlClient.SqlException refused = await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() =>
                SqlAsync(reset, "INSERT INTO [ops].[JobRuns] ([Id], [Job], [Handled], [Failed], [CreatedUtc], [LastModifiedUtc]) VALUES (NEWID(), 'x', 0, 0, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET())"));
            Assert.Equal(229, refused.Number);
        }
        finally
        {
            await _host.DisposeAsync();
            _host = productionHost;

            // The test logins go with the test; pooled connections first, or the server refuses to drop a login in use.
            Microsoft.Data.SqlClient.SqlConnection.ClearAllPools();
            await SqlAsync(new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(_database.ConnectionString) { InitialCatalog = "master" }.ConnectionString,
                "IF SUSER_ID('" + appLogin + "') IS NOT NULL DROP LOGIN [" + appLogin + "]; IF SUSER_ID('vixly_training_reset') IS NOT NULL DROP LOGIN [vixly_training_reset];");
        }

        static async Task SqlAsync(string connection, string sql)
        {
            await using Microsoft.Data.SqlClient.SqlConnection open = new(connection);
            await open.OpenAsync();
            await using Microsoft.Data.SqlClient.SqlCommand command = new(sql, open);
            await command.ExecuteNonQueryAsync();
        }

        static async Task<int> CountAsync(string connection, string sql)
        {
            await using Microsoft.Data.SqlClient.SqlConnection open = new(connection);
            await open.OpenAsync();
            await using Microsoft.Data.SqlClient.SqlCommand command = new(sql, open);
            return (int)(await command.ExecuteScalarAsync())!;
        }

        static string RepositoryRoot()
        {
            string root = AppContext.BaseDirectory;

            while (!File.Exists(System.IO.Path.Combine(root, "Vixly.Operations.slnx")))
            {
                root = System.IO.Path.GetDirectoryName(root) ?? throw new InvalidOperationException("Repository root not found.");
            }

            return root;
        }
    }

    [Fact]
    public void TrainingData_AnUnexpectedError_NamesTheStorysStep_NotTheDatabaseHelper()
    {
        const string Trace = "   at Microsoft.EntityFrameworkCore.Query.ShapedQueryCompilingExpressionVisitor.SingleAsync[TSource](IAsyncEnumerable`1 asyncEnumerable, CancellationToken cancellationToken)\n"
            + "   at Vixly.Operations.Web.Hosting.Training.OperationsTrainingSteps.WithAsync[T](Func`2 work) in C:\\src\\OperationsTrainingSteps.cs:line 476\n"
            + "   at Vixly.Operations.Web.Hosting.Training.OperationsTrainingSteps.InvoiceOfAsync(Guid shipment, CancellationToken ct) in C:\\src\\OperationsTrainingSteps.cs:line 295\n"
            + "   at Vixly.Operations.Web.Hosting.Training.OperationsTrainingStory.<>c__DisplayClass5_0.<<WeekAsync>b__2>d.MoveNext() in C:\\src\\OperationsTrainingStory.cs:line 120\n"
            + "   at Vixly.Operations.Web.Hosting.Training.OperationsTrainingStory.RunAsync(CancellationToken ct) in C:\\src\\OperationsTrainingStory.cs:line 40";

        Assert.Equal("OperationsTrainingStory.WeekAsync, line 120 (OperationsTrainingSteps.InvoiceOfAsync, line 295)", OperationsTrainingWhere.Find(Trace));
        Assert.Equal("unexpected", OperationsTrainingWhere.Find(null));
    }

    [SqlServerFact]
    public async Task TrainingData_StopsInWords_WhenTheCompanysOwnBranchHoldsAWarehouseCodeItNeeds()
    {
        OperationsWebTestHost productionHost = _host;
        _host = await OperationsWebTestHost.StartAsync(_database.ConnectionString, "Staging");
        _host.Devices.AutoApprove = true;

        try
        {
            Guid tenant = NewTenant("hdl", "Harbour Demo Logistics");
            (CookieClient owner, string _) = await OwnerWithKeyAsync("hdl");
            using CookieClient _owner = owner;

            // The company's own Les Cayes branch is coded CAY, the code the training's Les Cayes warehouse needs.
            await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
                OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
                context.Add(Vixly.Operations.Domain.Locations.OperationsBranch.Create(tenant, new Vixly.Operations.Domain.Locations.OperationsLocationDetails("CAY", "Les Cayes",
                    Vixly.Operations.Domain.Locations.OperationsPostalAddress.Create("45 Rue Geffrard", null, "Les Cayes", null, null, "HT"), null, null, null, true), "HT",
                    Vixly.Operations.Domain.Locations.OperationsBranchLegal.None, DateTimeOffset.UtcNow));
                await context.SaveChangesAsync();
            }

            _host.Platform.Portals["hdl"] = _host.Platform.Portals["hdl"] with { Training = true };
            _host.Services.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>().Remove("vixly:training-gate:" + tenant.ToString("N"));
            const string Path = "/staff/settings/training-data";
            (HttpResponseMessage _, string page) = await owner.GetAsync(Path);
            await owner.PostAsync(Path + "/load", page);
            OperationsTrainingDesk desk = _host.Services.GetRequiredService<OperationsTrainingDesk>();
            await desk.Last(tenant)!.Work;
            OperationsTrainingRun run = desk.Last(tenant)!;
            Assert.Equal("warehouse CAY", run.StoppedAt);
            Assert.Equal("ops.training.code_in_use", run.StoppedCode);

            string done = WebUtility.HtmlDecode((await owner.GetAsync(Path)).Html);
            Assert.Contains("Stopped at warehouse CAY: One of your own branches or warehouses already uses this code", done, StringComparison.Ordinal);
            Assert.DoesNotContain("ops.training.code_in_use", done, StringComparison.Ordinal);
        }
        finally
        {
            await _host.DisposeAsync();
            _host = productionHost;
        }
    }

    [Fact]
    public async Task TrainingData_RefusesToStart_WhenThePlanLacksAModule_AndShowsProgressWhileItRuns()
    {
        OperationsWebTestHost productionHost = _host;
        _host = await OperationsWebTestHost.StartAsync(_database.ConnectionString, "Staging");
        _host.Devices.AutoApprove = true;
        _host.Draw.Picks = true;

        try
        {
            Guid tenant = NewTenant("hdl", "Harbour Demo Logistics");
            (CookieClient owner, string _) = await OwnerWithKeyAsync("hdl");
            using CookieClient _owner = owner;
            _host.Platform.Portals["hdl"] = _host.Platform.Portals["hdl"] with { Training = true };
            _host.Services.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>().Remove("vixly:training-gate:" + tenant.ToString("N"));
            const string Path = "/staff/settings/training-data";

            // Door pickup missing from the plan (owner, 2026-12-10): said in words, nothing to press, nothing emptied.
            _host.Features.Tenants[tenant] = OperationsPlanFeatures.All with { ModulesOff = new HashSet<string>(StringComparer.Ordinal) { OperationsPlanModules.DoorPickup } };
            (HttpResponseMessage _, string page) = await owner.GetAsync(Path);
            Assert.Contains("data-training-missing", page, StringComparison.Ordinal);
            Assert.DoesNotContain(Path + "/load", page, StringComparison.Ordinal);
            OperationsTrainingDesk desk = _host.Services.GetRequiredService<OperationsTrainingDesk>();
            Assert.Equal(new[] { OperationsPlanModules.DoorPickup }, await desk.MissingAsync(tenant, CancellationToken.None));
            Assert.Null(desk.Last(tenant));

            // Nothing running: no progress to show.
            Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(Path + "/progress")).Response.StatusCode);

            // What a load that stopped part way leaves (owner, 2026-12-10, staging): the branch, the warehouse and its shelf A-01, no customer yet.
            await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
                OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
                Vixly.Operations.Domain.Locations.OperationsBranch branch = Vixly.Operations.Domain.Locations.OperationsBranch.Create(tenant,
                    new Vixly.Operations.Domain.Locations.OperationsLocationDetails("USA", "United States",
                        Vixly.Operations.Domain.Locations.OperationsPostalAddress.Create("2100 SW 45th St", null, "Fort Lauderdale", "FL", "33312", "US"), null, null, null, true),
                    "US", Vixly.Operations.Domain.Locations.OperationsBranchLegal.None, DateTimeOffset.UtcNow);
                Vixly.Operations.Domain.Locations.OperationsWarehouse fll = Vixly.Operations.Domain.Locations.OperationsWarehouse.Create(tenant, branch.Id,
                    new Vixly.Operations.Domain.Locations.OperationsLocationDetails("FLL", "Fort Lauderdale warehouse",
                        Vixly.Operations.Domain.Locations.OperationsPostalAddress.Create("2100 SW 45th St", null, "Fort Lauderdale", "FL", "33312", "US"), null, null, null, true),
                    Vixly.Operations.Domain.Locations.OperationsWarehouseRoles.Receiving | Vixly.Operations.Domain.Locations.OperationsWarehouseRoles.Storage, true, DateTimeOffset.UtcNow);
                context.Add(branch);
                context.Add(fll);
                context.Add(Vixly.Operations.Domain.Receiving.OperationsStorageLocation.Create(tenant, fll.Id, "A-01", Vixly.Operations.Domain.Receiving.OperationsStorageZone.Storage, DateTimeOffset.UtcNow));
                await context.SaveChangesAsync();
            }

            // With every module, the load starts (emptying those leftovers first), and the progress answers in plain JSON until it ends.
            _host.Features.Tenants.Remove(tenant);
            (HttpResponseMessage _, string ready) = await owner.GetAsync(Path);
            Assert.DoesNotContain("data-training-missing", ready, StringComparison.Ordinal);
            await owner.PostAsync(Path + "/load", ready);
            (HttpResponseMessage response, string json) = await owner.GetAsync(Path + "/progress");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using (System.Text.Json.JsonDocument progress = System.Text.Json.JsonDocument.Parse(json))
            {
                Assert.InRange(progress.RootElement.GetProperty("percent").GetInt32(), 0, 100);
                Assert.False(string.IsNullOrEmpty(progress.RootElement.GetProperty("label").GetString()));
            }

            await desk.Last(tenant)!.Work;
            Assert.True(desk.Last(tenant)!.StoppedAt is null, desk.Last(tenant)!.StoppedAt + ": " + desk.Last(tenant)!.StoppedCode);
            (HttpResponseMessage _, string end) = await owner.GetAsync(Path + "/progress");
            using (System.Text.Json.JsonDocument finished = System.Text.Json.JsonDocument.Parse(end))
            {
                Assert.False(finished.RootElement.GetProperty("running").GetBoolean());
                Assert.Equal(100, finished.RootElement.GetProperty("percent").GetInt32());
            }
        }
        finally
        {
            await _host.DisposeAsync();
            _host = productionHost;
        }
    }
}
