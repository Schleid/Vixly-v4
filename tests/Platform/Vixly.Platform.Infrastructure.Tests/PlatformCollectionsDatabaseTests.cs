using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Billing;
using Vixly.Platform.Domain.Collections;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Infrastructure.Persistence;
using Vixly.Platform.Infrastructure.Persistence.Queries;
using Vixly.Platform.Infrastructure.Persistence.Repositories;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.Paging;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Platform.Infrastructure.Tests;

// =========================================================
// FILE: PlatformCollectionsDatabaseTests.cs
//
// PURPOSE:
// Proves the Slice 6 mapping against SQL Server: settings, cases, history, the blocked subscription and the read models.
//
// RESPONSIBILITIES:
// - Round-trip settings, a case with its history and a blocked subscription
// - One open case per tenant and one card retry per invoice and day, even from another host
// - The clock's tenant list, the case list, overdue invoices and the dashboard
//
// IMPORTANT NOTES:
// - Needs VIXLY_TEST_SQL_SERVER; skipped otherwise
// =========================================================
public sealed class PlatformCollectionsDatabaseTests : IClassFixture<PlatformDatabaseFixture>
{
    private static readonly DateTimeOffset Now = new(2026, 10, 1, 0, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Later = Now.AddDays(20);

    private readonly PlatformDatabaseFixture _database;

    public PlatformCollectionsDatabaseTests(PlatformDatabaseFixture database)
    {
        _database = database;
    }

    [SqlServerFact]
    public async Task CaseHistoryAndBlockedSubscription_RoundTrip_AndTheReadModelsFindThem()
    {
        (PlatformTenant tenant, PlatformSubscription subscription, PlatformInvoice invoice) = NewOverdue();
        tenant.Activate(Guid.NewGuid(), Now);
        PlatformCollectionsSettings settings = PlatformCollectionsSettings.Create(Now);
        (PlatformCollectionCase collection, PlatformCollectionCaseEvent opened) = PlatformCollectionCase.Open(tenant.Id, subscription.Id, invoice.DueUtc, Now.AddDays(1));
        PlatformCollectionCaseEvent warning = collection.Advance(PlatformCollectionStep.FinalWarning, settings, Now.AddDays(10));
        PlatformCollectionCaseEvent blocked = collection.Advance(PlatformCollectionStep.Block, settings, Now.AddDays(14));
        subscription.BlockForNonPayment(invoice.Number, Now.AddDays(14));

        await using (PlatformDbContext context = _database.NewContext())
        {
            context.Tenants.Add(tenant);
            context.Plans.AddRange(_plans);
            context.Subscriptions.Add(subscription);
            context.Invoices.Add(invoice);
            PlatformCollectionsRepository repository = new(context);

            if (await repository.FindSettingsAsync(CancellationToken.None) is null)
            {
                repository.AddSettings(settings);
            }

            repository.AddCase(collection);
            repository.AddEvents(new[] { opened, warning, blocked });
            Assert.True(await new PlatformUnitOfWork(context).SaveChangesAsync(CancellationToken.None));
        }

        await using PlatformDbContext check = _database.NewContext();
        PlatformCollectionsRepository store = new(check);

        Assert.NotNull(await store.FindSettingsAsync(CancellationToken.None));
        PlatformCollectionCase loaded = (await store.GetOpenCaseAsync(tenant.Id, CancellationToken.None))!;
        Assert.Equal(PlatformCollectionStage.Blocked, loaded.Stage);
        Assert.Equal(collection.PlannedBlockUtc, loaded.PlannedBlockUtc);
        PlatformSubscription reloaded = (await new PlatformSubscriptionRepository(check).GetAsync(subscription.Id, CancellationToken.None))!;
        Assert.Equal(PlatformSubscriptionStatus.BlockedForNonPayment, reloaded.Status);
        Assert.Equal(PlatformSubscriptionStatus.Active, reloaded.StatusBeforeBlock);
        Assert.Contains(await store.ListTenantsToCheckAsync(Later, null, 5000, CancellationToken.None), id => id == tenant.Id);
        Assert.Single(await new PlatformInvoiceRepository(check).ListOverdueForTenantAsync(tenant.Id, Later, CancellationToken.None));

        PlatformCollectionsQueries queries = new(check);
        PagedResult<PlatformCollectionCaseItem> listed = await queries.ListCasesAsync(
            new PlatformCollectionCaseFilter(PlatformCollectionCaseStatus.Open, PlatformCollectionStage.Blocked, "USD", false, "Atlas", tenant.Id), PagedRequest.Create(1, 25), Later, CancellationToken.None);
        PlatformCollectionCaseItem row = Assert.Single(listed.Items);

        // Owner, 2026-11-26: the Tenants list shows and filters the company's standing, not only its account status.
        PlatformTenantQueries tenants = new(check);
        PlatformTenantListItem standing = Assert.Single((await tenants.ListAsync(new PlatformTenantListFilter(tenant.TenantCode, null, null, null,
            PlatformTenantStanding.BlockedForNonPayment), PagedRequest.Create(1, 25), CancellationToken.None)).Items);
        Assert.Equal(PlatformTenantStanding.BlockedForNonPayment, standing.Standing);
        Assert.Empty((await tenants.ListAsync(new PlatformTenantListFilter(tenant.TenantCode, null, null, null, PlatformTenantStanding.Active), PagedRequest.Create(1, 25),
            CancellationToken.None)).Items);
        PlatformTenantDetail detail = (await tenants.GetAsync(tenant.Id, CancellationToken.None))!;
        Assert.Equal((PlatformTenantStanding.BlockedForNonPayment, subscription.BlockedUtc), (detail.Standing, detail.StandingSinceUtc));

        // Owner, 2026-11-27: what the company owes, for the payment rule on its data.
        PlatformTenantDebt debt = await new PlatformTenantDebtQueries(check).ForTenantAsync(tenant.Id, Later, CancellationToken.None);
        Assert.Equal((new PlatformMoneyItem("USD", 99m), new PlatformMoneyItem("USD", 99m)), (Assert.Single(debt.Owed), Assert.Single(debt.Overdue)));
        Assert.Empty((await new PlatformTenantDebtQueries(check).ForTenantAsync(tenant.Id, invoice.DueUtc.AddDays(-1), CancellationToken.None)).Overdue);
        Assert.Equal(PlatformSubscriptionStatus.BlockedForNonPayment, row.SubscriptionStatus);
        Assert.Equal(new PlatformMoneyItem("USD", 99m), Assert.Single(row.Overdue));
        Assert.Equal(new[] { PlatformCollectionEventCodes.Blocked, PlatformCollectionEventCodes.FinalWarning, PlatformCollectionEventCodes.Opened },
            (await queries.ListEventsAsync(collection.Id, CancellationToken.None)).Select(item => item.EventCode));
        Assert.Single(await queries.ListOverdueInvoicesAsync(tenant.Id, Later, CancellationToken.None));

        PlatformCollectionsDashboard dashboard = await queries.GetDashboardAsync(Later, 60, CancellationToken.None);
        Assert.True(dashboard.Blocked >= 1);
        Assert.True(dashboard.OpenByStage[PlatformCollectionStage.Blocked] >= 1);
        Assert.Contains(dashboard.Overdue, item => item.CurrencyCode == "USD" && item.Amount >= 99m);
        Assert.Contains(dashboard.Ageing, item => item.Bucket == 1 && item.CurrencyCode == "USD");
    }

    [SqlServerFact]
    public async Task SecondOpenCase_AndASecondRetryForTheSameDay_FailToSave_FromAnotherHost()
    {
        (PlatformTenant tenant, PlatformSubscription subscription, PlatformInvoice invoice) = NewOverdue();
        PlatformCollectionCase first = PlatformCollectionCase.Open(tenant.Id, subscription.Id, invoice.DueUtc, Now.AddDays(1)).Case;

        await using (PlatformDbContext context = _database.NewContext())
        {
            context.Tenants.Add(tenant);
            context.Plans.AddRange(_plans);
            context.Subscriptions.Add(subscription);
            context.Invoices.Add(invoice);
            context.CollectionCases.Add(first);
            context.CollectionCaseEvents.Add(first.RecordRetry(invoice.Id, invoice.Number, 3, Now.AddDays(3)));
            await context.SaveChangesAsync();
        }

        await using (PlatformDbContext other = _database.NewContext())
        {
            other.CollectionCases.Add(PlatformCollectionCase.Open(tenant.Id, subscription.Id, invoice.DueUtc, Now.AddDays(1)).Case);
            Assert.False(await new PlatformUnitOfWork(other).SaveChangesAsync(CancellationToken.None));
        }

        await using PlatformDbContext third = _database.NewContext();
        PlatformCollectionCase loaded = (await new PlatformCollectionsRepository(third).GetOpenCaseAsync(tenant.Id, CancellationToken.None))!;
        Assert.True(await new PlatformCollectionsRepository(third).RetryRecordedAsync(PlatformCollectionCase.RetryKeyFor(invoice.Id, 3), CancellationToken.None));
        third.CollectionCaseEvents.Add(loaded.RecordRetry(invoice.Id, invoice.Number, 3, Now.AddDays(3)));
        Assert.False(await new PlatformUnitOfWork(third).SaveChangesAsync(CancellationToken.None));
    }

    // Owner, 2026-11-27: the deletion schedule finds a closed company once, an ended subscription only after the cutoff, and a deletion round-trips.
    [SqlServerFact]
    public async Task DeletionQueries_FindClosedCompanies_AndEndedSubscriptions()
    {
        (PlatformTenant tenant, PlatformSubscription subscription, PlatformInvoice invoice) = NewOverdue();
        tenant.Activate(Guid.NewGuid(), Now);
        subscription.EndNow("Closing", Guid.NewGuid(), Now.AddDays(2));

        await using (PlatformDbContext context = _database.NewContext())
        {
            context.Tenants.Add(tenant);
            context.Plans.AddRange(_plans);
            context.Subscriptions.Add(subscription);
            context.Invoices.Add(invoice);
            await context.SaveChangesAsync();
        }

        await using (PlatformDbContext check = _database.NewContext())
        {
            PlatformTenantDeletionRepository deletions = new(check);
            Assert.DoesNotContain(tenant.Id, await deletions.ListSubscriptionEndedAsync(Now.AddDays(1), 1000, CancellationToken.None));
            Assert.Contains(tenant.Id, await deletions.ListSubscriptionEndedAsync(Now.AddDays(40), 1000, CancellationToken.None));

            PlatformTenant loaded = (await new PlatformTenantRepository(check).GetAsync(tenant.Id, CancellationToken.None))!;
            loaded.CloseAfterSubscriptionEnded("Subscription ended", Now.AddDays(40));
            await check.SaveChangesAsync();
            Assert.Contains(tenant.Id, await deletions.ListClosedWithoutDeletionAsync(1000, CancellationToken.None));

            Vixly.Platform.Domain.CompanyData.PlatformTenantDeletion deletion = Vixly.Platform.Domain.CompanyData.PlatformTenantDeletion.Schedule(tenant.Id, Now.AddDays(40),
                Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.Create(Now), Now.AddDays(40));
            deletions.Add(deletion);
            Assert.True(await new PlatformUnitOfWork(check).SaveChangesAsync(CancellationToken.None));
            Assert.DoesNotContain(tenant.Id, await deletions.ListClosedWithoutDeletionAsync(1000, CancellationToken.None));
            Assert.Contains(deletion.Id, await deletions.ListOpenIdsAsync(1000, CancellationToken.None));
        }

        await using PlatformDbContext again = _database.NewContext();
        Vixly.Platform.Domain.CompanyData.PlatformTenantDeletion read = (await new PlatformTenantDeletionRepository(again).GetOpenAsync(tenant.Id, CancellationToken.None))!;
        Assert.Equal((Vixly.Platform.Domain.CompanyData.PlatformTenantDeletionStatus.Scheduled, Now.AddDays(130)), (read.Status, read.DueUtc));
    }

    private (PlatformTenant Tenant, PlatformSubscription Subscription, PlatformInvoice Invoice) NewOverdue()
    {
        Guid actor = _database.ActorUserId == Guid.Empty ? Guid.NewGuid() : _database.ActorUserId;
        PlatformTenant tenant = PlatformTenant.CreateByStaff(
            "TEN-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
            "col-" + Guid.NewGuid().ToString("N")[..8],
            PlatformCompanyDetails.Create("Atlas Freight LLC", "Atlas " + Guid.NewGuid().ToString("N")[..4], EmailAddress.Create("office@atlas.example"), PhoneNumber.Create("+1 305 555 0199"),
                PlatformPostalAddress.Create("1 Dock Road", null, "Miami", "FL", "33101", "US")),
            PlatformTenantContactDetails.Create(PlatformTenantContactRole.Owner, "Ada Byron", EmailAddress.Create("owner@atlas.example"), null),
            LanguageCode.En,
            "America/New_York",
            actor,
            Now).Tenant;
        PlatformPlan plan = PlatformPlan.Create("C" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(), "Growth", null, "USD", actor, Now);
        plan.EditDraft(PlatformPlanVersionTerms.Create("USD", 10m, 100m, 0m, 2, null, 10, 2, Array.Empty<PlatformPlanFeature>()), Now);
        plan.PublishDraft(actor, Now);
        PlatformSubscription subscription = PlatformSubscription.Start(tenant.Id, plan, PlatformSubscriptionTerm.Monthly, 3, 10, false, null, Now).Subscription;
        subscription.RecordOfflinePayment("Wire", actor, Now);
        PlatformInvoice invoice = PlatformInvoice.Issue(tenant.Id, subscription.Id, PlatformInvoiceKind.Renewal, "INV-C-" + Guid.NewGuid().ToString("N")[..10], "test:" + Guid.NewGuid().ToString("N"), "USD", LanguageCode.En,
            PlatformInvoiceParty.Create("Atlas Freight LLC", "1 Dock Road", null, "billing@atlas.example"), 0, Now, Now.AddMonths(1),
            new[] { new PlatformInvoiceLineInput(PlatformInvoiceLineKind.PlanPeriod, "ui.invoice_line.charge", new Dictionary<string, string>(StringComparer.Ordinal), 1m, 99m, 0m, null) },
            Now).Invoice;

        _plans.Add(plan);
        return (tenant, subscription, invoice);
    }

    private readonly List<PlatformPlan> _plans = new();
}
