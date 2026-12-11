using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Charges;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Settings;
using Vixly.Operations.Application.Supplies;
using Vixly.Operations.Application.UseCases.Charges.SaveOperationsChargeExtra;
using Vixly.Operations.Application.UseCases.Charges.SaveOperationsInsurancePlan;
using Vixly.Operations.Application.UseCases.Charges.SaveOperationsPriceList;
using Vixly.Operations.Application.UseCases.Credit.SaveOperationsCreditSettings;
using Vixly.Operations.Application.UseCases.Delivery.SaveOperationsDeliverySettings;
using Vixly.Operations.Application.UseCases.Dispatch.AddOperationsCarrierRate;
using Vixly.Operations.Application.UseCases.Dispatch.SaveOperationsCarrier;
using Vixly.Operations.Application.UseCases.EmployeeDiscounts.SaveOperationsEmployeeDiscounts;
using Vixly.Operations.Application.UseCases.Holds.ChangeOperationsStorageFee;
using Vixly.Operations.Application.UseCases.Inspection.ChangeOperationsInspectionShare;
using Vixly.Operations.Application.UseCases.Inspection.SaveOperationsInspectionRule;
using Vixly.Operations.Application.UseCases.Insurance.LinkOperationsCoverPolicy;
using Vixly.Operations.Application.UseCases.Insurance.SaveOperationsInsurancePolicy;
using Vixly.Operations.Application.UseCases.Insurance.SaveOperationsLiabilityTerms;
using Vixly.Operations.Application.UseCases.Items.SaveOperationsItemCatalogueEntry;
using Vixly.Operations.Application.UseCases.Locations.SaveOperationsBranch;
using Vixly.Operations.Application.UseCases.Locations.SaveOperationsWarehouse;
using Vixly.Operations.Application.UseCases.Payables.SaveOperationsVendor;
using Vixly.Operations.Application.UseCases.Pickup.SaveOperationsPickupSettings;
using Vixly.Operations.Application.UseCases.Receiving.SaveOperationsStorageLocation;
using Vixly.Operations.Application.UseCases.Settings.SaveOperationsShippingServices;
using Vixly.Operations.Application.UseCases.Settings.UpdateOperationsTenantSettings;
using Vixly.Operations.Application.UseCases.Supplies.ReceiveOperationsSupplies;
using Vixly.Operations.Application.UseCases.Supplies.SaveOperationsSupply;
using Vixly.Operations.Application.UseCases.Tickets.ChangeOperationsTicketSettings;
using Vixly.Operations.Domain.Charges;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Dispatch;
using Vixly.Operations.Domain.Insurance;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Payables;
using Vixly.Operations.Domain.Pickup;
using Vixly.Operations.Domain.Receiving;
using Vixly.Operations.Domain.Settings;
using Vixly.Operations.Domain.Supplies;
using Vixly.Operations.Domain.EmployeeDiscounts;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingSetup.cs
//
// PURPOSE:
// The training company's set-up (owner, 2026-11-06, design section 3): the real routes, prices and every setting the areas use.
//
// RESPONSIBILITIES:
// - Settings, branches, warehouses (Fort Lauderdale, the Les Cayes hub, Jérémie, Miragoâne; Cap-Haïtien and Gonaïves), shelves
// - Services, prices, the phone fee, insurance and the company's policies, supplies, carriers, vendors
// - Payment, credit, pickup, delivery, ticket, inspection and employee discount settings
//
// IMPORTANT NOTES:
// - Done by the fictional general manager, through the real use cases
// - After a reset the branches and warehouses are still there (staff rights point to them): each is saved again with its training values
// - The random inspection share is 0 while the story runs, so no counter parcel is set aside by chance and every shipment gets its invoice;
//   the story gives it back at the end (the company's own share, or the default when it had none) (owner, 2026-11-06)
// =========================================================
public sealed class OperationsTrainingSetup
{
    private const string Manager = "claire";

    private readonly OperationsTrainingSteps _steps;

    public OperationsTrainingSetup(OperationsTrainingSteps steps)
    {
        _steps = steps ?? throw new ArgumentNullException(nameof(steps));
    }

    public Guid Fll { get; private set; }

    public Guid Cay { get; private set; }

    public Guid Jer { get; private set; }

    public Guid Mir { get; private set; }

    public Guid Cap { get; private set; }

    public Guid Gon { get; private set; }

