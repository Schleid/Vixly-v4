using Vixly.Operations.Application.Usage;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Identity;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Operations.Infrastructure.Persistence.Repositories;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Infrastructure.Tests;

// =========================================================
// FILE: OperationsUsageCounterDatabaseTests.cs
//
// PURPOSE:
// The daily counts sent to Control count the right people, as they stood at the day's end, and only the company in scope (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Staff, open invitations, active staff, agents; customers, portal customers, new customers
// - Another company's people are never counted; customers are left out when they are not counted
//
// IMPORTANT NOTES:
// - Dated in 2021 with new companies, so no other test's rows are counted
// =========================================================
public sealed class OperationsUsageCounterDatabaseTests : IClassFixture<OperationsDatabaseFixture>
{
    private static readonly DateOnly Day = new(2021, 3, 10);

    private static readonly DateTimeOffset Start = new(2021, 3, 10, 0, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset End = Start.AddDays(1);

    private readonly OperationsDatabaseFixture _database;

    public OperationsUsageCounterDatabaseTests(OperationsDatabaseFixture database)
    {
        _database = database;
    }

    [SqlServerFact]
    public async Task CountsTheDayOfTheCompanyInScope()
    {
        Guid tenant = Guid.NewGuid();
        Guid other = Guid.NewGuid();
        DateTimeOffset early = new(2021, 1, 1, 0, 0, 0, TimeSpan.Zero);

        OperationsUser owner = Staff(tenant, early, accepted: early.AddDays(1), owner: true);
        owner.RecordSuccessfulSignIn(Start.AddDays(-5));
        OperationsUser invited = OperationsUser.InviteStaff(tenant, "Open Invite", Email(), LanguageCode.En, Start.AddDays(-9));
        OperationsUser agent = Staff(tenant, early, accepted: early.AddDays(1));
        agent.MakeOutside(OperationsOutsideHours.Create(null, 127, null, null), new DateOnly(2021, 1, 2), early.AddDays(1));
        OperationsUser suspendedLater = Staff(tenant, early, accepted: early.AddDays(1));
        suspendedLater.ChangeStatus(OperationsUserAccountStatus.Suspended, "Leave", End.AddDays(2));
        OperationsUser deactivated = Staff(tenant, early, accepted: early.AddDays(1));
        deactivated.ChangeStatus(OperationsUserAccountStatus.Deactivated, "Left", Start.AddDays(-5));
        OperationsUser otherOwner = Staff(other, early, accepted: early.AddDays(1), owner: true);

        OperationsCustomer counter = OperationsCustomer.EnteredByStaff(tenant, "Ana", "Pierre", null, Email(), "+50937120000", LanguageCode.En, "CU" + Code(), early);
        OperationsCustomer portal = OperationsCustomer.SignUp(tenant, "Ben", "Joseph", null, Email(), "+50937120001", LanguageCode.En, Hash(), Start.AddHours(10));
        OperationsCustomer closed = OperationsCustomer.EnteredByStaff(tenant, "Cleo", "Paul", null, Email(), "+50937120002", LanguageCode.En, "CU" + Code(), early);
        closed.ChangeStatus(OperationsCustomerStatus.Closed, "Asked", Start.AddDays(-3));
        OperationsCustomer anonymised = OperationsCustomer.EnteredByStaff(tenant, "Dan", "Louis", null, Email(), "+50937120003", LanguageCode.En, "CU" + Code(), early);
        anonymised.Anonymise(Start.AddDays(-2));
        OperationsCustomer tomorrow = OperationsCustomer.EnteredByStaff(tenant, "Eve", "Marc", null, Email(), "+50937120004", LanguageCode.En, "CU" + Code(), End.AddHours(1));
        OperationsCustomer otherCustomer = OperationsCustomer.EnteredByStaff(other, "Fay", "Noel", null, Email(), "+50937120005", LanguageCode.En, "CU" + Code(), early);

        await Save(tenant, context =>
        {
            context.Users.AddRange(owner, invited, agent, suspendedLater, deactivated);
            context.Customers.AddRange(counter, portal, closed, anonymised, tomorrow);
        });
        await Save(other, context =>
        {
            context.Users.Add(otherOwner);
            context.Customers.Add(otherCustomer);
        });

        await using (OperationsDbContext scoped = _database.NewContext(tenant))
        {
            OperationsUsageCounter usage = new(scoped);
            OperationsUsageDayCounts counts = await usage.CountDayAsync(Day, Start, End, countCustomers: true, CancellationToken.None);

            Assert.Equal(new OperationsUsageDayCounts(Day, Staff: 3, Invited: 1, ActiveStaff30: 1, Agents: 1, Customers: 2, PortalCustomers: 1, NewCustomers: 1, Shipments: 0, LastStaffSignInUtc: Start.AddDays(-5)), counts);

            OperationsUsageDayCounts withoutCustomers = await usage.CountDayAsync(Day, Start, End, countCustomers: false, CancellationToken.None);
            Assert.Null(withoutCustomers.Customers);
            Assert.Null(withoutCustomers.PortalCustomers);
            Assert.Null(withoutCustomers.NewCustomers);
            Assert.Equal(3, withoutCustomers.Staff);
        }

        await using OperationsDbContext system = _database.NewSystemContext();
        IReadOnlyList<Guid> tenants = await new OperationsUsageCounter(system).ListTenantsAsync(CancellationToken.None);
        Assert.Contains(tenant, tenants);
        Assert.Contains(other, tenants);
    }

    private static OperationsUser Staff(Guid tenant, DateTimeOffset invitedUtc, DateTimeOffset accepted, bool owner = false)
    {
        OperationsUser user = owner
            ? OperationsUser.InviteOwner(tenant, "Grace Hopper", Email(), LanguageCode.En, invitedUtc)
            : OperationsUser.InviteStaff(tenant, "Ada Lovelace", Email(), LanguageCode.En, invitedUtc);
        user.AcceptInvitation(Hash(), accepted);
        return user;
    }

    private static EmailAddress Email() => EmailAddress.Create(Guid.NewGuid().ToString("N")[..12] + "@usage.example");

    private static string Code() => Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

    private static string Hash() => Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");

    private async Task Save(Guid tenant, Action<OperationsDbContext> change)
    {
        await using OperationsDbContext context = _database.NewContext(tenant);
        change(context);
        await context.SaveChangesAsync();
    }
}
