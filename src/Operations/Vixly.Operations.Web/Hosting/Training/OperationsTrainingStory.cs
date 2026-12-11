using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Charges;
using Vixly.Operations.Application.Shipments;
using Vixly.Operations.Application.UseCases.Billing.DecideOperationsCredit;
using Vixly.Operations.Application.UseCases.Cashier.CloseOperationsCashDrawer;
using Vixly.Operations.Application.UseCases.Charges.SaveOperationsQuote;
using Vixly.Operations.Application.UseCases.Counter.AddOperationsCounterSupply;
using Vixly.Operations.Application.UseCases.Counter.ConfirmOperationsSupplyOrder;
using Vixly.Operations.Application.UseCases.Counter.OpenOperationsCompanyShipment;
using Vixly.Operations.Application.UseCases.Counter.StartOperationsSupplyOrder;
using Vixly.Operations.Application.UseCases.Credit.DecideOperationsCreditCharge;
using Vixly.Operations.Application.UseCases.Credit.OpenOperationsCreditAccount;
using Vixly.Operations.Application.UseCases.Customers.ChangeOperationsCustomerStatus;
using Vixly.Operations.Application.UseCases.Delivery.PlanOperationsDeliveryRoute;
using Vixly.Operations.Application.UseCases.Delivery.RecordOperationsDeliveryStop;
using Vixly.Operations.Application.UseCases.Delivery.StartOperationsDeliveryRoute;
using Vixly.Operations.Application.UseCases.EmployeeDiscounts.SaveOperationsEmployeeDiscounts;
using Vixly.Operations.Application.UseCases.Holds.StartOperationsStockCount;
using Vixly.Operations.Application.UseCases.Payables.DecideOperationsBill;
using Vixly.Operations.Application.UseCases.Payables.PayOperationsBill;
using Vixly.Operations.Application.UseCases.Payables.SaveOperationsBill;
using Vixly.Operations.Application.UseCases.Tickets.AnswerOperationsTicket;
using Vixly.Operations.Application.UseCases.Tickets.CreateMyOperationsTicket;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.EmployeeDiscounts;
using Vixly.Operations.Domain.Payables;
using Vixly.Operations.Domain.Pickup;
using Vixly.Operations.Domain.Tickets;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingStory.cs
//
// PURPOSE:
// Four weeks of Harbour Demo Logistics (owner, 2026-11-06, design section 4): every area of Operations has something to train on.
//
// RESPONSIBILITIES:
// - The people: ten fictional staff, one per job, and 25 fictional customers (three can sign in to the portal)
// - Four weeks of work, day by day: counter, cashier, mailbox packages, bundles, the hub, dispatches, customs, forwarding,
//   pickups, a delivery run, credits, company shipments, an employee discount, supplies, quotes, tickets, bills
// - Leave today's work waiting: packages expected, payments to verify, a dispatch landed, another in the air, parcels to forward
//
// IMPORTANT NOTES:
// - Each day's steps happen on that day (OperationsTrainingClock), so every date, event and report is what the rules would give
// - Fixed phone numbers (555-0100 to 555-0199, reserved for fiction), so the trainer's sheet never changes (T-8)
// - The story is told for trainers in docs/operations/TRAINING-DATA-TRAINER-SHEET.md
// =========================================================
public sealed class OperationsTrainingStory
{
    private const string Clerk = "daniel";

    private const string Cashier = "rose";

    private const string Dock = "kevin";

    private const string Shipping = "sandra";

    private const string Hub = "junior";

    private const string Driver = "wilson";

    // Owner, 2026-12-03: door pickup in Florida has its own driver, so each route has its driver on the same day.
    private const string PickupDriver = "jeanrobert";

    private const string Partner = "rony";

    private const string Finance = "patrick";

    private const string Service = "lucie";

    private const string Manager = "claire";

    private static readonly TimeZoneInfo Florida = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

    private readonly OperationsTrainingSteps _steps;

    private readonly OperationsTrainingSetup _setup;

    private readonly OperationsTrainingLegal _legal;

    private readonly Dictionary<string, (Guid Id, string Code)> _customers = new(StringComparer.Ordinal);

    private readonly List<OperationsTrainingLogin> _logins = new();

    private readonly DateOnly _today;

    private int _shipments;

