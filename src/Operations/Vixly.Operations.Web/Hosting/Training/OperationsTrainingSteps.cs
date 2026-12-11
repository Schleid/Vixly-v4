using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Receiving;
using Vixly.Operations.Application.Settings;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.Shipments;
using Vixly.Operations.Application.UseCases.Arrivals.FinishOperationsArrival;
using Vixly.Operations.Application.UseCases.Arrivals.RecordOperationsCustoms;
using Vixly.Operations.Application.UseCases.Arrivals.ScanOperationsArrival;
using Vixly.Operations.Application.UseCases.Billing.DecideOperationsCredit;
using Vixly.Operations.Application.UseCases.Billing.RequestOperationsCompanyUse;
using Vixly.Operations.Application.UseCases.Billing.RequestOperationsCredit;
using Vixly.Operations.Application.UseCases.Bundles.CloseOperationsBundle;
using Vixly.Operations.Application.UseCases.Bundles.CreateOperationsBundle;
using Vixly.Operations.Application.UseCases.Bundles.ScanIntoOperationsBundle;
using Vixly.Operations.Application.UseCases.Cashier.BillOperationsAccount;
using Vixly.Operations.Application.UseCases.Cashier.CheckOperationsPayment;
using Vixly.Operations.Application.UseCases.Cashier.OpenOperationsCashDrawer;
using Vixly.Operations.Application.UseCases.Cashier.TakeOperationsPayment;
using Vixly.Operations.Application.UseCases.Counter.AddOperationsCounterParcel;
using Vixly.Operations.Application.UseCases.Counter.CreateOperationsCounterShipment;
using Vixly.Operations.Application.UseCases.Dispatch.AddBundleToOperationsDispatch;
using Vixly.Operations.Application.UseCases.Dispatch.AddOperationsDispatchLeg;
using Vixly.Operations.Application.UseCases.Dispatch.ArriveOperationsDispatchLeg;
using Vixly.Operations.Application.UseCases.Dispatch.CloseOperationsDispatch;
using Vixly.Operations.Application.UseCases.Dispatch.CreateOperationsDispatch;
using Vixly.Operations.Application.UseCases.Dispatch.DepartOperationsDispatchLeg;
using Vixly.Operations.Application.UseCases.Pickup.ReleaseOperationsPickup;
using Vixly.Operations.Application.UseCases.Receiving.CheckOperationsParcel;
using Vixly.Operations.Application.UseCases.Receiving.CloseOperationsDelivery;
using Vixly.Operations.Application.UseCases.Receiving.CreateMyOperationsPreAlert;
using Vixly.Operations.Application.UseCases.Receiving.OpenOperationsDelivery;
using Vixly.Operations.Application.UseCases.Receiving.PutAwayOperationsParcel;
using Vixly.Operations.Application.UseCases.Receiving.ScanOperationsParcel;
using Vixly.Operations.Application.UseCases.Shipments.CreateMyOperationsShipment;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Dispatch;
using Vixly.Operations.Domain.Identity;
using Vixly.Operations.Domain.Pickup;
using Vixly.Operations.Domain.Receiving;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Shared.Kernel.Errors;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingSteps.cs
//
// PURPOSE:
// The training story's actions (owner, 2026-11-06, T-1): each one a real use case, done by the fictional person whose job it is.
//
// RESPONSIBILITIES:
// - Add the fictional staff and customers (T-7)
// - Run the front desk, cashier, dock, bundles, dispatch, arrival and pickup steps the story needs
// - Stop at the first refusal, naming the step and the reason
//
// IMPORTANT NOTES:
// - A fresh scope per step, in the company, as each request of a real day would have
// - The fictional people get a random password nobody is told; three portal customers get one shown once (OperationsTrainingDesk)
// - Emails end in .invalid, so nothing is ever sent (T-6)
// =========================================================
public sealed class OperationsTrainingSteps
{
    public const string Domain = "training.invalid";

