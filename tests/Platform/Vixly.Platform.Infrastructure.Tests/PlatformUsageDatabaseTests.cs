using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Domain.Usage;
using Vixly.Platform.Infrastructure.Persistence;
using Vixly.Platform.Infrastructure.Persistence.Queries;
using Vixly.Platform.Infrastructure.Persistence.Repositories;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Platform.Infrastructure.Tests;

// =========================================================
// FILE: PlatformUsageDatabaseTests.cs
//
// PURPOSE:
// The usage counts are stored once per company and day, read back per range and added up (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - First and last days of a range, sums of new customers and shipments, days reported
// - Daily sums of chosen companies; another company is not added in
// - The clean-up removes days past their 3 years
//
// IMPORTANT NOTES:
// - Its own database (class fixture)
// =========================================================
public sealed class PlatformUsageDatabaseTests : IClassFixture<PlatformDatabaseFixture>
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Today = new(2026, 12, 9);

    private readonly PlatformDatabaseFixture _database;

    public PlatformUsageDatabaseTests(PlatformDatabaseFixture database)
    {
        _database = database;
    }

    [SqlServerFact]
    public async Task RangesAreReadAndAddedUp()
    {
        PlatformTenant first = NewTenant("usage1");
        PlatformTenant second = NewTenant("usage2");

        await using (PlatformDbContext context = _database.NewContext())
        {
            context.Tenants.AddRange(first, second);
            context.TenantUsageCounts.AddRange(
                Day(first.Id, Today.AddDays(-5), staff: 2, customers: null, newCustomers: null, shipments: 4),
                Day(first.Id, Today.AddDays(-1), staff: 3, customers: 12, newCustomers: 2, shipments: 6),
                Day(first.Id, Today.AddYears(-4), staff: 1, customers: null, newCustomers: null, shipments: 1),
                Day(second.Id, Today.AddDays(-1), staff: 7, customers: null, newCustomers: null, shipments: 10));
            await context.SaveChangesAsync();
        }

        await using (PlatformDbContext read = _database.NewContext())
        {
            PlatformUsageQueries queries = new(read);
            IReadOnlyList<PlatformUsageRow> rows = await queries.ListRowsAsync(Today.AddDays(-29), Today, "en", CancellationToken.None);
            PlatformUsageRow one = Assert.Single(rows, row => row.PlatformTenantId == first.Id);

            Assert.Equal(2, one.DaysReported);
            Assert.Equal(2, one.First!.Staff);
            Assert.Equal(3, one.Last!.Staff);
            Assert.Equal(12, one.Last.Customers);
            Assert.Equal(2, one.NewCustomers);
            Assert.Equal(10, one.Shipments);
            Assert.Equal("US", one.CountryCode);
            Assert.Null(Assert.Single(rows, row => row.PlatformTenantId == second.Id).NewCustomers);

            IReadOnlyList<PlatformUsageDayTotal> days = await queries.DailyTotalsAsync(Today.AddDays(-29), Today, new[] { first.Id }, CancellationToken.None);
            Assert.Equal(new[] { 4, 6 }, days.Select(day => day.Shipments));
            Assert.Equal(12, days[^1].Customers);
            Assert.Null(days[0].Customers);
        }

        await using (PlatformDbContext clean = _database.NewContext())
        {
            Assert.Equal(1, await new PlatformUsageCountRepository(clean).DeleteDaysBeforeAsync(PlatformTenantUsageDay.KeepFrom(Today), CancellationToken.None));
        }
    }

    private static PlatformTenantUsageDay Day(Guid tenantId, DateOnly day, int staff, int? customers, int? newCustomers, int shipments)
    {
        PlatformTenantUsageDay row = PlatformTenantUsageDay.Start(tenantId, day, Now);
        row.Report(staff, 1, staff, 0, customers, customers, newCustomers, shipments, Now);
        return row;
    }

    private PlatformTenant NewTenant(string tag)
    {
        PlatformTenant tenant = PlatformTenant.CreateByStaff(
            "TEN-" + tag.ToUpperInvariant(),
            "cmp-" + tag,
            PlatformCompanyDetails.Create("Orbit Freight LLC", "Orbit " + tag, EmailAddress.Create("office@orbit.example"), PhoneNumber.Create("+1 305 555 0199"),
                PlatformPostalAddress.Create("1 Dock Road", null, "Miami", "FL", "33101", "US")),
            PlatformTenantContactDetails.Create(PlatformTenantContactRole.Owner, "Ada Byron", EmailAddress.Create("owner@orbit.example"), null),
            LanguageCode.En,
            "America/New_York",
            _database.ActorUserId,
            Now.AddDays(-60)).Tenant;
        tenant.Activate(_database.ActorUserId, Now.AddDays(-60));
        return tenant;
    }
}