    public Dictionary<string, Guid> Shelves { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, Guid> Carriers { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, Guid> Vendors { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, Guid> Supplies { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, Guid> Levels { get; } = new(StringComparer.Ordinal);

    public Guid BasicAir { get; private set; }

    public async Task RunAsync(CancellationToken ct)
    {
        await _steps.SteppedUpAsync(Manager, ct);
        await SettingsAsync(ct);
        int share = await _steps.Query(context => context.TenantSettings.Select(item => (int?)item.InspectionPercent).SingleOrDefaultAsync(ct)) ?? 0;
        _inspectionShare = share > 0 ? share : Vixly.Operations.Domain.Settings.OperationsTenantSettings.DefaultInspectionPercent;
        await InspectionShareAsync(0, ct);
        Guid us = await BranchAsync("USA", "United States", "2100 SW 45th St", "Fort Lauderdale", "FL", "33312", "US", ct);
        Guid haiti = await BranchAsync("HTI", "Haiti", "45 Rue Geffrard", "Les Cayes", null, null, "HT", ct);
        Fll = await WarehouseAsync(us, "FLL", "Fort Lauderdale warehouse", "2100 SW 45th St", "Fort Lauderdale", "FL", "33312", "US",
            OperationsWarehouseRoles.Receiving | OperationsWarehouseRoles.Storage, "America/New_York", ct, mailbox: true);
        Cay = await WarehouseAsync(haiti, "CAY", "Les Cayes", "45 Rue Geffrard", "Les Cayes", null, null, "HT",
            OperationsWarehouseRoles.DispatchHub | OperationsWarehouseRoles.PickupPoint, "America/Port-au-Prince", ct, customs: true);
        Cap = await WarehouseAsync(haiti, "CAP", "Cap-Haïtien", "12 Rue 24", "Cap-Haïtien", null, null, "HT",
            OperationsWarehouseRoles.DispatchHub | OperationsWarehouseRoles.PickupPoint, "America/Port-au-Prince", ct, customs: true);
        Jer = await WarehouseAsync(haiti, "JER", "Jérémie", "8 Rue Stenio Vincent", "Jérémie", null, null, "HT",
            OperationsWarehouseRoles.PickupPoint, "America/Port-au-Prince", ct, hub: Cay, partner: "Jérémie Express Partners");
        Mir = await WarehouseAsync(haiti, "MIR", "Miragoâne", "3 Rue du Quai", "Miragoâne", null, null, "HT",
            OperationsWarehouseRoles.PickupPoint, "America/Port-au-Prince", ct, hub: Cay, home: new[] { "Miragoâne", "Paillant" });
        Gon = await WarehouseAsync(haiti, "GON", "Gonaïves", "20 Avenue des Dattes", "Gonaïves", null, null, "HT",
            OperationsWarehouseRoles.PickupPoint, "America/Port-au-Prince", ct, hub: Cap);

        foreach ((string code, OperationsStorageZone zone) in new[]
        {
            ("A-01", OperationsStorageZone.Storage), ("A-02", OperationsStorageZone.Storage), ("B-01", OperationsStorageZone.Storage),
            ("H-01", OperationsStorageZone.Hold), ("U-01", OperationsStorageZone.Undeclared)
        })
        {
            Shelves[code] = await ShelfAsync(Fll, code, zone, ct);
        }

        await ServicesAsync(ct);
        await PriceAsync("air_standard", null, Bands((0, OperationsBandKind.Flat, 45m), (10, OperationsBandKind.Flat, 60m), (20, OperationsBandKind.PerUnit, 3m)), 45m, ct);
        await PriceAsync("air_standard", Cay, Bands((0, OperationsBandKind.Flat, 50m), (10, OperationsBandKind.Flat, 65m), (20, OperationsBandKind.PerUnit, 3.25m)), 50m, ct);
        await PriceAsync("air_standard", Jer, Bands((0, OperationsBandKind.Flat, 55m), (10, OperationsBandKind.Flat, 72m), (20, OperationsBandKind.PerUnit, 3.60m)), 55m, ct);
        await PriceAsync("air_standard", Mir, Bands((0, OperationsBandKind.Flat, 55m), (10, OperationsBandKind.Flat, 70m), (20, OperationsBandKind.PerUnit, 3.50m)), 55m, ct);
        await PriceAsync("air_express", null, Bands((0, OperationsBandKind.PerUnit, 6.50m)), 35m, ct);
        await PriceAsync("ocean_consolidated", null, Bands((0, OperationsBandKind.PerUnit, 1.40m)), 40m, ct);
        await ExtraAsync(ct);
        await InsuranceAsync(OperationsTransportMode.Air, "Basic", 0, 3m, 5m, 5000m, "Loss, damage and theft up to 5,000 USD per shipment.", ct);
        await InsuranceAsync(OperationsTransportMode.Air, "Full value", 1, 4.5m, 10m, 20000m, "Full declared value up to 20,000 USD, no deductible.", ct);
        await InsuranceAsync(OperationsTransportMode.Ocean, "Ocean cargo", 0, 2m, 10m, 10000m, null, ct);
        BasicAir = await _steps.WithAsync(async services => (await services.GetRequiredService<IOperationsChargeRepository>().ListInsurancePlansAsync(ct))
            .First(plan => plan.Mode == OperationsTransportMode.Air && plan.Name == "Basic").Id);
        await PoliciesAsync(ct);
        await SuppliesAsync(ct);
        await PaymentsAsync(ct);
        await _steps.Use<SaveOperationsCreditSettingsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsCreditSettingsRequest
        {
            TermsDays = 30, OverLimit = Vixly.Operations.Domain.Billing.OperationsCreditOverLimit.AskCreditDepartment, Statements = true
        }, ct), "credit settings"));
        await _steps.Use<SaveOperationsPickupSettingsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsPickupSettingsRequest
        {
            Proofs = OperationsPickupProofs.Id | OperationsPickupProofs.Signature, DestinationCharges = true, DestinationStorage = true, FreeDays = 7, FeePerDay = 1m
        }, ct), "pickup settings"));
        await _steps.Use<SaveOperationsDeliverySettingsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsDeliverySettingsRequest
        {
            Recording = OperationsDeliveryRecording.Phone, CashOnDelivery = true, Tries = 2, AfterFailed = OperationsAfterFailedDelivery.WaitForPickup,
            Proofs = OperationsDeliveryProofs.Signature | OperationsDeliveryProofs.Photo, Emails = false
        }, ct), "delivery settings"));
        await _steps.Use<ChangeOperationsTicketSettingsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
            new ChangeOperationsTicketSettingsRequest { TakeHours = 4, ResolveDays = 3 }, ct), "ticket settings"));
        await _steps.Use<ChangeOperationsStorageFeeUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
            new ChangeOperationsStorageFeeRequest { FreeDays = 10, FeePerDay = 0.50m }, ct), "storage fee"));
        await _steps.Use<SaveOperationsInspectionRuleUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
            new SaveOperationsInspectionRuleRequest { Kind = Vixly.Operations.Domain.Inspection.OperationsInspectionRuleKind.ListedItems, Value = "phone", Active = true }, ct), "inspection rule"));

        foreach ((string description, string matches, string hs) in new[]
        {
            ("Mobile phone", "phone, iphone, samsung galaxy", "8517.13"), ("Clothing", "shirt, dress, jeans, clothes", "6211.43"), ("Shoes", "shoes, sneakers, sandals", "6404.19"),
            ("Food, dry", "rice, beans, spaghetti, cereal", "1904.10"), ("Small appliance", "blender, iron, fan", "8509.40")
        })
        {
            await _steps.Use<SaveOperationsItemCatalogueEntryUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
                new SaveOperationsItemCatalogueEntryRequest { Description = description, Matches = matches, HsCode = hs, Unit = Vixly.Operations.Domain.Items.OperationsItemUnit.Pieces }, ct),
                "item " + description));
        }

        await CarriersAsync(ct);
        await VendorsAsync(ct);
        await DiscountsAsync(ct);
        await ExtrasAsync(ct);
    }

    // Owner, 2026-12-03: what the menu showed empty after a load (the document logo, contacts, the inspection list, door pickup, events).
    private async Task ExtrasAsync(CancellationToken ct)
    {
        await _steps.Use<Vixly.Operations.Application.UseCases.Company.SaveOperationsDocumentLogo.SaveOperationsDocumentLogoUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Manager), new Vixly.Operations.Application.UseCases.Company.SaveOperationsDocumentLogo.SaveOperationsDocumentLogoRequest
            {
                Content = OperationsDemoScenario.Png(0x1F, 0x4E, 0x79)
            }, ct), "document logo"));

        // The contacts customers in Haiti call (kept by a reset, like the places: added once).
        if (!await _steps.Query(context => context.CountryContacts.AsNoTracking().AnyAsync(ct)))
        {
            await _steps.Use<Vixly.Operations.Application.UseCases.Locations.SaveOperationsCountryContact.SaveOperationsCountryContactUseCase>(async useCase => OperationsTrainingSteps.Ok(
                await useCase.ExecuteAsync(_steps.As(Manager), new Vixly.Operations.Application.UseCases.Locations.SaveOperationsCountryContact.SaveOperationsCountryContactRequest
                {
                    CountryCode = "HT", Label = "Les Cayes office", Phones = new[] { "+50937550101", "+50937550102" }, WhatsApp = "+50937550101"
                }, ct), "country contact"));
        }

        await _steps.Use<Vixly.Operations.Application.UseCases.Inspection.CopyOperationsStartingList.CopyOperationsStartingListUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Manager), new Vixly.Operations.Application.UseCases.Inspection.CopyOperationsStartingList.CopyOperationsStartingListRequest { Language = "en" }, ct),
            "inspection list"));

        // Door pickup in Broward and Miami-Dade, every day (so a load on any day has today's round); the driver takes the fee at the door (owner, 2026-12-03).
        await _steps.Use<Vixly.Operations.Application.UseCases.Collections.SaveOperationsDoorPickupSettings.SaveOperationsDoorPickupSettingsUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Manager), new Vixly.Operations.Application.UseCases.Collections.SaveOperationsDoorPickupSettings.SaveOperationsDoorPickupSettingsRequest
            {
                Offered = true, CashAtDoor = true
            }, ct), "door pickup settings"));
        PickupArea = await _steps.Use<Vixly.Operations.Application.UseCases.Collections.SaveOperationsCollectionArea.SaveOperationsCollectionAreaUseCase, Guid>(async useCase =>
        {
            Vixly.Operations.Application.UseCases.Collections.SaveOperationsCollectionArea.SaveOperationsCollectionAreaResponse response = await useCase.ExecuteAsync(_steps.As(Manager),
                new Vixly.Operations.Application.UseCases.Collections.SaveOperationsCollectionArea.SaveOperationsCollectionAreaRequest
                {
                    Active = true,
                    Terms = new Vixly.Operations.Domain.Collections.OperationsCollectionAreaTerms("Broward and Miami-Dade", Fll, new[] { "330*", "331*", "333*" }, Array.Empty<string>(),
                        Vixly.Operations.Domain.Collections.OperationsCollectionWeekdays.Monday | Vixly.Operations.Domain.Collections.OperationsCollectionWeekdays.Tuesday
                        | Vixly.Operations.Domain.Collections.OperationsCollectionWeekdays.Wednesday | Vixly.Operations.Domain.Collections.OperationsCollectionWeekdays.Thursday
                        | Vixly.Operations.Domain.Collections.OperationsCollectionWeekdays.Friday | Vixly.Operations.Domain.Collections.OperationsCollectionWeekdays.Saturday
                        | Vixly.Operations.Domain.Collections.OperationsCollectionWeekdays.Sunday,
                        new TimeOnly(9, 0), new TimeOnly(17, 0), 0, new TimeOnly(8, 0), null, Vixly.Operations.Domain.Collections.OperationsCollectionFee.PerPickup, 15m, 4, 10m)
                }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "door pickup area");
            return response.AreaId;
        });

        // Event emails on; two standard causes the company never uses switched off.
        await _steps.Use<Vixly.Operations.Application.UseCases.Events.SaveOperationsEventSettings.SaveOperationsEventSettingsUseCase>(async useCase => OperationsTrainingSteps.Ok(
            await useCase.ExecuteAsync(_steps.As(Manager), new Vixly.Operations.Application.UseCases.Events.SaveOperationsEventSettings.SaveOperationsEventSettingsRequest
            {
                EventEmails = true, PickupEmails = true, DisabledCauses = new[] { "holiday", "security_check" },
                DoorPickupNotices = Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices.OnTheWay | Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices.PickedUp
                    | Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices.Missed | Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices.Received
            }, ct), "event settings"));
    }

    public Guid PickupArea { get; private set; }

    // The share the company had before the load; given back by the story's last step.
    private int _inspectionShare = Vixly.Operations.Domain.Settings.OperationsTenantSettings.DefaultInspectionPercent;

    public Task RestoreInspectionShareAsync(CancellationToken ct) => InspectionShareAsync(_inspectionShare, ct);

    private Task InspectionShareAsync(int percent, CancellationToken ct) =>
        _steps.Use<ChangeOperationsInspectionShareUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
            new ChangeOperationsInspectionShareRequest { Percent = percent }, ct), "inspection share " + percent));

    private Task SettingsAsync(CancellationToken ct) =>
        _steps.Use<UpdateOperationsTenantSettingsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new UpdateOperationsTenantSettingsRequest
        {
            CurrencyCode = "USD", WeightUnit = OperationsWeightUnit.Pound, DimensionUnit = OperationsDimensionUnit.Inch, AllowCollect = true, AllowCredit = true, PublicPricing = true,
            DeliveryModes = OperationsDeliveryModes.Pickup | OperationsDeliveryModes.HomeDelivery,
            ShipmentPrefix = "SH", ReceivingPrefix = "WR", InvoicePrefix = "INV", PaymentPrefix = "PAY", TimeZone = "America/New_York"
        }, ct), "settings"));

    private Task<Guid> BranchAsync(string code, string name, string line1, string city, string? region, string? postalCode, string country, CancellationToken ct) =>
        _steps.Use<SaveOperationsBranchUseCase, Guid>(async useCase =>
        {
            Guid? existing = await _steps.Query(context => context.Branches.Where(item => item.Code == code).Select(item => (Guid?)item.Id).SingleOrDefaultAsync(ct));
            OperationsTrainingSteps.Ok(!await _steps.Query(context => context.Warehouses.AnyAsync(item => item.Code == code, ct)), OperationsTrainingErrors.CodeInUse, "branch " + code);
            SaveOperationsBranchResponse response = await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsBranchRequest
            {
                BranchId = existing, Code = code, Name = name, Line1 = line1, City = city, Region = region, PostalCode = postalCode, CountryCode = country,
                Status = OperationsLocationStatus.Active, ShowOnSite = true, Phone = "+13055550100"
            }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "branch " + code);
            return response.BranchId;
        });

    private Task<Guid> WarehouseAsync(Guid branch, string code, string name, string line1, string city, string? region, string? postalCode, string country,
        OperationsWarehouseRoles roles, string timeZone, CancellationToken ct, bool mailbox = false, bool customs = false, Guid? hub = null, string? partner = null,
        IReadOnlyList<string>? home = null) =>
        _steps.Use<SaveOperationsWarehouseUseCase, Guid>(async useCase =>
        {
            Guid? existing = await _steps.Query(context => context.Warehouses.Where(item => item.Code == code).Select(item => (Guid?)item.Id).SingleOrDefaultAsync(ct));
            OperationsTrainingSteps.Ok(!await _steps.Query(context => context.Branches.AnyAsync(item => item.Code == code, ct)), OperationsTrainingErrors.CodeInUse, "warehouse " + code);
            SaveOperationsWarehouseResponse response = await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsWarehouseRequest
            {
                WarehouseId = existing, BranchId = branch, Code = code, Name = name, Line1 = line1, City = city, Region = region, PostalCode = postalCode, CountryCode = country,
                Status = OperationsLocationStatus.Active, ShowOnSite = true, Roles = roles, AcceptingDeliveries = roles.HasFlag(OperationsWarehouseRoles.Receiving), TimeZone = timeZone,
                OpeningHours = "Mon to Fri 8:00 to 17:00, Sat 9:00 to 13:00", IsMailbox = mailbox, ClearsCustoms = customs, HubWarehouseId = hub,
                DeliversHome = home is not null, HomeArea = home,
                OperatedBy = partner is null ? OperationsDestinationOperator.Company : OperationsDestinationOperator.Partner,
                PartnerName = partner, PartnerPhone = partner is null ? null : "+13055550190"
            }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "warehouse " + code);
            return response.WarehouseId;
        });

    private Task<Guid> ShelfAsync(Guid warehouse, string code, OperationsStorageZone zone, CancellationToken ct) =>
        _steps.Use<SaveOperationsStorageLocationUseCase, Guid>(async useCase =>
        {
            SaveOperationsStorageLocationResponse response = await useCase.ExecuteAsync(_steps.As(Manager),
                new SaveOperationsStorageLocationRequest { WarehouseId = warehouse, Code = code, Zone = zone }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "shelf " + code);
            return response.LocationId;
        });

    private Task ServicesAsync(CancellationToken ct) =>
        _steps.Use<SaveOperationsShippingServicesUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsShippingServicesRequest
        {
            Services = Vixly.Contracts.Platform.Catalog.PlatformShippingServices.All.Select(service => new OperationsShippingServiceRow(service.Code, service.Mode,
                service.Code is "air_standard" or "air_express" or "ocean_consolidated", null, service.DefaultMinDays, service.DefaultMaxDays,
                service.DefaultVolumetricDivisor is { } divisor ? OperationsUnits.ToShownDivisor(divisor, OperationsDimensionUnit.Inch, OperationsWeightUnit.Pound) : null,
                service.DefaultVolumetricDivisor is not null)).ToList()
        }, ct), "services"));

    private Task PriceAsync(string service, Guid? destination, IReadOnlyList<OperationsRateBand> bands, decimal minimum, CancellationToken ct) =>
        _steps.Use<SaveOperationsPriceListUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsPriceListRequest
        {
            ServiceCode = service, OriginWarehouseId = Fll, DestinationWarehouseId = destination, Bands = bands, MinimumCharge = minimum,
            Customs = OperationsCustomsPolicy.TransportOnly, Active = true
        }, ct), "price list " + service));

    private Task ExtraAsync(CancellationToken ct) =>
        _steps.Use<SaveOperationsChargeExtraUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsChargeExtraRequest
        {
            Name = "CONATEL fee", IsGovernmentFee = true, Amount = 10m, Calculation = OperationsExtraCalculation.Fixed, Per = OperationsExtraPer.Item,
            Trigger = OperationsExtraTrigger.Declared, Words = "phone, iphone, samsung galaxy", CountryCode = "HT", Active = true
        }, ct), "phone fee"));

    private Task InsuranceAsync(OperationsTransportMode mode, string name, int position, decimal percent, decimal minimum, decimal maximum, string? pitch, CancellationToken ct) =>
        _steps.Use<SaveOperationsInsurancePlanUseCase>(async useCase =>
        {
            Guid? existing = await _steps.WithAsync(async services => (await services.GetRequiredService<IOperationsChargeRepository>().ListInsurancePlansAsync(ct))
                .FirstOrDefault(plan => plan.Mode == mode && (plan.Name == name || plan.Name == mode + " insurance"))?.Id);
            OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsInsurancePlanRequest
            {
                Mode = mode, PlanId = existing, Name = name, Position = position, PitchEn = pitch, Method = OperationsInsuranceMethod.Percent, Percent = percent,
                MinimumPremium = minimum, MaxValue = maximum, Active = true
            }, ct), "insurance " + name);
        });

    private async Task PoliciesAsync(CancellationToken ct)
    {
        DateOnly start = _steps.Today.AddMonths(-6);
        Guid cargo = await _steps.Use<SaveOperationsInsurancePolicyUseCase, Guid>(async useCase =>
        {
            SaveOperationsInsurancePolicyResponse response = await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsInsurancePolicyRequest
            {
                Terms = new OperationsPolicyTerms(OperationsPolicyScope.CustomerShipments, OperationsPolicyKind.OpenCargo, "Seaboard Mutual Insurance",
                    "service@seaboard-mutual.invalid", "+13055550191", "claims@seaboard-mutual.invalid", "+13055550192", "Coastline Brokers", "desk@coastline-brokers.invalid",
                    "+13055550193", "OC-2026-44120", start, start.AddYears(1).AddDays(-1), "USD", 25000m, 250000m, null, 1000000m, 250m, null, null,
                    OperationsPolicyRisks.Loss | OperationsPolicyRisks.Damage | OperationsPolicyRisks.Theft | OperationsPolicyRisks.Wetting, OperationsPolicyModes.Air | OperationsPolicyModes.Ocean,
                    "United States to Haiti", OperationsInsuranceExclusions.Standard, null, 30, OperationsDeclarationFrequency.Monthly, "Monthly declaration due by the 10th.")
            }, ct);
            OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "cargo policy");
            return response.PolicyId;
        });
        await _steps.Use<SaveOperationsInsurancePolicyUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsInsurancePolicyRequest
        {
            Terms = new OperationsPolicyTerms(OperationsPolicyScope.CompanyOperations, OperationsPolicyKind.FreightForwarderLiability, "Harbourside Underwriters",
                null, "+13055550194", "claims@harbourside.invalid", null, "Coastline Brokers", null, null, "FFL-26-7731", start, start.AddYears(1).AddDays(-1), "USD",
                100000m, null, 500000m, 2000000m, 1000m, null, null, OperationsPolicyRisks.Loss | OperationsPolicyRisks.Damage | OperationsPolicyRisks.Theft, OperationsPolicyModes.None,
                null, OperationsInsuranceExclusions.None, null, 14, OperationsDeclarationFrequency.None, "Covers our warehouses, the hub, vehicles and team.")
        }, ct), "liability policy"));

        foreach (OperationsInsurancePlan product in await _steps.WithAsync(async services => await services.GetRequiredService<IOperationsChargeRepository>().ListInsurancePlansAsync(ct)))
        {
            await _steps.Use<LinkOperationsCoverPolicyUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
                new LinkOperationsCoverPolicyRequest { Mode = product.Mode, PlanId = product.Id, PolicyId = cargo }, ct), "cover policy"));
        }

        await _steps.Use<SaveOperationsLiabilityTermsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsLiabilityTermsRequest
        {
            Mode = OperationsTransportMode.Air, Basis = OperationsLiabilityBasis.PerWeight, Amount = 9.07m, Cap = 100m,
            CustomerText = "Not insured: we pay up to $9.07 per lb lost or damaged, at most $100 per parcel."
        }, ct), "liability air"));
    }

    private async Task SuppliesAsync(CancellationToken ct)
    {
        foreach ((string code, string name, OperationsSupplyCategory category, decimal price, string? barcode) in new[]
        {
            ("BOX-S", "Small box 12 x 9 x 6 in", OperationsSupplyCategory.Boxes, 1.75m, (string?)null),
            ("BOX-M", "Medium box 16 x 12 x 12 in", OperationsSupplyCategory.Boxes, 2.50m, "012345678905"),
            ("BOX-L", "Large box 24 x 16 x 16 in", OperationsSupplyCategory.Boxes, 3.75m, null),
            ("TAPE-2", "Packing tape 2 in x 55 yd", OperationsSupplyCategory.Tape, 4.50m, null),
            ("WRAP-12", "Bubble wrap 12 in x 10 ft", OperationsSupplyCategory.Padding, 6.00m, null)
        })
        {
            await _steps.Use<SaveOperationsSupplyUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new SaveOperationsSupplyRequest
            {
                Code = code, NameEn = name, NameFr = name, NameEs = name, Category = category, Taxed = true, Active = true, Price = price,
                Barcodes = barcode is null ? Array.Empty<string>() : new[] { barcode }, Breaks = Array.Empty<OperationsSupplyBreak>()
            }, ct), "supply " + code));
        }

        foreach (OperationsSupply supply in await _steps.Query(context => context.Supplies.AsNoTracking().ToListAsync(ct)))
        {
            Supplies[supply.Code] = supply.Id;
        }

        // Stock in at Fort Lauderdale; the tape runs low (supplies stock).
        await _steps.Use<ReceiveOperationsSuppliesUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new ReceiveOperationsSuppliesRequest
        {
            WarehouseId = Fll, Supplier = "Bright Packaging Co.", Reference = "BP-55120", Key = Guid.NewGuid(),
            Lines = new[]
            {
                new OperationsSupplyReceiptLine(Supplies["BOX-S"], 120, 0.80m), new OperationsSupplyReceiptLine(Supplies["BOX-M"], 150, 1.10m),
                new OperationsSupplyReceiptLine(Supplies["BOX-L"], 60, 1.70m), new OperationsSupplyReceiptLine(Supplies["TAPE-2"], 6, 1.90m),
                new OperationsSupplyReceiptLine(Supplies["WRAP-12"], 40, 2.40m)
            }
        }, ct), "supplies received"));
        await _steps.Use<Vixly.Operations.Application.UseCases.Supplies.SetOperationsSupplyReorderLevel.SetOperationsSupplyReorderLevelUseCase>(async useCase =>
            OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager),
                new Vixly.Operations.Application.UseCases.Supplies.SetOperationsSupplyReorderLevel.SetOperationsSupplyReorderLevelRequest { WarehouseId = Fll, SupplyId = Supplies["TAPE-2"], Level = 10 },
                ct), "reorder level"));
    }

    // Who customers pay changes only after a fresh second factor, which a fictional manager never has: the training payee is written as that step would.
    private Task PaymentsAsync(CancellationToken ct) =>
        _steps.WithAsync(async services =>
        {
            IOperationsSettingsRepository repository = services.GetRequiredService<IOperationsSettingsRepository>();
            DateTimeOffset utcNow = _steps.UtcNow;
            OperationsTenantSettings settings = await repository.FindAsync(ct) ?? throw new OperationsTrainingStopped("payment settings", "no settings");
            settings.ChangeZelle("pay@harbourdemo.invalid", "+13055550100", "Harbour Demo Logistics",
                "Put your shipment number in the memo. Your shipment moves once we see the payment.", null, null, utcNow);
            settings.ChangePayments(true, true, false, true, "Card terminal", null, null, utcNow);
            settings.ChangePortal(true, true, false, "Coastal Community Bank, account 000123456, routing 000000000. Put your invoice number in the reference.", null, null, utcNow);
            OperationsTrainingSteps.Ok(await services.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(ct), null, "payment settings");
            return true;
        });

    private async Task CarriersAsync(CancellationToken ct)
    {
        foreach ((string name, OperationsCarrierKind kind, string? prefix) in new[]
        {
            ("Caribbean Air Cargo", OperationsCarrierKind.Air, "811"), ("Sunline Air Freight", OperationsCarrierKind.Air, "922"), ("Island Trucking", OperationsCarrierKind.Ground, (string?)null)
        })
        {
            Carriers[name] = await _steps.Use<SaveOperationsCarrierUseCase, Guid>(async useCase =>
            {
                SaveOperationsCarrierResponse response = await useCase.ExecuteAsync(_steps.As(Manager),
                    new SaveOperationsCarrierRequest { Name = name, Kind = kind, AirlinePrefix = prefix, AccountNumber = "HDL-" + name.Length.ToString("000"), Active = true }, ct);
                OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "carrier " + name);
                return response.CarrierId;
            });
        }

        await _steps.Use<AddOperationsCarrierRateUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new AddOperationsCarrierRateRequest
        {
            CarrierId = Carriers["Caribbean Air Cargo"], CountryCode = "HT", PerWeight = 1.15m, Minimum = 75m, StartsOn = _steps.Today
        }, ct), "carrier rate"));
        await _steps.Use<AddOperationsCarrierRateUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), new AddOperationsCarrierRateRequest
        {
            CarrierId = Carriers["Sunline Air Freight"], CountryCode = "HT", PerWeight = 1.05m, Minimum = 90m, StartsOn = _steps.Today
        }, ct), "carrier rate"));
    }

    private async Task VendorsAsync(CancellationToken ct)
    {
        foreach ((string name, OperationsBillCategory category) in new[] { ("Broward Commercial Properties", OperationsBillCategory.Rent), ("Bright Packaging Co.", OperationsBillCategory.Supplies) })
        {
            Vendors[name] = await _steps.Use<SaveOperationsVendorUseCase, Guid>(async useCase =>
            {
                SaveOperationsVendorResponse response = await useCase.ExecuteAsync(_steps.As(Manager),
                    new SaveOperationsVendorRequest { Name = name, Category = category, Contact = "accounts@vendor.invalid", Active = true }, ct);
                OperationsTrainingSteps.Ok(response.Succeeded, response.Error, "vendor " + name);
                return response.VendorId;
            });
        }
    }

    private async Task DiscountsAsync(CancellationToken ct)
    {
        await Discount(new SaveOperationsEmployeeDiscountsRequest { Change = OperationsEmployeeDiscountChange.Switch, On = true }, "employee discounts on", ct);
        await Discount(new SaveOperationsEmployeeDiscountsRequest { Change = OperationsEmployeeDiscountChange.SaveLevel, Name = "Staff", Percent = 20m, MonthlyCap = 40m }, "level Staff", ct);
        await Discount(new SaveOperationsEmployeeDiscountsRequest { Change = OperationsEmployeeDiscountChange.SaveLevel, Name = "Managers", Percent = 30m, MonthlyCap = 80m }, "level Managers", ct);

        foreach (OperationsEmployeeDiscountLevel level in await _steps.Query(context => context.EmployeeDiscountLevels.AsNoTracking().ToListAsync(ct)))
        {
            Levels[level.Name] = level.Id;
        }
    }

    public Task Discount(SaveOperationsEmployeeDiscountsRequest request, string step, CancellationToken ct) =>
        _steps.Use<SaveOperationsEmployeeDiscountsUseCase>(async useCase => OperationsTrainingSteps.Ok(await useCase.ExecuteAsync(_steps.As(Manager), request, ct), step));

    private static IReadOnlyList<OperationsRateBand> Bands(params (decimal From, OperationsBandKind Kind, decimal Amount)[] bands) =>
        bands.Select(band => new OperationsRateBand(band.From, band.Kind, band.Amount)).ToList();
}