    private readonly IServiceScopeFactory _scopes;

    private readonly TimeProvider _clock;

    private readonly Dictionary<string, Guid> _people = new(StringComparer.Ordinal);

    private readonly Dictionary<string, Guid> _sessions = new(StringComparer.Ordinal);

    public OperationsTrainingSteps(IServiceScopeFactory scopes, TimeProvider clock, Guid tenantId, string slug, string? website = null)
    {
        _scopes = scopes ?? throw new ArgumentNullException(nameof(scopes));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        Tenant = tenantId;
        Slug = slug ?? throw new ArgumentNullException(nameof(slug));
        Website = string.IsNullOrWhiteSpace(website) ? null : website.Trim();
    }

    public Guid Tenant { get; }

    public string Slug { get; }

    // The company's own address, as the administrator who started the load reached it: the starting texts name it (owner, 2026-12-03).
    public string? Website { get; }

    public DateTimeOffset UtcNow => _clock.GetUtcNow();

    public DateOnly Today => DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);

    // =====================================================
    // PEOPLE
    // =====================================================

    // A fictional staff member with a standard role, company-wide, and a random password nobody is told (T-7).
    public Task<Guid> StaffAsync(string key, string name, string? roleTemplate, CancellationToken ct) =>
        WithAsync(async services =>
        {
            EmailAddress email = EmailAddress.Create(key + "@" + Domain);
            IOperationsUserRepository users = services.GetRequiredService<IOperationsUserRepository>();
            IOperationsRoleRepository roles = services.GetRequiredService<IOperationsRoleRepository>();
            DateTimeOffset utcNow = _clock.GetUtcNow();

            if (await users.FindByEmailAsync(email, ct) is { } existing)
            {
                return _people[key] = existing.Id;
            }

            IReadOnlyList<OperationsRole> all = await roles.ListAsync(ct);
            OperationsRole role = roleTemplate is null
                ? await roles.FindAdministratorAsync(ct) ?? Added(roles, OperationsRole.CreateAdministrator(Tenant, utcNow))
                : all.FirstOrDefault(item => item.TemplateKey == roleTemplate)
                    ?? Added(roles, OperationsRole.Create(Tenant, Title(roleTemplate), OperationsStandardRoles.All.Single(item => item.Key == roleTemplate).Permissions, utcNow, roleTemplate));
            OperationsUser user = OperationsUser.InviteStaff(Tenant, name, email, LanguageCode.En, utcNow);
            user.SetAdministrator(role.IsAdministrator, utcNow);
            user.AcceptInvitation(services.GetRequiredService<IOperationsPasswordHasher>().Hash(Secret()), utcNow);

            // A second factor, like every real member of staff; its secret is random and nobody is told (T-7).
            {
                user.BeginAuthenticatorEnrolment(services.GetRequiredService<IDataProtectionProvider>()
                    .CreateProtector(Vixly.Operations.Infrastructure.Security.TotpOperationsAuthenticatorCodes.ProtectorPurpose).Protect(Secret().Replace("=", string.Empty, StringComparison.Ordinal)), utcNow);
                user.ConfirmAuthenticatorApp(utcNow.ToUnixTimeSeconds() / 30 - 2, utcNow);
            }
            users.Add(user);
            roles.Add(OperationsRoleGrant.Grant(Tenant, user.Id, role.Id, OperationsRoleScope.Tenant, null, null, utcNow));
            Ok(await services.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(ct), null, "staff " + key);
            return _people[key] = user.Id;
        });

    public Guid Person(string key) => _people[key];

    // A partner's agent at the warehouse the partner runs (Slice 7 step 4): no role of the company, the partner's rights only, and no password anybody is told (T-7).
    public Task<Guid> PartnerAgentAsync(string key, string name, Guid warehouse, CancellationToken ct) =>
        WithAsync(async services =>
        {
            EmailAddress email = EmailAddress.Create(key + "@" + Domain);
            IOperationsUserRepository users = services.GetRequiredService<IOperationsUserRepository>();
            DateTimeOffset utcNow = _clock.GetUtcNow();

            if (await users.FindByEmailAsync(email, ct) is { } existing)
            {
                return _people[key] = existing.Id;
            }

            OperationsUser user = OperationsUser.InvitePartnerAgent(Tenant, name, email, LanguageCode.En, warehouse, utcNow);
            user.AcceptInvitation(services.GetRequiredService<IOperationsPasswordHasher>().Hash(Secret()), utcNow);
            users.Add(user);
            Ok(await services.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(ct), null, "partner agent " + key);
            return _people[key] = user.Id;
        });

    // A company's own role on top of the standard one (for example who may send company shipments).
    public Task ExtraRoleAsync(string key, string name, IReadOnlyList<string> permissions, CancellationToken ct) =>
        WithAsync(async services =>
        {
            IOperationsRoleRepository roles = services.GetRequiredService<IOperationsRoleRepository>();
            DateTimeOffset utcNow = _clock.GetUtcNow();
            OperationsRole role = (await roles.ListAsync(ct)).FirstOrDefault(item => item.Name == name) ?? Added(roles, OperationsRole.Create(Tenant, name, permissions, utcNow));
            roles.Add(OperationsRoleGrant.Grant(Tenant, _people[key], role.Id, OperationsRoleScope.Tenant, null, null, utcNow));
            Ok(await services.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(ct), null, "role " + name);
            return true;
        });

    // Signed in as this fictional person, as a real request of theirs would be (with their session when they have just confirmed a second factor).
    public OperationsAuthorizationContext As(string key) =>
        OperationsAuthorizationContext.ForTenant(Tenant).WithUser(_people[key], _sessions.TryGetValue(key, out Guid session) ? session : Guid.NewGuid());

    // A session whose second factor was confirmed now: what a sensitive setting asks for (step-up). Its token is random and never given out.
    public Task SteppedUpAsync(string key, CancellationToken ct) =>
        WithAsync(async services =>
        {
            DateTimeOffset utcNow = _clock.GetUtcNow();
            Vixly.Operations.Domain.Identity.OperationsUserSession session = Vixly.Operations.Domain.Identity.OperationsUserSession.Start(Tenant, _people[key], Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Guid.NewGuid().ToByteArray())).ToLowerInvariant(), null, "Training data",
                false, utcNow);
            session.ConfirmSecondFactor(utcNow);
            services.GetRequiredService<IOperationsSessionRepository>().Add(session);
            Ok(await services.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(ct), null, "session " + key);
            _sessions[key] = session.Id;
            return true;
        });

    // An active customer with a code. Without a password given, a random one nobody is told: they cannot sign in.
    public Task<(Guid Id, string Code)> CustomerAsync(string first, string last, string? company, string mailbox, string phone, string? password, CancellationToken ct) =>
        WithAsync(async services =>
        {
            EmailAddress email = EmailAddress.Create(mailbox + "@" + Domain);
            IOperationsCustomerRepository customers = services.GetRequiredService<IOperationsCustomerRepository>();
            DateTimeOffset utcNow = _clock.GetUtcNow();
            OperationsCustomer customer = OperationsCustomer.SignUp(Tenant, first, last, company, email, phone, LanguageCode.En,
                services.GetRequiredService<IOperationsPasswordHasher>().Hash(password ?? Secret()), utcNow);
            customer.ConfirmEmail(await services.GetRequiredService<OperationsNumbering>().NextCustomerCodeAsync(ct), utcNow);
            customers.Add(customer);
            Ok(await services.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(ct), null, "customer " + mailbox);
            return (customer.Id, customer.Code!);
        });

    public Task<string> SessionAsync(Guid customerId, CancellationToken ct) =>
        WithAsync(async services =>
        {
            OperationsCustomer customer = (await services.GetRequiredService<IOperationsCustomerRepository>().GetAsync(customerId, ct))!;
            string token = services.GetRequiredService<OperationsCustomerAccounts>().StartSession(customer, _clock.GetUtcNow());
            Ok(await services.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(ct), null, "session");
            return token;
        });

    // =====================================================
    // THE CUSTOMER'S SIDE (portal)
    // =====================================================
    public Task<Guid> PreAlertAsync(string session, Guid warehouse, string carrier, string tracking, string store, string contents, decimal value, DateOnly expected,
        CancellationToken ct) =>
        Use<CreateMyOperationsPreAlertUseCase, Guid>(async useCase =>
        {
            CreateMyOperationsPreAlertResponse response = await useCase.ExecuteAsync(OperationsAuthorizationContext.ForTenant(Tenant), new CreateMyOperationsPreAlertRequest
            {
                SessionToken = session, WarehouseId = warehouse, Carrier = carrier, TrackingNumber = tracking, Store = store, Contents = contents, DeclaredValue = value,
                ExpectedDate = expected
            }, ct);
            Ok(response.Succeeded, response.Error, "pre-alert " + tracking);
            return response.PreAlertId;
        });

    public Task<Guid> PortalShipmentAsync(string session, Guid origin, OperationsShipmentDraft draft, IReadOnlyList<Guid> preAlerts, CancellationToken ct) =>
        Use<CreateMyOperationsShipmentUseCase, Guid>(async useCase =>
        {
            CreateMyOperationsShipmentResponse response = await useCase.ExecuteAsync(OperationsAuthorizationContext.ForTenant(Tenant), new CreateMyOperationsShipmentRequest
            {
                SessionToken = session, OriginWarehouseId = origin, Instructions = draft with { ParcelCount = draft.ParcelCount ?? Math.Max(1, preAlerts.Count) },
                PreAlertIds = preAlerts, RequestKey = Key()
            }, ct);
            Ok(response.Succeeded, response.Error, "portal shipment for " + draft.RecipientName);
            return response.ShipmentId;
        });

    // =====================================================
    // THE COUNTER AND THE CASHIER
    // =====================================================
    public Task<Guid> CounterShipmentAsync(string clerk, Guid customer, Guid origin, OperationsShipmentDraft draft, int parcels, CancellationToken ct) =>
        Use<CreateOperationsCounterShipmentUseCase, Guid>(async useCase =>
        {
            CreateOperationsCounterShipmentResponse response = await useCase.ExecuteAsync(As(clerk), new CreateOperationsCounterShipmentRequest
            {
                CustomerId = customer, WarehouseId = origin, Draft = draft, ParcelCount = parcels, RequestKey = Key()
            }, ct);
            Ok(response.Succeeded, response.Error, "counter shipment for " + draft.RecipientName);
            return response.ShipmentId;
        });

    public Task CounterParcelAsync(string clerk, Guid shipment, decimal weight, decimal length, decimal width, decimal height, string contents, decimal value, CancellationToken ct) =>
        Use<AddOperationsCounterParcelUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(clerk), new AddOperationsCounterParcelRequest
        {
            ShipmentId = shipment, Weight = weight, Length = length, Width = width, Height = height, Contents = contents, Value = value, CommandKey = Key()
        }, ct), "parcel " + contents));

    public Task<Guid> DrawerAsync(string cashier, Guid warehouse, decimal start, CancellationToken ct) =>
        Use<OpenOperationsCashDrawerUseCase, Guid>(async useCase =>
        {
            OpenOperationsCashDrawerResponse response = await useCase.ExecuteAsync(As(cashier), new OpenOperationsCashDrawerRequest { WarehouseId = warehouse, Float = start }, ct);
            Ok(response.Succeeded, response.Error, "open drawer");
            return response.DrawerId;
        });

    public Task<Guid> PayAsync(string cashier, Guid invoice, CancellationToken ct, params OperationsTenderDraft[] tenders) =>
        Use<TakeOperationsPaymentUseCase, Guid>(async useCase =>
        {
            TakeOperationsPaymentResponse response = await useCase.ExecuteAsync(As(cashier), new TakeOperationsPaymentRequest
            {
                InvoiceId = invoice, Tenders = tenders, ZelleTermsAccepted = tenders.Any(tender => tender.Method == OperationsPaymentMethod.Zelle), RequestKey = Guid.NewGuid()
            }, ct);
            Ok(response.Succeeded, response.Error, "payment");
            return response.PaymentId;
        });

    public Task BillAccountAsync(string cashier, Guid invoice, CancellationToken ct) =>
        Use<BillOperationsAccountUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(cashier), new BillOperationsAccountRequest { InvoiceId = invoice }, ct), "bill account"));

    public Task ConfirmAsync(string finance, Guid payment, CancellationToken ct) =>
        WithAsync(async services =>
        {
            OperationsPayment row = await services.GetRequiredService<OperationsDbContext>().Payments.AsNoTracking().Include(item => item.Tenders).SingleAsync(item => item.Id == payment, ct);
            CheckOperationsPaymentResponse response = await services.GetRequiredService<CheckOperationsPaymentUseCase>().ExecuteAsync(As(finance), new CheckOperationsPaymentRequest
            {
                PaymentId = payment, TenderId = row.Tenders.First().Id, Received = true, Note = "Seen on the bank statement.", PortalSlug = Slug
            }, ct);
            Ok(response.Succeeded, response.Error, "confirm payment");
            return true;
        });

    public Task<Guid> CreditAsync(string cashier, Guid invoice, bool isVoid, string reason, CancellationToken ct, decimal? part = null) =>
        WithAsync(async services =>
        {
            Vixly.Operations.Domain.Billing.OperationsInvoice row = await services.GetRequiredService<OperationsDbContext>().Invoices.AsNoTracking().Include(item => item.Lines).SingleAsync(item => item.Id == invoice, ct);
            RequestOperationsCreditResponse response = await services.GetRequiredService<RequestOperationsCreditUseCase>().ExecuteAsync(As(cashier), new RequestOperationsCreditRequest
            {
                InvoiceId = invoice, Void = isVoid, Reason = reason, RequestKey = Guid.NewGuid(),
                Amounts = isVoid ? new Dictionary<Guid, decimal>() : new Dictionary<Guid, decimal> { [row.Lines.First().Id] = part ?? Math.Round(row.Lines.First().Amount / 2m, 2) }
            }, ct);
            Ok(response.Succeeded, response.Error, "credit request");
            return response.CreditNoteId;
        });

    public Task DecideCreditAsync(string approver, Guid note, bool approve, CancellationToken ct) =>
        Use<DecideOperationsCreditUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(approver),
            new DecideOperationsCreditRequest { CreditNoteId = note, Approve = approve, Note = approve ? "Checked with the customer." : null }, ct), "decide credit"));

    public Task CompanyUseAsync(string clerk, Guid shipment, string reason, CancellationToken ct) =>
        Use<RequestOperationsCompanyUseUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(clerk),
            new RequestOperationsCompanyUseRequest { ShipmentId = shipment, Reason = reason, RequestKey = Guid.NewGuid() }, ct), "company use"));

    public Task<Guid> InvoiceOfAsync(Guid shipment, CancellationToken ct) =>
        Query(context => context.Invoices.AsNoTracking().Where(item => item.ShipmentId == shipment).Select(item => item.Id).SingleAsync(ct));

    public Task<Vixly.Operations.Domain.Billing.OperationsInvoice> InvoiceAsync(Guid invoice, CancellationToken ct) =>
        Query(context => context.Invoices.AsNoTracking().SingleAsync(item => item.Id == invoice, ct));

    // =====================================================
    // THE DOCK
    // =====================================================
    public async Task<(Guid Delivery, Dictionary<string, Guid> Parcels)> DockAsync(string worker, Guid warehouse, string carrier, IReadOnlyList<string> barcodes, CancellationToken ct)
    {
        Guid delivery = await Use<OpenOperationsDeliveryUseCase, Guid>(async useCase =>
        {
            OpenOperationsDeliveryResponse response = await useCase.ExecuteAsync(As(worker),
                new OpenOperationsDeliveryRequest { WarehouseId = warehouse, Carrier = carrier, CommandKey = Key() }, ct);
            Ok(response.Succeeded, response.Error, "open delivery " + carrier);
            return response.DeliveryId;
        });
        Dictionary<string, Guid> parcels = new(StringComparer.Ordinal);

        foreach (string barcode in barcodes)
        {
            parcels[barcode] = await Use<ScanOperationsParcelUseCase, Guid>(async useCase =>
            {
                ScanOperationsParcelResponse response = await useCase.ExecuteAsync(As(worker),
                    new ScanOperationsParcelRequest { DeliveryId = delivery, Barcode = barcode, ScanKey = Key(), PortalSlug = Slug }, ct);
                Ok(response.Succeeded, response.Error, "scan " + barcode);
                return response.ParcelId;
            });
        }

        return (delivery, parcels);
    }

    public Task CloseDockAsync(string worker, Guid delivery, CancellationToken ct) =>
        Use<CloseOperationsDeliveryUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(worker), new CloseOperationsDeliveryRequest { DeliveryId = delivery }, ct), "close delivery"));

    public Task CheckAsync(string worker, Guid parcel, string condition, decimal weight, decimal length, decimal width, decimal height, CancellationToken ct, string? flag = null) =>
        Use<CheckOperationsParcelUseCase>(async useCase =>
        {
            List<OperationsParcelPhotoUpload> photos = new()
            {
                new OperationsParcelPhotoUpload("package", OperationsDemoScenario.Png(0xB8, 0x8B, 0x5A)), new OperationsParcelPhotoUpload("label", OperationsDemoScenario.Png(0xF2, 0xF2, 0xF2))
            };

            if (condition != "intact")
            {
                photos.Add(new OperationsParcelPhotoUpload("damage", OperationsDemoScenario.Png(0x8E, 0x3B, 0x2F)));
            }

            Ok(await useCase.ExecuteAsync(As(worker), new CheckOperationsParcelRequest
            {
                ParcelId = parcel, Condition = condition, Weight = weight, Length = length, Width = width, Height = height, Photos = photos, CommandKey = Key(),
                Flag = flag is not null, FlagReason = flag
            }, ct), "check");
        });

    public Task ShelveAsync(string worker, Guid parcel, Guid shelf, CancellationToken ct) =>
        Use<PutAwayOperationsParcelUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(worker),
            new PutAwayOperationsParcelRequest { ParcelId = parcel, StorageLocationId = shelf, CommandKey = Key() }, ct), "put away"));

    // =====================================================
    // BUNDLES AND DISPATCHES
    // =====================================================
    public Task<Guid> BundleAsync(string manager, Guid warehouse, Guid destination, bool hubArea, CancellationToken ct) =>
        Use<CreateOperationsBundleUseCase, Guid>(async useCase =>
        {
            CreateOperationsBundleResponse response = await useCase.ExecuteAsync(As(manager), new CreateOperationsBundleRequest
            {
                WarehouseId = warehouse, DestinationWarehouseId = destination, HubArea = hubArea, ServiceCode = "air_standard", Basis = Vixly.Operations.Domain.Bundles.OperationsBundleBasis.Free,
                RequestKey = Guid.NewGuid()
            }, ct);
            Ok(response.Succeeded, response.Error, "bundle");
            return response.BundleId;
        });

    public Task IntoBundleAsync(string worker, Guid bundle, string code, CancellationToken ct) =>
        Use<ScanIntoOperationsBundleUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(worker),
            new ScanIntoOperationsBundleRequest { BundleId = bundle, Code = code, ScanKey = Guid.NewGuid() }, ct), "into bundle " + code));

    // A scan the bundle is meant to refuse: the refusal is the lesson, so it is not an error here.
    public Task<Error?> RefusedIntoBundleAsync(string worker, Guid bundle, string code, CancellationToken ct) =>
        Use<ScanIntoOperationsBundleUseCase, Error?>(async useCase =>
            (await useCase.ExecuteAsync(As(worker), new ScanIntoOperationsBundleRequest { BundleId = bundle, Code = code, ScanKey = Guid.NewGuid() }, ct)).Error);

    public Task CloseBundleAsync(string worker, Guid bundle, decimal weight, CancellationToken ct) =>
        Use<CloseOperationsBundleUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(worker),
            new CloseOperationsBundleRequest { BundleId = bundle, Weight = weight, Length = 60m, Width = 40m, Height = 40m }, ct), "close bundle"));

    public Task<string> BundleNumberAsync(Guid bundle, CancellationToken ct) =>
        Query(context => context.Bundles.AsNoTracking().Where(item => item.Id == bundle).Select(item => item.Number).SingleAsync(ct));

    public Task<List<(Guid Id, string Number)>> ParcelsOfAsync(Guid shipment, CancellationToken ct) =>
        Query(async context => (await context.Parcels.AsNoTracking().Where(item => item.ShipmentId == shipment).OrderBy(item => item.Number)
            .Select(item => new { item.Id, item.Number }).ToListAsync(ct)).Select(item => (item.Id, item.Number!)).ToList());

    // A dispatch with its bundles and one flight leg, closed; departed and landed when the story says so.
    public async Task<(Guid Dispatch, Guid Leg)> DispatchAsync(string manager, Guid origin, Guid destination, Guid carrier, string flight, IReadOnlyList<Guid> bundles, CancellationToken ct)
    {
        Guid dispatch = await Use<CreateOperationsDispatchUseCase, Guid>(async useCase =>
        {
            CreateOperationsDispatchResponse response = await useCase.ExecuteAsync(As(manager), new CreateOperationsDispatchRequest
            {
                WarehouseId = origin, DestinationWarehouseId = destination, ServiceCode = "air_standard", RequestKey = Guid.NewGuid()
            }, ct);
            Ok(response.Succeeded, response.Error, "dispatch");
            return response.DispatchId;
        });

        foreach (Guid bundle in bundles)
        {
            await Use<AddBundleToOperationsDispatchUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(manager),
                new AddBundleToOperationsDispatchRequest { DispatchId = dispatch, BundleId = bundle }, ct), "bundle on dispatch"));
        }

        Guid leg = await Use<AddOperationsDispatchLegUseCase, Guid>(async useCase =>
        {
            AddOperationsDispatchLegResponse response = await useCase.ExecuteAsync(As(manager), new AddOperationsDispatchLegRequest
            {
                DispatchId = dispatch, Kind = OperationsCarrierKind.Air, CarrierId = carrier, From = "FLL", To = "CYA", Reference = flight, RequestKey = Guid.NewGuid()
            }, ct);
            Ok(response.Succeeded, response.Error, "leg");
            return response.LegId;
        });
        await Use<CloseOperationsDispatchUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(manager), new CloseOperationsDispatchRequest { DispatchId = dispatch }, ct), "close dispatch"));
        return (dispatch, leg);
    }

    public Task DepartAsync(string manager, Guid dispatch, Guid leg, CancellationToken ct) =>
        Use<DepartOperationsDispatchLegUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(manager),
            new DepartOperationsDispatchLegRequest { DispatchId = dispatch, LegId = leg }, ct), "depart"));

    public Task LandAsync(string manager, Guid dispatch, Guid leg, CancellationToken ct) =>
        Use<ArriveOperationsDispatchLegUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(manager),
            new ArriveOperationsDispatchLegRequest { DispatchId = dispatch, LegId = leg }, ct), "land"));

    // =====================================================
    // ARRIVAL, CUSTOMS AND PICKUP
    // =====================================================
    public Task ArrivalScanAsync(string worker, Guid dispatch, Guid warehouse, string code, CancellationToken ct) =>
        Use<ScanOperationsArrivalUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(worker),
            new ScanOperationsArrivalRequest { DispatchId = dispatch, WarehouseId = warehouse, Code = code, PortalSlug = Slug }, ct), "arrival scan " + code));

    public Task FinishArrivalAsync(string worker, Guid dispatch, Guid warehouse, CancellationToken ct) =>
        Use<FinishOperationsArrivalUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(worker),
            new FinishOperationsArrivalRequest { DispatchId = dispatch, WarehouseId = warehouse }, ct), "finish arrival"));

    public Task CustomsAsync(string worker, Guid dispatch, Guid warehouse, string step, string? message, CancellationToken ct) =>
        Use<RecordOperationsCustomsUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(worker), new RecordOperationsCustomsRequest
        {
            DispatchId = dispatch, WarehouseId = warehouse, Step = step, Message = message, RequestKey = Guid.NewGuid(), PortalSlug = Slug
        }, ct), "customs " + step));

    public Task ReleaseAsync(string worker, Guid shipment, Guid warehouse, OperationsPickupCollector collector, CancellationToken ct) =>
        Use<ReleaseOperationsPickupUseCase>(async useCase => Ok(await useCase.ExecuteAsync(As(worker), new ReleaseOperationsPickupRequest
        {
            ShipmentId = shipment, WarehouseId = warehouse, Collector = collector, IdKind = OperationsPickupIdKind.NationalId, IdLast = "4471",
            Signature = OperationsDemoScenario.Png(0xFF, 0xFF, 0xFF), RequestKey = Guid.NewGuid()
        }, ct), "release"));

    // =====================================================
    // PLUMBING
    // =====================================================
    public Task Use<TUseCase>(Func<TUseCase, Task> work)
        where TUseCase : notnull =>
        WithAsync<bool>(async services =>
        {
            await work(services.GetRequiredService<TUseCase>());
            return true;
        });

    public Task<T> Use<TUseCase, T>(Func<TUseCase, Task<T>> work)
        where TUseCase : notnull =>
        WithAsync(services => work(services.GetRequiredService<TUseCase>()));

    public Task<T> Query<T>(Func<OperationsDbContext, Task<T>> work) =>
        WithAsync(services => work(services.GetRequiredService<OperationsDbContext>()));

    public async Task<T> WithAsync<T>(Func<IServiceProvider, Task<T>> work)
    {
        await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(Tenant);
        return await work(scope.ServiceProvider);
    }

    public static void Ok(dynamic response, string step) => Ok((bool)response.Succeeded, (Error?)response.Error, step);

    public static void Ok(bool succeeded, Error? error, string step)
    {
        if (!succeeded)
        {
            throw new OperationsTrainingStopped(step, error?.Code ?? "not saved");
        }
    }

    public static string Key() => Guid.NewGuid().ToString("N");

    // A password nobody is told (T-7): 32 random bytes.
    public static string Secret() => Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));

    private static OperationsRole Added(IOperationsRoleRepository roles, OperationsRole role)
    {
        roles.Add(role);
        return role;
    }

    private static string Title(string template) => template switch
    {
        "counter_clerk" => "Counter clerk",
        "cashier" => "Cashier",
        "warehouse_worker" => "Warehouse worker",
        "warehouse_manager" => "Warehouse manager",
        "branch_manager" => "Branch manager",
        "driver" => "Driver",
        "support_agent" => "Support agent",
        "finance" => "Finance",
        "customer_service" => "Customer service",
        _ => "Security administrator"
    };
}