    public OperationsTrainingStory(OperationsTrainingSteps steps)
    {
        _steps = steps ?? throw new ArgumentNullException(nameof(steps));
        _setup = new OperationsTrainingSetup(steps);
        _legal = new OperationsTrainingLegal(steps);
        _today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(steps.UtcNow, Florida).DateTime);
    }

    public IReadOnlyList<OperationsTrainingLogin> Logins => _logins;

    public int Customers => _customers.Count;

    public int Shipments => _shipments;

    // Owner, 2026-12-10: the progress bar. Each chapter's key (its words are ui.training.chapter.{key}) and its share of a load, in seconds measured on a full run (2026-12-10).
    public static IReadOnlyList<(string Key, double Weight)> Chapters { get; } = new[]
    {
        ("people", 3.5), ("setup", 3.5), ("legal", 1.2), ("customers", 7.4), ("terms", 0.2), ("accounts", 0.8),
        ("week_one", 8.4), ("week_two", 6.4), ("week_three", 2.4), ("this_week", 1.5), ("today", 3.4), ("finishing", 0.3)
    };

    // Called before each chapter: its key, its number (from 1), how many there are, and the share of the story already loaded.
    public Action<string, int, int, double>? Progress { get; init; }

    public async Task RunAsync(CancellationToken ct)
    {
        try
        {
            await Day(28, 9);
            Func<Task>[] work =
            {
                () => PeopleAsync(ct), () => _setup.RunAsync(ct), () => LegalAsync(ct), () => CustomersAsync(ct), () => TermsAcceptedAsync(ct), () => AccountsAsync(ct),
                () => WeekOneAsync(ct), () => WeekTwoAsync(ct), () => WeekThreeAsync(ct), () => ThisWeekAsync(ct), () => TodayAsync(ct),
                () => _setup.RestoreInspectionShareAsync(ct)
            };
            double total = Chapters.Sum(chapter => chapter.Weight);
            double done = 0;

            for (int index = 0; index < work.Length; index++)
            {
                Progress?.Invoke(Chapters[index].Key, index + 1, work.Length, done / total);
                await work[index]();
                done += Chapters[index].Weight;
            }
        }
        finally
        {
            OperationsTrainingClock.Now();
        }
    }

    // =====================================================
    // PEOPLE
    // =====================================================
    private async Task PeopleAsync(CancellationToken ct)
    {
        await _steps.StaffAsync(Manager, "Claire Augustin", null, ct);
        await _steps.StaffAsync(Clerk, "Daniel Joseph", "counter_clerk", ct);
        await _steps.StaffAsync(Cashier, "Rose-Marie Célestin", "cashier", ct);
        await _steps.StaffAsync(Dock, "Kevin Pierre-Louis", "warehouse_worker", ct);
        await _steps.StaffAsync(Shipping, "Sandra Michel", "warehouse_manager", ct);
        await _steps.StaffAsync(Hub, "Junior Baptiste", "warehouse_manager", ct);
        await _steps.StaffAsync(Driver, "Wilson Désir", "driver", ct);
        await _steps.StaffAsync(PickupDriver, "Jean-Robert Saint-Fleur", "driver", ct);
        await _steps.StaffAsync("natacha", "Natacha Louis", "support_agent", ct);
        await _steps.StaffAsync(Finance, "Patrick Noël", "finance", ct);
        await _steps.StaffAsync(Service, "Lucie Remy", "customer_service", ct);
        await _steps.ExtraRoleAsync(Shipping, "Company shipments", new[] { Vixly.Operations.Domain.Access.OperationsPermissions.CompanyShipmentsSend }, ct);

        // Claims (Slice 5B step 2): customer service handles them; the administrator approves above the company's amount.
        await _steps.ExtraRoleAsync(Service, "Claims", new[] { Vixly.Operations.Domain.Access.OperationsPermissions.ClaimsHandle }, ct);
    }

    // Phones 305-555-0101 to 0125: the trainer's sheet names each one (T-8).
    private async Task CustomersAsync(CancellationToken ct)
    {
        (string Key, string First, string Last, string? Company, bool Portal)[] people =
        {
            ("ana", "Ana", "Pierre", null, true), ("lucie.jean", "Lucie", "Jean", null, true), ("marc", "Marc", "Dubois", "Dubois Cartons", true),
            ("jb", "Jean-Baptiste", "Noël", null, false), ("carline", "Carline", "Joseph", null, false), ("frantz", "Frantz", "Étienne", null, false),
            ("guerda", "Guerda", "Laguerre", null, false), ("jacques", "Jacques", "Bellot", null, false), ("marie", "Marie-Ange", "Fils-Aimé", null, false),
            ("ricardo", "Ricardo", "Moïse", null, false), ("sabine", "Sabine", "Toussaint", null, false), ("wesley", "Wesley", "Dorvil", null, false),
            ("yves", "Yves", "Lamothe", null, false), ("nadege", "Nadège", "Charles", null, false), ("emmanuel", "Emmanuel", "Paul", null, false),
            ("farah", "Farah", "Desrosiers", null, false), ("louis", "Louis", "Antoine", null, false), ("stephanie", "Stéphanie", "Jean-Louis", null, false),
            ("harold", "Harold", "Simon", "Simon Hardware", false), ("claudette", "Claudette", "Rémy", null, false), ("pierre", "Pierre-Richard", "Gédéon", null, false),
            ("tony", "Tony", "Valcin", null, false), ("jessica", "Jessica", "Saintil", null, false), ("mackenson", "Mackenson", "Fleury", null, false),
            ("daniel.own", "Daniel", "Joseph", null, false)
        };

        for (int index = 0; index < people.Length; index++)
        {
            (string key, string first, string last, string? company, bool portal) = people[index];
            await Day(27 - (index / 3), 10 + (index % 3));
            string? password = portal ? Password() : null;
            _customers[key] = await _steps.CustomerAsync(first, last, company, key, Phone(index + 1), password, ct);

            if (password is not null)
            {
                _logins.Add(new OperationsTrainingLogin(first + " " + last, key + "@" + OperationsTrainingSteps.Domain, password));
            }
        }
    }

    // Two credit accounts (one stays within its limit, one goes over); a suspended and a banned customer; Daniel's employee discount.
    private async Task AccountsAsync(CancellationToken ct)
    {
        await Day(26, 11);
        await _steps.SteppedUpAsync(Finance, ct);

        // The credit contract (owner, 2026-11-11): the company uploads one first; each customer signs it before anything is charged.
        await _steps.Use<Vixly.Operations.Application.UseCases.Credit.UploadOperationsCreditContract.UploadOperationsCreditContractUseCase>(async useCase =>
        {
            byte[] sample = await _steps.WithAsync(services => Task.FromResult(services.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsLabelRenderer>().RenderCreditTerms(
                new Vixly.Operations.Application.Billing.OperationsCreditTermsSheet("Training", "Sample", null, 0m, 30, "USD", null, null, 1, new DateOnly(2026, 1, 1)))));
            OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Finance),
                new Vixly.Operations.Application.UseCases.Credit.UploadOperationsCreditContract.UploadOperationsCreditContractRequest { FileEn = sample, PortalSlug = _steps.Slug }, ct),
                "credit contract");
        });

        foreach ((string key, decimal limit) in new[] { ("marc", 2500m), ("harold", 50m) })
        {
            await _steps.Use<OpenOperationsCreditAccountUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Finance),
                new OpenOperationsCreditAccountRequest { CustomerId = _customers[key].Id, Limit = limit, TermsDays = 30, PortalSlug = _steps.Slug }, ct), "credit account " + key));
            await _steps.WithAsync(async services =>
            {
                Vixly.Operations.Application.Billing.OperationsCreditContracts contracts = services.GetRequiredService<Vixly.Operations.Application.Billing.OperationsCreditContracts>();
                Vixly.Operations.Domain.Billing.OperationsCreditAccount account = (await services.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsCreditRepository>()
                    .FindByCustomerAsync(_customers[key].Id, ct))!;
                Vixly.Operations.Domain.Customers.OperationsCustomer customer = (await services.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsCustomerRepository>()
                    .GetAsync(_customers[key].Id, ct))!;
                await contracts.SignAsync(customer.TenantId, account, customer, (await contracts.LatestAsync(ct))!, true, customer.FullName, null, "Training",
                    services.GetRequiredService<TimeProvider>().GetUtcNow(), ct);
                OperationsTrainingSteps.Ok(await services.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsUnitOfWork>().SaveChangesAsync(ct), null, "credit signature " + key);
                return true;
            });
        }

        await StatusAsync("pierre", OperationsCustomerStatus.Suspended, "Unpaid balance from last year: suspended until it is settled.", ct);
        await StatusAsync("tony", OperationsCustomerStatus.Banned, "Tried to ship a prohibited item twice, against the terms of service.", ct);
        await _setup.Discount(new SaveOperationsEmployeeDiscountsRequest
        {
            Change = OperationsEmployeeDiscountChange.Give, UserId = _steps.Person(Clerk), CustomerCode = _customers["daniel.own"].Code, LevelId = _setup.Levels["Staff"]
        }, "employee discount", ct);
    }

    private Task StatusAsync(string key, OperationsCustomerStatus status, string reason, CancellationToken ct) =>
        _steps.Use<ChangeOperationsCustomerStatusUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new ChangeOperationsCustomerStatusRequest
        {
            CustomerId = _customers[key].Id, Status = status, Reason = reason, PortalSlug = _steps.Slug
        }, ct), "status " + key));

    // Owner, 2026-12-03: the documents the company publishes, read by its staff and partner before anything else.
    private async Task LegalAsync(CancellationToken ct)
    {
        await _steps.PartnerAgentAsync(Partner, "Rony Jean-Louis", _setup.Jer, ct);
        await ClaimSettingsAsync(ct);
        await _legal.SetUpAsync(ct);
        await _legal.StaffReadAsync(new[] { Manager, Clerk, Cashier, Dock, Shipping, Hub, Driver, PickupDriver, "natacha", Finance, Service }, new[] { "natacha", Partner }, ct);
    }

    // The terms need acceptance: the three portal customers accept them online.
    private async Task TermsAcceptedAsync(CancellationToken ct)
    {
        await Day(19, 15);
        List<string> sessions = new();

        foreach (string key in new[] { "ana", "lucie.jean", "marc" })
        {
            sessions.Add(await _steps.SessionAsync(_customers[key].Id, ct));
        }

        await _legal.AcceptancesAsync(sessions, ct);
    }

    // =====================================================
    // WEEK ONE: the first hub bundle, end to end
    // =====================================================
    private async Task WeekOneAsync(CancellationToken ct)
    {
        await Day(24, 9);
        await _steps.DrawerAsync(Cashier, _setup.Fll, 150m, ct);
        Shipped a1 = await ShipAsync("carline", _setup.Cay, Pay.Cash, ct, ("Clothes and shoes", 12m, 140m), ("Rice and beans", 18m, 60m));
        Shipped a2 = await ShipAsync("frantz", _setup.Jer, Pay.Cash, ct, ("Small appliance: blender", 7m, 85m));
        Shipped a3 = await ShipAsync("guerda", _setup.Mir, Pay.Card, ct, home: true, parcels: new[] { ("School supplies", 9m, 70m) });
        Shipped a4 = await ShipAsync("marc", _setup.Cay, Pay.OnAccount("marc"), ct, ("Corrugated cartons", 22m, 180m));
        await Day(24, 17);
        await CloseDrawerAsync(_setup.Fll, ct);

        await Day(23, 9);
        await _steps.DrawerAsync(Cashier, _setup.Fll, 150m, ct);
        Shipped a5 = await ShipAsync("marie", _setup.Jer, Pay.Cash, ct, ("Clothes", 6m, 90m));
        Shipped a6 = await ShipAsync("ricardo", _setup.Cay, Pay.Cash, ct, insured: true, parcels: new[] { ("Laptop", 6m, 650m) });
        Shipped a7 = await ShipAsync("sabine", _setup.Mir, Pay.Cash, ct, ("Shoes", 5m, 120m));

        // Owner, 2026-12-03: two more for home delivery at Miragoâne. Jacques pays the driver (collect); Wesley's is never found at home.
        Shipped a8 = await ShipAsync("jacques", _setup.Mir, Pay.Collect, ct, home: true, parcels: new[] { ("Books and school bags", 11m, 95m) });
        Shipped a9 = await ShipAsync("wesley", _setup.Mir, Pay.Cash, ct, home: true, parcels: new[] { ("Bicycle parts", 8m, 110m) });
        Shipped[] regularsA = await RegularsAsync(4, ct);
        await Day(23, 17);
        await CloseDrawerAsync(_setup.Fll, ct);

        // Day 22: the bundles. Jérémie and Miragoâne each get their own, closed and carried inside the Les Cayes hub bundle with the Les Cayes parcels.
        await Day(22, 10);
        Guid jer = await TownBundleAsync(_setup.Jer, ct, a2, a5);
        Guid mir = await TownBundleAsync(_setup.Mir, ct, a3, a7, a8, a9);
        Guid hub = await _steps.BundleAsync(Shipping, _setup.Fll, _setup.Cay, true, ct);
        await IntoAsync(hub, ct, new[] { a1, a4, a6 }.Concat(regularsA).ToArray());
        await _steps.IntoBundleAsync(Dock, hub, await _steps.BundleNumberAsync(jer, ct), ct);
        await _steps.IntoBundleAsync(Dock, hub, await _steps.BundleNumberAsync(mir, ct), ct);
        await _steps.CloseBundleAsync(Dock, hub, 95m, ct);

        // Day 21: the flight; it lands the same evening. Day 20: the hub scans it, customs clears it, the towns' bundles go on by truck.
        await Day(21, 8);
        (Guid dispatch, Guid leg) = await _steps.DispatchAsync(Shipping, _setup.Fll, _setup.Cay, _setup.Carriers["Caribbean Air Cargo"], "811-55120344", new[] { hub }, ct);
        await _steps.DepartAsync(Shipping, dispatch, leg, ct);
        await Day(21, 18);
        await _steps.LandAsync(Shipping, dispatch, leg, ct);
        await Day(20, 9);
        await ArriveAsync(dispatch, _setup.Cay, ct, new[] { hub, jer, mir }, new[] { a1, a4, a6 }.Concat(regularsA).ToArray());
        await _steps.CustomsAsync(Hub, dispatch, _setup.Cay, "in_customs", null, ct);
        await Day(20, 15);
        await _steps.CustomsAsync(Hub, dispatch, _setup.Cay, "cleared", null, ct);
        await Day(19, 8);
        await OnwardAsync(_setup.Jer, jer, ct, a2, a5);
        await OnwardAsync(_setup.Mir, mir, ct, a3, a7, a8, a9);

        // Picked up over the next days; Guerda's goes out on the Miragoâne delivery run.
        await Day(18, 10);
        await _steps.ReleaseAsync(Hub, a1.Id, _setup.Cay, OperationsPickupCollector.Recipient, ct);
        await _steps.ReleaseAsync(Hub, a6.Id, _setup.Cay, OperationsPickupCollector.Recipient, ct);

        foreach (Shipped regular in regularsA)
        {
            await _steps.ReleaseAsync(Hub, regular.Id, _setup.Cay, OperationsPickupCollector.Recipient, ct);
        }
        await _steps.ReleaseAsync(Hub, a2.Id, _setup.Jer, OperationsPickupCollector.Recipient, ct);
        // Marc cannot go himself: on the portal he names who collects his cartons.
        await Day(17, 8);
        string marc = await _steps.SessionAsync(_customers["marc"].Id, ct);
        await _steps.Use<Vixly.Operations.Application.UseCases.Pickup.ChangeMyOperationsCollector.ChangeMyOperationsCollectorUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(Vixly.Operations.Application.Security.OperationsAuthorizationContext.ForTenant(_steps.Tenant),
                new Vixly.Operations.Application.UseCases.Pickup.ChangeMyOperationsCollector.ChangeMyOperationsCollectorRequest
                {
                    SessionToken = marc, ShipmentId = a4.Id, Name = "Roberto Dubois", Phone = "+17865550150"
                }, ct), "named collector"));
        await Day(17, 11);
        await _steps.ReleaseAsync(Hub, a4.Id, _setup.Cay, OperationsPickupCollector.Named, ct);
        await _steps.ReleaseAsync(Hub, a5.Id, _setup.Jer, OperationsPickupCollector.Recipient, ct);
        await _steps.ReleaseAsync(Hub, a7.Id, _setup.Mir, OperationsPickupCollector.Recipient, ct);
        // Two runs at Miragoâne, each settled: the cash Jacques paid the driver is paid in at the cashier first.
        // Wesley is out both times: after the company's two tries his parcel waits at the pickup counter.
        await Day(17, 9);
        Guid first = await DeliveryRunAsync(Driver, _setup.Mir, new[] { a3, a8, a9 }, delivered: 2, failed: 1, ct);
        await SettleAsync(first, _setup.Mir, new[] { a8 }, ct);
        await Day(16, 9);
        Guid second = await DeliveryRunAsync(Driver, _setup.Mir, new[] { a9 }, delivered: 0, failed: 1, ct);
        await SettleAsync(second, _setup.Mir, Array.Empty<Shipped>(), ct);

        // The carrier's bill for the flight, approved and paid; the month's rent.
        await Day(16, 10);
        Guid bill = await BillAsync(OperationsBillParty.Carrier, _setup.Carriers["Caribbean Air Cargo"], "CAC-INV-20841", OperationsBillCategory.Freight, 312.40m, ct);
        await DecideBillAsync(bill, ct);
        await PayBillAsync(bill, 312.40m, ct);
        Guid rent = await BillAsync(OperationsBillParty.Vendor, _setup.Vendors["Broward Commercial Properties"], "RENT-" + _today.AddDays(-16).ToString("yyyyMM"),
            OperationsBillCategory.Rent, 3800m, ct);
        await DecideBillAsync(rent, ct);
        await PayBillAsync(rent, 3800m, ct);
    }

    // =====================================================
    // WEEK TWO: mailbox packages, collect, credits, company use, Daniel's own shipment
    // =====================================================
    private async Task WeekTwoAsync(CancellationToken ct)
    {
        // Ana, Lucie and Marc announce online purchases to their mailbox in Fort Lauderdale and put them in shipments on the portal.
        await Day(17, 20);
        string ana = await _steps.SessionAsync(_customers["ana"].Id, ct);
        Guid shoes = await _steps.PreAlertAsync(ana, _setup.Fll, "Amazon", "TBA301884422190", "Amazon", "Running shoes", 89.90m, _today.AddDays(-15), ct);
        Guid dresses = await _steps.PreAlertAsync(ana, _setup.Fll, "UPS", "1Z999AA10123456701", "Shein", "Three summer dresses", 64.50m, _today.AddDays(-15), ct);
        Guid anaShipment = await _steps.PortalShipmentAsync(ana, _setup.Fll, Pickup("Ana Pierre", 1, _setup.Cay), new[] { shoes, dresses }, ct);
        string lucie = await _steps.SessionAsync(_customers["lucie.jean"].Id, ct);
        Guid sheets = await _steps.PreAlertAsync(lucie, _setup.Fll, "USPS", "9400111899223344556677", "Target", "Bed sheets", 45m, _today.AddDays(-14), ct);
        Guid lucieShipment = await _steps.PortalShipmentAsync(lucie, _setup.Fll, Pickup("Lucie Jean", 2, _setup.Jer), new[] { sheets }, ct);

        await Day(15, 9);
        await _steps.DrawerAsync(Cashier, _setup.Fll, 150m, ct);
        (Guid amazon, Dictionary<string, Guid> fromAmazon) = await _steps.DockAsync(Dock, _setup.Fll, "Amazon", new[] { "TBA301884422190" }, ct);
        (Guid ups, Dictionary<string, Guid> fromUps) = await _steps.DockAsync(Dock, _setup.Fll, "UPS", new[] { "1Z999AA10123456701" }, ct);
        (Guid usps, Dictionary<string, Guid> fromUsps) = await _steps.DockAsync(Dock, _setup.Fll, "USPS", new[] { "9400111899223344556677", "9400111899223300998877" }, ct);
        await _steps.CheckAsync(Dock, fromAmazon["TBA301884422190"], "intact", 4.2m, 14m, 10m, 6m, ct);
        await _steps.CheckAsync(Dock, fromUps["1Z999AA10123456701"], "intact", 2.6m, 12m, 9m, 4m, ct);
        await _steps.CheckAsync(Dock, fromUsps["9400111899223344556677"], "intact", 3.1m, 15m, 12m, 3m, ct);

        // Nobody announced this one and the label shows no code: it waits on the undeclared shelf and now owes storage.
        await _steps.CheckAsync(Dock, fromUsps["9400111899223300998877"], "intact", 5.4m, 16m, 12m, 8m, ct);
        await _steps.ShelveAsync(Dock, fromUsps["9400111899223300998877"], _setup.Shelves["U-01"], ct);

        foreach (Guid delivery in new[] { amazon, ups, usps })
        {
            await _steps.CloseDockAsync(Dock, delivery, ct);
        }

        Shipped anaBox = await PortalShippedAsync(anaShipment, ct);
        Shipped lucieBox = await PortalShippedAsync(lucieShipment, ct);
        await PayInvoiceAsync(anaBox, Pay.Cash, ct);
        await PayInvoiceAsync(lucieBox, Pay.Cash, ct);

        // Counter: a collect shipment (paid at Jérémie), Daniel's own shipment served by Sandra, a supply order.
        Shipped collect = await ShipAsync("yves", _setup.Jer, Pay.Collect, ct, ("Spare parts", 15m, 210m));
        Shipped own = await ShipAsync("daniel.own", _setup.Cay, Pay.Cash, ct, clerk: Shipping, parcels: new[] { ("Gifts for the family", 11m, 150m) });
        Shipped b3 = await ShipAsync("nadege", _setup.Cay, Pay.Cash, ct, ("Clothes", 8m, 110m));
        Shipped b4 = await ShipAsync("emmanuel", _setup.Mir, Pay.Cash, ct, home: true, parcels: new[] { ("Television 32 in", 21m, 240m) });
        Shipped b5 = await ShipAsync("farah", _setup.Mir, Pay.Cash, ct, home: true, parcels: new[] { ("Kitchen things", 13m, 95m) });
        Shipped b6 = await ShipAsync("guerda", _setup.Mir, Pay.Cash, ct, home: true, parcels: new[] { ("Mattress topper", 10m, 80m) });
        Shipped b7 = await ShipAsync("ricardo", _setup.Mir, Pay.Cash, ct, home: true, parcels: new[] { ("Ceiling fan", 9m, 85m) });
        Shipped[] regularsB = await RegularsAsync(5, ct);
        await SupplyOrderAsync("louis", ct);
        await Day(15, 17);
        await CloseDrawerAsync(_setup.Fll, ct);

        // Day 14: a company shipment cleared (a printer for the Les Cayes office), and a credit note approved for Nadège (overcharged packaging).
        await Day(14, 10);
        Shipped printer = await CompanyShipmentAsync("Office printer for Les Cayes", 18m, 260m, ct);
        await _steps.CompanyUseAsync(Shipping, printer.Id, "Printer for the Les Cayes office.", ct);
        await DecideLatestAsync(Manager, true, ct);
        Guid nadege = await _steps.CreditAsync(Cashier, b3.Invoice, false, "Charged for a box she brought herself.", ct, 5m);
        await _steps.DecideCreditAsync(Manager, nadege, true, ct);

        // Owner, 2026-12-03: the Zelle wording changed this day; payments before and after show their own version.
        await Day(14, 16);
        await _legal.NewZelleTermsAsync(ct);

        // Day 13: the second hub bundle and flight.
        await Day(13, 10);
        Guid jer = await TownBundleAsync(_setup.Jer, ct, lucieBox, collect);
        Guid mir = await TownBundleAsync(_setup.Mir, ct, b4, b5, b6, b7);
        Guid hub = await _steps.BundleAsync(Shipping, _setup.Fll, _setup.Cay, true, ct);
        await IntoAsync(hub, ct, new[] { anaBox, own, b3, printer }.Concat(regularsB).ToArray());
        await _steps.IntoBundleAsync(Dock, hub, await _steps.BundleNumberAsync(jer, ct), ct);
        await _steps.IntoBundleAsync(Dock, hub, await _steps.BundleNumberAsync(mir, ct), ct);
        await _steps.CloseBundleAsync(Dock, hub, 104m, ct);
        await Day(13, 16);
        (Guid dispatch, Guid leg) = await _steps.DispatchAsync(Shipping, _setup.Fll, _setup.Cay, _setup.Carriers["Sunline Air Freight"], "922-30118562", new[] { hub }, ct);
        await _steps.DepartAsync(Shipping, dispatch, leg, ct);

        // The flight left late because of the weather: a public event customers see on Lucie's shipment.
        await Day(13, 19);
        await EventAsync(Hub, lucieBox.Id, Vixly.Operations.Domain.Events.OperationsEventKind.Delay, "weather", "Flight delayed by weather: it lands tomorrow morning.", null, ct);
        await Day(12, 7);
        await _steps.LandAsync(Shipping, dispatch, leg, ct);
        await Day(12, 9);
        await ArriveAsync(dispatch, _setup.Cay, ct, new[] { hub, jer, mir }, new[] { anaBox, own, b3, printer }.Concat(regularsB).ToArray());
        await _steps.CustomsAsync(Hub, dispatch, _setup.Cay, "in_customs", null, ct);
        await Day(12, 14);
        await _steps.CustomsAsync(Hub, dispatch, _setup.Cay, "cleared", null, ct);
        await Day(11, 8);
        await OnwardAsync(_setup.Jer, jer, ct, lucieBox, collect);
        await OnwardAsync(_setup.Mir, mir, ct, b4, b5, b6, b7);

        // A run planned for the afternoon is cancelled: the truck went in for repair (the parcels wait for the next run).
        await Day(11, 13);
        Guid cancelled = await PlanRunAsync(Driver, _setup.Mir, _steps.Today, new[] { b4 }, Array.Empty<Guid>(), ct);
        await _steps.Use<Vixly.Operations.Application.UseCases.Delivery.CancelOperationsDeliveryRoute.CancelOperationsDeliveryRouteUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Hub), new Vixly.Operations.Application.UseCases.Delivery.CancelOperationsDeliveryRoute.CancelOperationsDeliveryRouteRequest { RouteId = cancelled, Reason = "Truck in for repair: moved to the next run." }, ct), "cancel route"));

        // Door pickup (owner, 2026-12-03): two booked for tomorrow; Stéphanie's is picked up and paid at the door, Claudette's goods were not ready.
        await Day(11, 15);
        Shipped stephaniePickup = await OpenForPickupAsync("stephanie", 2, ct);
        Shipped claudettePickup = await OpenForPickupAsync("claudette", 1, ct);
        Guid stephanieRequest = await BookPickupAsync("stephanie", stephaniePickup, _today.AddDays(-10), 2, "Household goods", "14 Palm Street", "Hollywood", "33020", ct);
        Guid claudetteRequest = await BookPickupAsync("claudette", claudettePickup, _today.AddDays(-10), 1, "Barrel", "220 NW 7th Ave", "Miami", "33136", ct);
        await Day(10, 9);
        Guid pickups = await PlanRunAsync(PickupDriver, _setup.Fll, _steps.Today, Array.Empty<Shipped>(), new[] { stephanieRequest, claudetteRequest }, ct);
        await StartRunAsync(PickupDriver, pickups, ct);
        await PickupStopAsync(pickups, stephanieRequest, true, false, "Stéphanie Jean-Louis", 2, null, ct);
        await PickupStopAsync(pickups, claudetteRequest, false, false, null, 0, "not_ready", ct);

        // Some collected; Ana's and the collect shipment still wait (storage at the destination after seven free days).
        await Day(10, 11);
        await _steps.ReleaseAsync(Hub, own.Id, _setup.Cay, OperationsPickupCollector.Recipient, ct);
        await _steps.ReleaseAsync(Hub, printer.Id, _setup.Cay, OperationsPickupCollector.Recipient, ct);

        // Three of the regulars collected; two still wait at Les Cayes (pickup counter).
        foreach (Shipped regular in regularsB.Take(3))
        {
            await _steps.ReleaseAsync(Hub, regular.Id, _setup.Cay, OperationsPickupCollector.Recipient, ct);
        }
        await _steps.ReleaseAsync(Hub, lucieBox.Id, _setup.Jer, OperationsPickupCollector.Recipient, ct);
        Guid second = await BillAsync(OperationsBillParty.Carrier, _setup.Carriers["Sunline Air Freight"], "SAF-77310", OperationsBillCategory.Freight, 287.15m, ct);
        await DecideBillAsync(second, ct);

        // Back at Fort Lauderdale: the pickup fee is paid in, the round settled, Stéphanie's goods received and her shipment completed at the counter.
        await Day(10, 16);
        await _steps.DrawerAsync(Cashier, _setup.Fll, 150m, ct);
        await PayPickupFeesAsync(new[] { stephanieRequest }, ct);
        await SettleRouteAsync(pickups, ct);
        await _steps.Use<Vixly.Operations.Application.UseCases.Collections.ReceiveOperationsDoorPickup.ReceiveOperationsDoorPickupUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Manager), new Vixly.Operations.Application.UseCases.Collections.ReceiveOperationsDoorPickup.ReceiveOperationsDoorPickupRequest
            {
                RequestId = stephanieRequest, PortalSlug = _steps.Slug
            }, ct), "receive pickup"));
        await _steps.CounterParcelAsync(Clerk, stephaniePickup.Id, 12m, 18m, 14m, 12m, "Household goods: pots and dishes", 90m, ct);
        await _steps.CounterParcelAsync(Clerk, stephaniePickup.Id, 9m, 16m, 12m, 10m, "Household goods: bedding", 60m, ct);
        Guid stephanieInvoice = await _steps.Query(context => context.Invoices.AsNoTracking()
            .Where(item => item.ShipmentId == stephaniePickup.Id && item.Kind == OperationsInvoiceKind.Shipment).Select(item => item.Id).SingleAsync(ct));
        await PayInvoiceAsync(new Shipped(stephaniePickup.Id, stephanieInvoice, await _steps.ParcelsOfAsync(stephaniePickup.Id, ct)), Pay.Cash, ct);
        await Day(10, 17);
        await CloseDrawerAsync(_setup.Fll, ct);
        _secondWeek = (b4, b5, b6);
        _tomorrow = b7;
    }

    private (Shipped Television, Shipped Kitchen, Shipped Topper) _secondWeek;

    private Shipped? _tomorrow;

    // =====================================================
    // WEEK THREE: customs holds one bundle; parcels wait to be forwarded
    // =====================================================
    private async Task WeekThreeAsync(CancellationToken ct)
    {
        await Day(8, 9);
        await _steps.DrawerAsync(Cashier, _setup.Fll, 150m, ct);
        Shipped c1 = await ShipAsync("stephanie", _setup.Cay, Pay.Cash, ct, ("Clothes and toys", 14m, 160m));
        Shipped c2 = await ShipAsync("claudette", _setup.Jer, Pay.Cash, ct, ("Shoes", 4m, 75m));
        Shipped c3 = await ShipAsync("jessica", _setup.Jer, Pay.Cash, ct, ("Hair products", 6m, 80m));
        Shipped c4 = await ShipAsync("mackenson", _setup.Mir, Pay.Cash, ct, ("Tools", 16m, 190m));
        Shipped c5 = await ShipAsync("harold", _setup.Cay, Pay.OnAccount("harold"), ct, ("Hardware: hinges and locks", 25m, 300m));
        Shipped[] regularsC = await RegularsAsync(5, ct);
        await Day(8, 17);
        await CloseDrawerAsync(_setup.Fll, ct);

        // Harold's account went over its limit: the credit department decides. Patrick approves it this once.
        await Day(7, 9);
        await _steps.SteppedUpAsync(Finance, ct);
        await _steps.Use<DecideOperationsCreditChargeUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Finance),
            new DecideOperationsCreditChargeRequest { InvoiceId = c5.Invoice, Approve = true, Note = "Long-standing customer; one time." }, ct), "over the limit"));

        // The Jérémie parcels ride loose in the hub bundle this time; Miragoâne has its own bundle.
        Guid mir = await TownBundleAsync(_setup.Mir, ct, c4);
        Guid hub = await _steps.BundleAsync(Shipping, _setup.Fll, _setup.Cay, true, ct);
        await IntoAsync(hub, ct, new[] { c1, c2, c3, c5 }.Concat(regularsC).ToArray());
        await _steps.IntoBundleAsync(Dock, hub, await _steps.BundleNumberAsync(mir, ct), ct);
        await _steps.CloseBundleAsync(Dock, hub, 88m, ct);
        (Guid dispatch, Guid leg) = await _steps.DispatchAsync(Shipping, _setup.Fll, _setup.Cay, _setup.Carriers["Caribbean Air Cargo"], "811-55120988", new[] { hub }, ct);
        await Day(6, 8);
        await _steps.DepartAsync(Shipping, dispatch, leg, ct);
        await Day(6, 17);
        await _steps.LandAsync(Shipping, dispatch, leg, ct);

        // Day 5: the hub scans it; customs holds it for a document; on day 4 it is cleared. The Jérémie parcels and the Miragoâne bundle wait (To forward).
        await Day(5, 9);
        await ArriveAsync(dispatch, _setup.Cay, ct, new[] { hub, mir }, new[] { c1, c2, c3, c5 }.Concat(regularsC).ToArray());
        await _steps.CustomsAsync(Hub, dispatch, _setup.Cay, "in_customs", null, ct);
        await _steps.CustomsAsync(Hub, dispatch, _setup.Cay, "held", "Customs asks for the commercial invoice of the hardware.", ct);

        // Events (owner, 2026-12-03): the problem on Harold's shipment, and a note only staff see.
        await EventAsync(Hub, c5.Id, Vixly.Operations.Domain.Events.OperationsEventKind.Exception, "documents_missing", "Held by customs until the commercial invoice arrives.", null, ct);
        await Day(5, 11);
        await EventAsync(Service, c5.Id, Vixly.Operations.Domain.Events.OperationsEventKind.Note, null, null, "Harold called: he emailed the commercial invoice to customs this morning.", ct);
        await Day(4, 15);
        await _steps.CustomsAsync(Hub, dispatch, _setup.Cay, "cleared", null, ct);
        await _steps.ReleaseAsync(Hub, c1.Id, _setup.Cay, OperationsPickupCollector.Recipient, ct);

        foreach (Shipped regular in regularsC.Take(2))
        {
            await _steps.ReleaseAsync(Hub, regular.Id, _setup.Cay, OperationsPickupCollector.Recipient, ct);
        }
        Guid bill = await BillAsync(OperationsBillParty.Carrier, _setup.Carriers["Caribbean Air Cargo"], "CAC-INV-21107", OperationsBillCategory.Freight, 268.90m, ct);
        _ = bill;
    }

    // =====================================================
    // THIS WEEK: a dispatch in the air, credits waiting, a supply sale, Daniel's second shipment reaches the cap
    // =====================================================
    private async Task ThisWeekAsync(CancellationToken ct)
    {
        await Day(3, 9);
        await _steps.DrawerAsync(Cashier, _setup.Fll, 150m, ct);
        Shipped d1 = await ShipAsync("wesley", _setup.Cay, Pay.Cash, ct, ("Clothes", 10m, 120m));
        Shipped d2 = await ShipAsync("frantz", _setup.Jer, Pay.Cash, ct, ("Generator parts", 19m, 260m));
        Shipped own = await ShipAsync("daniel.own", _setup.Cay, Pay.Cash, ct, clerk: Shipping, parcels: new[] { ("Furniture: a wardrobe in pieces", 130m, 420m) });
        Shipped d4 = await ShipAsync("marie", _setup.Cay, Pay.Cash, ct, ("Rice and oil", 30m, 90m));

        // Credit accounts (owner, 2026-12-03): Harold pays part of his statement in cash at the counter.
        await AccountPaymentAsync("harold", new OperationsTenderDraft(OperationsPaymentMethod.Cash, 50m, 50m, null), ct);

        // An event entered on the wrong shipment, then voided with its reason: the timeline keeps both.
        await EventAsync(Hub, d1.Id, Vixly.Operations.Domain.Events.OperationsEventKind.Delay, "carrier_delay", "Waiting for space on the next flight.", null, ct);
        await VoidLatestEventAsync(Hub, d1.Id, "Entered on the wrong shipment.", ct);
        await Day(3, 17);
        await CloseDrawerAsync(_setup.Fll, ct);

        // Day 2: a flight leaves with a Les Cayes bundle; it is still in the air.
        await Day(2, 10);
        Guid inAir = await _steps.BundleAsync(Shipping, _setup.Fll, _setup.Cay, false, ct);
        await IntoAsync(inAir, ct, d1, own);
        await _steps.CloseBundleAsync(Dock, inAir, 41m, ct);
        (Guid flying, Guid flyingLeg) = await _steps.DispatchAsync(Shipping, _setup.Fll, _setup.Cay, _setup.Carriers["Sunline Air Freight"], "922-30119901", new[] { inAir }, ct);

        // Day 1: another bundle flies out and lands this morning; nobody has scanned it at the hub yet.
        await Day(1, 10);
        await _steps.DepartAsync(Shipping, flying, flyingLeg, ct);
        Guid landed = await _steps.BundleAsync(Shipping, _setup.Fll, _setup.Cay, true, ct);
        await IntoAsync(landed, ct, d2, d4);
        await _steps.CloseBundleAsync(Dock, landed, 52m, ct);
        (Guid landing, Guid landingLeg) = await _steps.DispatchAsync(Shipping, _setup.Fll, _setup.Cay, _setup.Carriers["Caribbean Air Cargo"], "811-55121304", new[] { landed }, ct);
        await _steps.DepartAsync(Shipping, landing, landingLeg, ct);

        // A Zelle payment waiting for finance to see it; a credit note and a void waiting for approval; a company shipment waiting.
        await Day(1, 14);
        await _steps.DrawerAsync(Cashier, _setup.Fll, 150m, ct);
        Shipped zelle = await ShipAsync("sabine", _setup.Cay, Pay.Zelle, ct, ("Phone accessories", 3m, 60m));

        // Marc pays toward his statement by Zelle: it waits for finance like any Zelle payment.
        await AccountPaymentAsync("marc", new OperationsTenderDraft(OperationsPaymentMethod.Zelle, 50m, null, "ZL-MARC-" + _today.ToString("MMdd", System.Globalization.CultureInfo.InvariantCulture)), ct);
        Shipped wrong = await ShipAsync("jacques", _setup.Mir, Pay.None, ct, ("Books", 9m, 50m));
        await _steps.CreditAsync(Cashier, d4.Invoice, false, "Weighed with the pallet: charged too much.", ct, 6m);
        await _steps.CreditAsync(Cashier, wrong.Invoice, true, "Entered for the wrong customer; started again.", ct);
        Shipped router = await CompanyShipmentAsync("Wi-Fi router for the Les Cayes hub", 4m, 180m, ct);
        await _steps.CompanyUseAsync(Shipping, router.Id, "Router for the hub office.", ct);
        _ = zelle;
        await Day(1, 17);
        await CloseDrawerAsync(_setup.Fll, ct);
        _landing = (landing, landingLeg);
    }

    private (Guid Dispatch, Guid Leg) _landing;

    // =====================================================
    // TODAY: everything waiting for the trainees
    // =====================================================
    private async Task TodayAsync(CancellationToken ct)
    {
        // Door pickup (owner, 2026-12-03): four booked yesterday for today, one for tomorrow that is on no route yet.
        await Day(1, 18);
        List<(Guid Request, Shipped Shipment)> today = new();

        foreach ((string key, int pieces, string contents, string street, string city, string postal) in new[]
        {
            ("yves", 2, "Car parts", "410 SW 3rd St", "Fort Lauderdale", "33312"), ("mackenson", 1, "Barrel", "98 NE 12th Ave", "Hallandale Beach", "33009"),
            ("emmanuel", 3, "Household goods", "1520 Pembroke Rd", "Hollywood", "33020"), ("farah", 2, "Clothes and shoes", "77 NW 54th St", "Miami", "33127")
        })
        {
            Shipped opened = await OpenForPickupAsync(key, pieces, ct);
            today.Add((await BookPickupAsync(key, opened, _today, pieces, contents, street, city, postal, ct), opened));
        }

        Shipped louis = await OpenForPickupAsync("louis", 1, ct);
        await BookPickupAsync("louis", louis, _today.AddDays(1), 1, "Barrel", "301 SE 1st Ave", "Fort Lauderdale", "33301", ct);

        await Day(0, 7);
        await _steps.LandAsync(Shipping, _landing.Dispatch, _landing.Leg, ct);

        // Miragoâne's run this morning: one delivered, one failed (nobody home), one still to do; the map shows where Wilson has been.
        await Day(0, 8);
        Guid run = await DeliveryRunAsync(Driver, _setup.Mir, new[] { _secondWeek.Television, _secondWeek.Kitchen, _secondWeek.Topper }, delivered: 1, failed: 1, ct);
        await PositionsAsync(Driver, run, 18.4422m, -73.0875m, ct);

        // The Florida pickup round: Yves pays the fee at the door, Mackenson's fee goes on his invoice, Emmanuel is out, Farah is still to do.
        Guid round = await PlanRunAsync(PickupDriver, _setup.Fll, _steps.Today, Array.Empty<Shipped>(), today.Select(item => item.Request).ToList(), ct);
        await StartRunAsync(PickupDriver, round, ct);
        await PositionsAsync(PickupDriver, round, 26.0112m, -80.1495m, ct);
        await PickupStopAsync(round, today[0].Request, true, false, "Yves Lamothe", 2, null, ct);
        await PickupStopAsync(round, today[1].Request, true, true, "Mackenson Fleury", 1, null, ct);
        await PickupStopAsync(round, today[2].Request, false, false, null, 0, "no_one_there", ct);

        // The dock this morning: Lucie's and Marc's packages announced for today; one overdue; one that nobody announced; a phone held at inspection.
        await Day(0, 8);
        string lucie = await _steps.SessionAsync(_customers["lucie.jean"].Id, ct);
        await _steps.PreAlertAsync(lucie, _setup.Fll, "FedEx", "771234567890", "Best Buy", "Headphones", 79m, _today, ct);
        await _steps.PreAlertAsync(lucie, _setup.Fll, "UPS", "1Z999AA10123456799", "Old Navy", "Jeans", 40m, _today.AddDays(-5), ct);
        string marc = await _steps.SessionAsync(_customers["marc"].Id, ct);
        await _steps.PreAlertAsync(marc, _setup.Fll, "Amazon", "TBA302775533110", "Amazon", "Packing tape, 36 rolls", 54m, _today, ct);
        string jb = await _steps.SessionAsync(_customers["jb"].Id, ct);
        Guid phone = await _steps.PreAlertAsync(jb, _setup.Fll, "FedEx", "771234567891", "Apple", "iPhone 16, new in box", 899m, _today, ct);
        await _steps.PortalShipmentAsync(jb, _setup.Fll, Pickup("Jean-Baptiste Noël", 4, _setup.Jer), new[] { phone }, ct);
        await Day(0, 9);
        await _steps.DrawerAsync(Cashier, _setup.Fll, 150m, ct);
        (Guid fedex, Dictionary<string, Guid> fromFedex) = await _steps.DockAsync(Dock, _setup.Fll, "FedEx", new[] { "771234567891", "783300112233" }, ct);
        await _steps.CheckAsync(Dock, fromFedex["771234567891"], "intact", 1.4m, 8m, 5m, 3m, ct, flag: "New phone: check the declaration and the CONATEL fee.");
        await _steps.CheckAsync(Dock, fromFedex["783300112233"], "intact", 6m, 18m, 14m, 8m, ct);
        await _steps.ShelveAsync(Dock, fromFedex["783300112233"], _setup.Shelves["U-01"], ct);
        await _steps.CloseDockAsync(Dock, fedex, ct);
        await _steps.Use<StartOperationsStockCountUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Shipping),
            new StartOperationsStockCountRequest { WarehouseId = _setup.Fll }, ct), "stock count"));

        // At the counter this morning: two shipments waiting for the cashier; a Gonaïves parcel paid (it belongs in no Les Cayes bundle); a bank transfer to verify.
        await ShipAsync("jessica", _setup.Cay, Pay.None, ct, ("Clothes", 7m, 95m));
        await ShipAsync("louis", _setup.Mir, Pay.None, ct, home: true, parcels: new[] { ("Fan and iron", 12m, 110m) });
        await ShipAsync("carline", _setup.Gon, Pay.Cash, ct, ("Gifts", 5m, 70m));
        await ShipAsync("marc", _setup.Cay, Pay.Transfer, ct, ("Corrugated cartons", 20m, 160m));
        Shipped open1 = await ShipAsync("stephanie", _setup.Cay, Pay.Cash, ct, ("Shoes", 4m, 65m));
        Shipped open2 = await ShipAsync("nadege", _setup.Jer, Pay.Cash, ct, ("Clothes", 5m, 70m));
        Guid open = await _steps.BundleAsync(Shipping, _setup.Fll, _setup.Cay, true, ct);
        await IntoAsync(open, ct, open1, open2);

        // Quotes: one open, one Marc asked for every month, one expired.
        await QuoteAsync("marc", _setup.Cay, 4, 480m, ct);
        await QuoteAsync("harold", _setup.Jer, 1, null, ct);
        await Day(0, 10);
        await TicketsAsync(ct);
        await ClaimsAsync(open1, open2, ct);

        // Tomorrow's Miragoâne run (owner, 2026-12-03): Ricardo's fan gets the local delivery fee on its own invoice, and the run is planned, not started.
        await Day(0, 15);
        await _steps.Use<Vixly.Operations.Application.UseCases.Delivery.BillOperationsDelivery.BillOperationsDeliveryUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Hub), new Vixly.Operations.Application.UseCases.Delivery.BillOperationsDelivery.BillOperationsDeliveryRequest
        {
            WarehouseId = _setup.Mir, ShipmentId = _tomorrow!.Id, LocalFee = 5m, RequestKey = Guid.NewGuid()
        }, ct), "delivery fee"));
        await PlanRunAsync(Driver, _setup.Mir, _steps.Today.AddDays(1), new[] { _tomorrow! }, Array.Empty<Guid>(), ct);

        // The legal desk (owner, 2026-12-03): the next version of the terms waits as a draft; Ana's request answered, Tony's open.
        await Day(0, 16);
        await _legal.DraftAsync(ct);
        await _legal.DataRequestsAsync(_customers["ana"].Code, _customers["tony"].Code, _today.AddDays(-6), _today.AddDays(-1), ct);
    }

    // The claim settings: saved at the start (the terms name the days to report a claim), with the approval amount the story relies on.
    private Task ClaimSettingsAsync(CancellationToken ct) =>
        _steps.Use<Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimSettings.SaveOperationsClaimSettingsUseCase>(async useCase =>
        {
            await _steps.SteppedUpAsync(Manager, ct);
            OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimSettings.SaveOperationsClaimSettingsRequest
            {
                ApprovalLimit = 50m, DamageDays = 7, ShortageDays = 7, LossDays = 30
            }, ct), "claim settings");
        });

    // Claims (Slice 5B step 2): one under review, one decided above the approval amount waiting for the administrator, one settled, recovered and closed.
    private async Task ClaimsAsync(Shipped reviewed, Shipped waiting, CancellationToken ct)
    {
        Guid review = await OpenClaimAsync(reviewed.Parcels[0].Number, Vixly.Operations.Domain.Claims.OperationsClaimKind.Damage, 65m, "The shoes arrived with the box crushed and one heel broken.", ct);
        await ChangeClaimAsync(review, "assess", Vixly.Operations.Domain.Claims.OperationsClaimResponsibility.OurWarehouse, 60m, ct);
        await ChangeClaimAsync(review, "review", Vixly.Operations.Domain.Claims.OperationsClaimResponsibility.NotKnown, null, ct);

        Guid approval = await OpenClaimAsync(waiting.Parcels[0].Number, Vixly.Operations.Domain.Claims.OperationsClaimKind.Shortage, 70m, "Two dresses missing from the carton.", ct);
        await DecideClaimAsync(approval, 70m, ct);

        // A third, from start to end: decided, approved, settled on account, the carrier paid back, closed.
        Shipped old = await ShipAsync("harold", _setup.Cay, Pay.Cash, ct, ("Microwave", 14m, 150m));
        Guid closed = await OpenClaimAsync(old.Parcels[0].Number, Vixly.Operations.Domain.Claims.OperationsClaimKind.Damage, 150m, "The microwave door is cracked.", ct);
        await ChangeClaimAsync(closed, "assess", Vixly.Operations.Domain.Claims.OperationsClaimResponsibility.Transporter, 150m, ct);
        await DecideClaimAsync(closed, 120m, ct);
        await SettleClaimAsync(Manager, closed, true, 0m, ct);
        await SettleClaimAsync(Service, closed, false, 120m, ct);
        await _steps.Use<Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimRecovery.SaveOperationsClaimRecoveryUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Service), new Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimRecovery.SaveOperationsClaimRecoveryRequest
            {
                ClaimId = closed, Party = Vixly.Operations.Domain.Claims.OperationsClaimRecoveryParty.Transporter, PartyName = "Caribbean Air Cargo", Asked = 120m,
                CommandKey = OperationsTrainingSteps.Key()
            }, ct), "claim recovery"));
        Guid recovery = await _steps.Query(context => context.Claims.AsNoTracking().Where(item => item.Id == closed).Select(item => item.Recoveries.First().Id).SingleAsync(ct));
        await _steps.Use<Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimRecovery.SaveOperationsClaimRecoveryUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Service), new Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimRecovery.SaveOperationsClaimRecoveryRequest
            {
                ClaimId = closed, RecoveryId = recovery, Status = Vixly.Operations.Domain.Claims.OperationsClaimRecoveryStatus.Paid, Received = 120m, Reference = "CAC-4471",
                CommandKey = OperationsTrainingSteps.Key()
            }, ct), "claim recovered"));
        await ChangeClaimAsync(closed, "close", Vixly.Operations.Domain.Claims.OperationsClaimResponsibility.NotKnown, null, ct);
    }

    private Task<Guid> OpenClaimAsync(string parcel, Vixly.Operations.Domain.Claims.OperationsClaimKind kind, decimal amount, string description, CancellationToken ct) =>
        _steps.Use<Vixly.Operations.Application.UseCases.Claims.OpenOperationsClaim.OpenOperationsClaimUseCase, Guid>(async useCase =>
        {
            Vixly.Operations.Application.UseCases.Claims.OpenOperationsClaim.OpenOperationsClaimResponse response = await useCase.ExecuteAsync(_steps.As(Service),
                new Vixly.Operations.Application.UseCases.Claims.OpenOperationsClaim.OpenOperationsClaimRequest
                {
                    Number = parcel, Kind = kind, FoundOn = _today, AmountClaimed = amount, Description = description, CommandKey = OperationsTrainingSteps.Key()
                }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "open claim");
            return response.ClaimId;
        });

    private Task ChangeClaimAsync(Guid claim, string action, Vixly.Operations.Domain.Claims.OperationsClaimResponsibility responsibility, decimal? reserve, CancellationToken ct) =>
        _steps.Use<Vixly.Operations.Application.UseCases.Claims.ChangeOperationsClaim.ChangeOperationsClaimUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Service), new Vixly.Operations.Application.UseCases.Claims.ChangeOperationsClaim.ChangeOperationsClaimRequest
            {
                ClaimId = claim, Action = action, Responsibility = responsibility, Reserve = reserve, CommandKey = OperationsTrainingSteps.Key()
            }, ct), "claim " + action));

    private Task DecideClaimAsync(Guid claim, decimal offered, CancellationToken ct) =>
        _steps.Use<Vixly.Operations.Application.UseCases.Claims.DecideOperationsClaim.DecideOperationsClaimUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Service), new Vixly.Operations.Application.UseCases.Claims.DecideOperationsClaim.DecideOperationsClaimRequest
            {
                ClaimId = claim, Outcome = Vixly.Operations.Domain.Claims.OperationsClaimOutcome.AcceptedInPart, Offered = offered,
                Reason = "Accepted at the value on the purchase receipt.", CommandKey = OperationsTrainingSteps.Key()
            }, ct), "decide claim"));

    private Task SettleClaimAsync(string person, Guid claim, bool approve, decimal amount, CancellationToken ct) =>
        _steps.Use<Vixly.Operations.Application.UseCases.Claims.SettleOperationsClaim.SettleOperationsClaimUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(person), new Vixly.Operations.Application.UseCases.Claims.SettleOperationsClaim.SettleOperationsClaimRequest
            {
                ClaimId = claim, Approve = approve, Method = Vixly.Operations.Domain.Claims.OperationsClaimSettlementMethod.CreditOnAccount, Amount = amount,
                CommandKey = OperationsTrainingSteps.Key()
            }, ct), approve ? "approve claim" : "settle claim"));

    // =====================================================
    // HELPERS
    // =====================================================
    private sealed record Shipped(Guid Id, Guid Invoice, IReadOnlyList<(Guid Id, string Number)> Parcels);

    private sealed record Pay(string Kind, string? Holder = null)
    {
        public static Pay Cash { get; } = new("cash");

        public static Pay Card { get; } = new("card");

        public static Pay Zelle { get; } = new("zelle");

        public static Pay Transfer { get; } = new("transfer");

        public static Pay Collect { get; } = new("collect");

        public static Pay None { get; } = new("none");

        public static Pay OnAccount(string customer) => new("account", customer);
    }

    private async Task<Shipped> ShipAsync(string customer, Guid destination, Pay pay, CancellationToken ct, params (string Contents, decimal Weight, decimal Value)[] parcels) =>
        await ShipAsync(customer, destination, pay, ct, false, false, Clerk, parcels);

    private async Task<Shipped> ShipAsync(string customer, Guid destination, Pay pay, CancellationToken ct, bool home = false, bool insured = false, string clerk = Clerk,
        (string Contents, decimal Weight, decimal Value)[]? parcels = null)
    {
        (string Contents, decimal Weight, decimal Value)[] list = parcels ?? Array.Empty<(string, decimal, decimal)>();
        int index = _customers.Keys.ToList().IndexOf(customer) + 1;
        string name = customer;
        OperationsShipmentDraft draft = home
            ? new OperationsShipmentDraft("home", null, (10 + index) + " Rue du Quai", null, "Miragoâne", null, null, "HT", "Recipient of " + name, Recipient(index), false, false,
                insured, destination, insured, "air_standard", list.Length, insured ? _setup.BasicAir : null, pay == Pay.Collect)
            : Pickup("Recipient of " + name, index, destination) with
            {
                Insured = insured, InsuranceAccepted = insured, InsurancePlanId = insured ? _setup.BasicAir : null, ParcelCount = list.Length, Collect = pay == Pay.Collect
            };
        Guid shipment = await _steps.CounterShipmentAsync(clerk, _customers[customer].Id, _setup.Fll, draft, list.Length, ct);

        foreach ((string contents, decimal weight, decimal value) in list)
        {
            await _steps.CounterParcelAsync(clerk, shipment, weight, 16m, 12m, 10m, contents, value, ct);
        }

        _shipments++;
        Shipped shipped = new(shipment, await _steps.InvoiceOfAsync(shipment, ct), await _steps.ParcelsOfAsync(shipment, ct));
        await PayInvoiceAsync(shipped, pay, ct);
        return shipped;
    }

    private async Task PayInvoiceAsync(Shipped shipped, Pay pay, CancellationToken ct)
    {
        if (pay == Pay.None || pay == Pay.Collect)
        {
            return;
        }

        if (pay.Kind == "account")
        {
            await _steps.BillAccountAsync(Cashier, shipped.Invoice, ct);
            return;
        }

        decimal owed = (await _steps.InvoiceAsync(shipped.Invoice, ct)).Owed;
        OperationsTenderDraft tender = pay.Kind switch
        {
            "card" => new OperationsTenderDraft(OperationsPaymentMethod.Other1, owed, null, "Terminal 4471"),
            "zelle" => new OperationsTenderDraft(OperationsPaymentMethod.Zelle, owed, null, "ZL" + shipped.Id.ToString("N")[..8].ToUpperInvariant()),
            "transfer" => new OperationsTenderDraft(OperationsPaymentMethod.BankTransfer, owed, null, "WIRE-" + shipped.Id.ToString("N")[..6].ToUpperInvariant()),
            _ => new OperationsTenderDraft(OperationsPaymentMethod.Cash, owed, Math.Ceiling(owed / 10m) * 10m, null)
        };
        Guid payment = await _steps.PayAsync(Cashier, shipped.Invoice, ct, tender);

        // Finance confirms most Zelle and transfers the next morning; today's still wait (payments to verify).
        _ = payment;
    }

    // Everyday counter shipments for Les Cayes from the regular customers, paid cash: what most of a day is.
    private async Task<Shipped[]> RegularsAsync(int count, CancellationToken ct)
    {
        string[] regulars = { "jb", "carline", "frantz", "guerda", "jacques", "marie", "ricardo", "sabine", "wesley", "yves", "nadege", "emmanuel", "farah", "louis",
            "stephanie", "claudette", "jessica", "mackenson" };
        (string Contents, decimal Weight, decimal Value)[] goods =
        {
            ("Clothes", 8m, 100m), ("Shoes and bags", 6m, 120m), ("Rice, beans and oil", 25m, 70m), ("Toiletries", 5m, 45m), ("School uniforms", 7m, 90m),
            ("Spare parts", 14m, 180m), ("Toys", 9m, 60m)
        };
        Shipped[] shipped = new Shipped[count];

        for (int index = 0; index < count; index++)
        {
            (string contents, decimal weight, decimal value) = goods[(_shipments + index) % goods.Length];
            shipped[index] = await ShipAsync(regulars[(_shipments * 7 + index) % regulars.Length], _setup.Cay, Pay.Cash, ct, (contents, weight, value));
        }

        return shipped;
    }

    private async Task<Shipped> PortalShippedAsync(Guid shipment, CancellationToken ct)
    {
        _shipments++;
        Guid invoice = await _steps.Query(context => context.Invoices.AsNoTracking().Where(item => item.ShipmentId == shipment).Select(item => item.Id).SingleAsync(ct));
        return new Shipped(shipment, invoice, await _steps.ParcelsOfAsync(shipment, ct));
    }

    private async Task<Guid> TownBundleAsync(Guid town, CancellationToken ct, params Shipped[] shipments)
    {
        Guid bundle = await _steps.BundleAsync(Shipping, _setup.Fll, town, false, ct);
        await IntoAsync(bundle, ct, shipments);
        await _steps.CloseBundleAsync(Dock, bundle, shipments.Sum(item => item.Parcels.Count) * 9m, ct);
        return bundle;
    }

    private async Task IntoAsync(Guid bundle, CancellationToken ct, params Shipped[] shipments)
    {
        foreach ((Guid _, string number) in shipments.SelectMany(item => item.Parcels))
        {
            await _steps.IntoBundleAsync(Dock, bundle, number, ct);
        }
    }

    // At the hub: the bundles as they come, then the loose parcels, then finish.
    private async Task ArriveAsync(Guid dispatch, Guid warehouse, CancellationToken ct, Guid[] bundles, params Shipped[] loose)
    {
        foreach (Guid bundle in bundles)
        {
            await _steps.ArrivalScanAsync(Hub, dispatch, warehouse, await _steps.BundleNumberAsync(bundle, ct), ct);
        }

        foreach ((Guid _, string number) in loose.SelectMany(item => item.Parcels))
        {
            await _steps.ArrivalScanAsync(Hub, dispatch, warehouse, number, ct);
        }

        await _steps.FinishArrivalAsync(Hub, dispatch, warehouse, ct);
    }

    // From the hub to a town by truck: the town's bundle goes on, lands, and its parcels are scanned in.
    private async Task OnwardAsync(Guid town, Guid bundle, CancellationToken ct, params Shipped[] shipments)
    {
        (Guid dispatch, Guid leg) = await _steps.DispatchAsync(Hub, _setup.Cay, town, _setup.Carriers["Island Trucking"], "TRUCK-" + town.ToString("N")[..4].ToUpperInvariant(),
            new[] { bundle }, ct);
        await _steps.DepartAsync(Hub, dispatch, leg, ct);
        await _steps.LandAsync(Hub, dispatch, leg, ct);
        await ArriveAsync(dispatch, town, ct, new[] { bundle }, shipments);
    }

    // =====================================================
    // ROUTES (owner, 2026-12-03): delivery runs, door pickup rounds, the cash paid in and the round settled
    // =====================================================
    private Task<Guid> PlanRunAsync(string driver, Guid warehouse, DateOnly date, IReadOnlyList<Shipped> shipments, IReadOnlyList<Guid> pickups, CancellationToken ct) =>
        _steps.Use<PlanOperationsDeliveryRouteUseCase, Guid>(async useCase =>
        {
            PlanOperationsDeliveryRouteResponse response = await useCase.ExecuteAsync(_steps.As(Hub), new PlanOperationsDeliveryRouteRequest
            {
                WarehouseId = warehouse, ServiceDate = date, DriverUserId = _steps.Person(driver), ShipmentIds = shipments.Select(item => item.Id).ToList(), PickupIds = pickups,
                RequestKey = Guid.NewGuid()
            }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "plan route");
            return response.RouteId;
        });

    private Task StartRunAsync(string driver, Guid route, CancellationToken ct) =>
        _steps.Use<StartOperationsDeliveryRouteUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(driver),
            new StartOperationsDeliveryRouteRequest { RouteId = route, PortalSlug = _steps.Slug }, ct), "start route"));

    // Today's date at that warehouse; the first shipments delivered (the driver collects exactly what is owed), the next ones failed, the rest still to do.
    private async Task<Guid> DeliveryRunAsync(string driver, Guid warehouse, IReadOnlyList<Shipped> shipments, int delivered, int failed, CancellationToken ct)
    {
        Guid route = await PlanRunAsync(driver, warehouse, _steps.Today, shipments, Array.Empty<Guid>(), ct);
        await StartRunAsync(driver, route, ct);
        Dictionary<Guid, Guid> stops = await _steps.Query(context => context.DeliveryStops.AsNoTracking().Where(item => item.RouteId == route)
            .ToDictionaryAsync(item => item.ShipmentId, item => item.Id, ct));

        for (int index = 0; index < Math.Min(shipments.Count, delivered + failed); index++)
        {
            bool done = index < delivered;
            Guid stop = stops[shipments[index].Id];
            decimal cash = done ? await _steps.WithAsync(async services => (await services.GetRequiredService<Vixly.Operations.Application.Delivery.OperationsDeliveryDesk>()
                .DueAsync(shipments[index].Id, ct)).Due) : 0m;
            await _steps.Use<RecordOperationsDeliveryStopUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(driver), new RecordOperationsDeliveryStopRequest
            {
                RouteId = route, StopId = stop, Delivered = done, ReceiverName = done ? "Marie Joseph" : null, Signature = done ? OperationsDemoScenario.Png(0xFF, 0xFF, 0xFF) : null,
                Photo = done ? OperationsDemoScenario.Png(0xC9, 0xB0, 0x8C) : null, Cash = done ? cash : null,
                Failure = done ? null : "not_home", Note = done ? null : "Gate closed, neighbours say the family is away until evening.", PortalSlug = _steps.Slug
            }, ct), "delivery stop"));
        }

        return route;
    }

    // The cash the driver collected is paid in at that warehouse's cashier, then the route is settled with what was handed in.
    private async Task SettleAsync(Guid route, Guid warehouse, IReadOnlyList<Shipped> paidToDriver, CancellationToken ct)
    {
        if (paidToDriver.Count > 0)
        {
            await _steps.DrawerAsync(Cashier, warehouse, 0m, ct);

            foreach (Shipped shipped in paidToDriver)
            {
                List<Guid> invoices = await _steps.Query(context => context.Invoices.AsNoTracking().Where(item => item.ShipmentId == shipped.Id).Select(item => item.Id).ToListAsync(ct));

                foreach (Guid invoice in invoices)
                {
                    decimal owed = (await _steps.InvoiceAsync(invoice, ct)).Owed;

                    if (owed > 0m)
                    {
                        await _steps.PayAsync(Cashier, invoice, ct, new OperationsTenderDraft(OperationsPaymentMethod.Cash, owed, owed, null));
                    }
                }
            }

            await CloseDrawerAsync(warehouse, ct);
        }

        await SettleRouteAsync(route, ct);
    }

    private async Task SettleRouteAsync(Guid route, CancellationToken ct)
    {
        decimal collected = await _steps.Query(context => context.DeliveryRoutes.AsNoTracking().Where(item => item.Id == route).Select(item => item.CashCollected).SingleAsync(ct));
        await _steps.Use<Vixly.Operations.Application.UseCases.Delivery.SettleOperationsDeliveryRoute.SettleOperationsDeliveryRouteUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Hub), new Vixly.Operations.Application.UseCases.Delivery.SettleOperationsDeliveryRoute.SettleOperationsDeliveryRouteRequest
            {
                RouteId = route, HandedIn = collected, Note = null
            }, ct), "settle route"));
    }

    // A few positions from the driver's phone, the last one a few minutes ago: the route map draws where the driver has been.
    private async Task PositionsAsync(string driver, Guid route, decimal latitude, decimal longitude, CancellationToken ct)
    {
        for (int index = 0; index < 4; index++)
        {
            int step = index;
            await _steps.Use<Vixly.Operations.Application.UseCases.Delivery.RecordOperationsDriverPosition.RecordOperationsDriverPositionUseCase>(async useCase => OperationsTrainingSteps.Ok(
                await useCase.ExecuteAsync(_steps.As(driver), new Vixly.Operations.Application.UseCases.Delivery.RecordOperationsDriverPosition.RecordOperationsDriverPositionRequest
                {
                    RouteId = route, Latitude = latitude + step * 0.0021m, Longitude = longitude + step * 0.0017m, AccuracyMeters = 12, TakenUtc = _steps.UtcNow.AddMinutes((step - 3) * 9)
                }, ct), "driver position"));
        }
    }

    // A shipment opened at the counter for goods the driver will pick up at the customer's door (no parcel yet).
    private async Task<Shipped> OpenForPickupAsync(string customer, int pieces, CancellationToken ct)
    {
        int index = _customers.Keys.ToList().IndexOf(customer) + 1;
        Guid shipment = await _steps.CounterShipmentAsync(Clerk, _customers[customer].Id, _setup.Fll, Pickup("Recipient of " + customer, index, _setup.Cay) with { ParcelCount = pieces },
            pieces, ct);
        _shipments++;
        return new Shipped(shipment, Guid.Empty, Array.Empty<(Guid, string)>());
    }

    private Task<Guid> BookPickupAsync(string customer, Shipped shipment, DateOnly date, int pieces, string contents, string street, string city, string postal, CancellationToken ct) =>
        _steps.Use<Vixly.Operations.Application.UseCases.Collections.BookOperationsDoorPickup.BookOperationsDoorPickupUseCase, Guid>(async useCase =>
        {
            int index = _customers.Keys.ToList().IndexOf(customer) + 1;
            Vixly.Operations.Application.UseCases.Collections.BookOperationsDoorPickup.BookOperationsDoorPickupResponse response = await useCase.ExecuteAsync(_steps.As(Manager),
                new Vixly.Operations.Application.UseCases.Collections.BookOperationsDoorPickup.BookOperationsDoorPickupRequest
                {
                    CustomerId = _customers[customer].Id, ShipmentId = shipment.Id, Line1 = street, City = city, Region = "FL", PostalCode = postal, CountryCode = "US", Date = date,
                    ReadyFrom = new TimeOnly(9, 0), Phone = Phone(index), Pieces = pieces, Contents = contents, RequestKey = Guid.NewGuid(), PortalSlug = _steps.Slug
                }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "book door pickup");
            return response.RequestId;
        });

    private async Task PickupStopAsync(Guid route, Guid request, bool pickedUp, bool notPaid, string? sender, int pieces, string? reason, CancellationToken ct)
    {
        Guid stop = await _steps.Query(context => context.DeliveryStops.AsNoTracking().Where(item => item.RouteId == route && item.CollectionRequestId == request).Select(item => item.Id)
            .SingleAsync(ct));
        await _steps.Use<Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop.RecordOperationsPickupStopUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(PickupDriver), new Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop.RecordOperationsPickupStopRequest
            {
                RouteId = route, StopId = stop, PickedUp = pickedUp, SenderName = sender, Pieces = pieces, Signature = pickedUp ? OperationsDemoScenario.Png(0xFF, 0xFF, 0xFF) : null,
                Photo = pickedUp ? OperationsDemoScenario.Png(0xB8, 0x8B, 0x5A) : null, Reason = reason, NotPaid = notPaid, PortalSlug = _steps.Slug,
                Note = pickedUp ? null : "Called twice from the street: no answer."
            }, ct), pickedUp ? "picked up" : "pickup missed"));
    }

    // The fee each driver took at the door is paid in at the cashier, so the round can be settled.
    private async Task PayPickupFeesAsync(IEnumerable<Guid> requests, CancellationToken ct)
    {
        foreach (Guid request in requests)
        {
            Guid invoice = await _steps.Query(context => context.CollectionRequests.AsNoTracking().Where(item => item.Id == request).Select(item => item.InvoiceId!.Value).SingleAsync(ct));
            decimal owed = (await _steps.InvoiceAsync(invoice, ct)).Owed;

            if (owed > 0m)
            {
                await _steps.PayAsync(Cashier, invoice, ct, new OperationsTenderDraft(OperationsPaymentMethod.Cash, owed, owed, null));
            }
        }
    }

    // =====================================================
    // EVENTS AND ACCOUNTS (owner, 2026-12-03)
    // =====================================================
    private Task EventAsync(string person, Guid shipment, Vixly.Operations.Domain.Events.OperationsEventKind kind, string? cause, string? message, string? note, CancellationToken ct) =>
        _steps.Use<Vixly.Operations.Application.UseCases.Events.AddOperationsEvent.AddOperationsEventUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(person), new Vixly.Operations.Application.UseCases.Events.AddOperationsEvent.AddOperationsEventRequest
            {
                Kind = Vixly.Operations.Domain.Tracking.OperationsTrackingSubject.Shipment, Id = shipment, EventKind = kind, Cause = cause, Message = message, Note = note,
                RequestKey = Guid.NewGuid(), PortalSlug = _steps.Slug
            }, ct), "event " + kind));

    private async Task VoidLatestEventAsync(string person, Guid shipment, string reason, CancellationToken ct)
    {
        Guid latest = await _steps.Query(context => context.TrackingEvents.AsNoTracking()
            .Where(item => item.SubjectId == shipment && item.Code == Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.Delayed)
            .OrderByDescending(item => item.OccurredUtc).Select(item => item.Id).FirstAsync(ct));
        await _steps.Use<Vixly.Operations.Application.UseCases.Events.VoidOperationsEvent.VoidOperationsEventUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(person), new Vixly.Operations.Application.UseCases.Events.VoidOperationsEvent.VoidOperationsEventRequest
            {
                EventId = latest, Reason = reason
            }, ct), "void event"));
    }

    private Task AccountPaymentAsync(string customer, OperationsTenderDraft tender, CancellationToken ct) =>
        _steps.Use<Vixly.Operations.Application.UseCases.Credit.ReceiveOperationsAccountPayment.ReceiveOperationsAccountPaymentUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Cashier), new Vixly.Operations.Application.UseCases.Credit.ReceiveOperationsAccountPayment.ReceiveOperationsAccountPaymentRequest
            {
                CustomerId = _customers[customer].Id, WarehouseId = _setup.Fll, Tenders = new[] { tender }, ZelleTermsAccepted = tender.Method == OperationsPaymentMethod.Zelle,
                RequestKey = Guid.NewGuid(), PortalSlug = _steps.Slug
            }, ct), "account payment " + customer));

    private async Task SupplyOrderAsync(string customer, CancellationToken ct)
    {
        Guid sale = await _steps.Use<StartOperationsSupplyOrderUseCase, Guid>(async useCase =>
        {
            StartOperationsSupplyOrderResponse response = await useCase.ExecuteAsync(_steps.As(Clerk),
                new StartOperationsSupplyOrderRequest { CustomerId = _customers[customer].Id, WarehouseId = _setup.Fll }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "supply order");
            return response.SaleId;
        });

        foreach ((string code, int quantity) in new[] { ("BOX-L", 3), ("TAPE-2", 2) })
        {
            await _steps.Use<AddOperationsCounterSupplyUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Clerk), new AddOperationsCounterSupplyRequest
            {
                SaleId = sale, SupplyId = _setup.Supplies[code], Quantity = quantity, Key = Guid.NewGuid()
            }, ct), "supply " + code));
        }

        await _steps.Use<ConfirmOperationsSupplyOrderUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Clerk),
            new ConfirmOperationsSupplyOrderRequest { SaleId = sale }, ct), "confirm supply order"));
        Guid invoice = await _steps.Query(context => context.Invoices.AsNoTracking().Where(item => item.SupplySaleId == sale).Select(item => item.Id).SingleAsync(ct));
        await PayInvoiceAsync(new Shipped(Guid.Empty, invoice, Array.Empty<(Guid, string)>()), Pay.Cash, ct);
    }

    private async Task<Shipped> CompanyShipmentAsync(string contents, decimal weight, decimal value, CancellationToken ct)
    {
        Guid company = await _steps.Use<OpenOperationsCompanyShipmentUseCase, Guid>(async useCase =>
        {
            OpenOperationsCompanyShipmentResponse response = await useCase.ExecuteAsync(_steps.As(Shipping), new OpenOperationsCompanyShipmentRequest(), ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "company account");
            return response.CustomerId;
        });
        OperationsShipmentDraft draft = Pickup("Junior Baptiste", 30, _setup.Cay) with { ParcelCount = 1 };
        Guid shipment = await _steps.CounterShipmentAsync(Shipping, company, _setup.Fll, draft, 1, ct);
        await _steps.CounterParcelAsync(Shipping, shipment, weight, 18m, 14m, 12m, contents, value, ct);
        _shipments++;
        return new Shipped(shipment, await _steps.InvoiceOfAsync(shipment, ct), await _steps.ParcelsOfAsync(shipment, ct));
    }

    private async Task DecideLatestAsync(string approver, bool approve, CancellationToken ct)
    {
        Guid note = await _steps.Query(context => context.CreditNotes.AsNoTracking().OrderByDescending(item => item.CreatedUtc).Select(item => item.Id).FirstAsync(ct));
        await _steps.DecideCreditAsync(approver, note, approve, ct);
    }

    private async Task CloseDrawerAsync(Guid warehouse, CancellationToken ct)
    {
        OperationsCashDrawer drawer = await _steps.Query(context => context.CashDrawers.AsNoTracking()
            .Where(item => item.WarehouseId == warehouse && item.Status == OperationsCashDrawerStatus.Open).SingleAsync(ct));
        await _steps.Use<CloseOperationsCashDrawerUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Cashier),
            new CloseOperationsCashDrawerRequest { DrawerId = drawer.Id, Counted = drawer.Expected, Note = null }, ct), "close drawer"));
    }

    private Task<Guid> BillAsync(OperationsBillParty party, Guid partyId, string reference, OperationsBillCategory category, decimal amount, CancellationToken ct) =>
        _steps.Use<SaveOperationsBillUseCase, Guid>(async useCase =>
        {
            SaveOperationsBillResponse response = await useCase.ExecuteAsync(_steps.As(Finance), new SaveOperationsBillRequest
            {
                Party = party, PartyId = partyId, Reference = reference, Category = category, BilledOn = _steps.Today, DueOn = _steps.Today.AddDays(30), Amount = amount
            }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "bill " + reference);
            return response.BillId;
        });

    // The manager approves the bill as they saw it (its version).
    private async Task DecideBillAsync(Guid bill, CancellationToken ct)
    {
        string version = Vixly.Operations.Application.Payables.OperationsPayablesDesk.Version(
            await _steps.Query(context => context.Bills.AsNoTracking().SingleAsync(item => item.Id == bill, ct)));
        await _steps.Use<DecideOperationsBillUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
            new DecideOperationsBillRequest { BillId = bill, Approve = true, Version = version }, ct), "approve bill"));
    }

    private Task PayBillAsync(Guid bill, decimal amount, CancellationToken ct) =>
        _steps.Use<PayOperationsBillUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Finance), new PayOperationsBillRequest
        {
            BillId = bill, PaidOn = _steps.Today, Amount = amount, Method = OperationsBillPaymentMethod.BankTransfer, Reference = "ACH-" + bill.ToString("N")[..6].ToUpperInvariant()
        }, ct), "pay bill"));

    private Task QuoteAsync(string customer, Guid destination, int pieces, decimal? preferred, CancellationToken ct) =>
        _steps.Use<SaveOperationsQuoteUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Service), new SaveOperationsQuoteRequest
        {
            CustomerCode = _customers[customer].Code, OriginWarehouseId = _setup.Fll, DestinationWarehouseId = destination, ServiceCode = "air_standard",
            Pieces = Enumerable.Range(0, pieces).Select(_ => new OperationsPieceInput(40m, 24m, 16m, 16m, 300m, null, "Cartons")).ToList(),
            PreferredTotal = preferred, Reason = preferred is null ? null : "Valued customer: four packs a month", CommandKey = OperationsTrainingSteps.Key()
        }, ct), "quote " + customer));

    private async Task TicketsAsync(CancellationToken ct)
    {
        string ana = await _steps.SessionAsync(_customers["ana"].Id, ct);
        Guid open = await _steps.Use<CreateMyOperationsTicketUseCase, Guid>(async useCase =>
        {
            CreateMyOperationsTicketResponse response = await useCase.ExecuteAsync(Vixly.Operations.Application.Security.OperationsAuthorizationContext.ForTenant(_steps.Tenant),
                new CreateMyOperationsTicketRequest
                {
                    SessionToken = ana, WarehouseId = _setup.Fll, Details = new OperationsTicketDetails("UPS", "1ZW45E670323454421", "Nike", "C01-77881", _today.AddDays(-2), "Nike running shoes, size 8"),
                    Message = "UPS shows it delivered to your warehouse two days ago, but it is not in my account.", Proof = OperationsDemoScenario.Png(0x2B, 0x6C, 0xB0)
                }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "ticket");
            return response.TicketId;
        });
        _ = open;
        string lucie = await _steps.SessionAsync(_customers["lucie.jean"].Id, ct);
        Guid answered = await _steps.Use<CreateMyOperationsTicketUseCase, Guid>(async useCase =>
        {
            CreateMyOperationsTicketResponse response = await useCase.ExecuteAsync(Vixly.Operations.Application.Security.OperationsAuthorizationContext.ForTenant(_steps.Tenant),
                new CreateMyOperationsTicketRequest
                {
                    SessionToken = lucie, WarehouseId = _setup.Fll, Details = new OperationsTicketDetails("FedEx", "771234567890", "Best Buy", "BBY01-55120", _today, "Headphones"),
                    Message = "Will my headphones go out on the next flight?"
                }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "ticket");
            return response.TicketId;
        });
        await _steps.Use<Vixly.Operations.Application.UseCases.Tickets.TakeOperationsTicket.TakeOperationsTicketUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Dock), new Vixly.Operations.Application.UseCases.Tickets.TakeOperationsTicket.TakeOperationsTicketRequest { TicketId = answered }, ct),
            "take ticket"));
        await _steps.Use<AnswerOperationsTicketUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Dock), new AnswerOperationsTicketRequest
        {
            TicketId = answered, Message = "Yes: once it arrives and you pay, it leaves on the next flight to Jérémie.", Resolve = true, PortalSlug = _steps.Slug,
            CommandKey = OperationsTrainingSteps.Key()
        }, ct), "answer ticket"));
    }

    private OperationsShipmentDraft Pickup(string recipient, int index, Guid destination) =>
        new("pickup", null, null, null, null, null, null, "HT", recipient, Recipient(index), false, false, false, destination, false, "air_standard");

    // Moves the clock to that day at that hour, Florida time (T-9).
    private Task Day(int daysAgo, int hour)
    {
        DateTime local = _today.AddDays(-daysAgo).ToDateTime(new TimeOnly(hour, 0));
        OperationsTrainingClock.At(new DateTimeOffset(local, Florida.GetUtcOffset(local)));
        return Task.CompletedTask;
    }

    private static string Phone(int index) => "+1305555" + (100 + index).ToString("0000", System.Globalization.CultureInfo.InvariantCulture);

    private static string Recipient(int index) => "+1786555" + (100 + index).ToString("0000", System.Globalization.CultureInfo.InvariantCulture);

    // A portal password shown once (T-7): easy to type, never the same twice.
    private static string Password()
    {
        string[] words = { "harbour", "island", "mango", "breeze", "anchor", "coral", "sunset", "palm", "lagoon", "pelican" };
        return words[System.Security.Cryptography.RandomNumberGenerator.GetInt32(words.Length)] + "-" + words[System.Security.Cryptography.RandomNumberGenerator.GetInt32(words.Length)]
            + "-" + System.Security.Cryptography.RandomNumberGenerator.GetInt32(1000, 9999);
    }
}
