using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OtpNet;
using Vixly.Contracts.Operations.Printing;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Receiving;
using Vixly.Operations.Domain.Arrivals;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Messaging;
using Vixly.Operations.Domain.Printing;
using Vixly.Operations.Domain.Receiving;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;
using Vixly.Operations.Infrastructure.Persistence;
using Vixly.Operations.Web.Hosting;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsParcelHttpTests.cs
//
// PURPOSE:
// Proves the dock, the inspection station, the label printers and the parcel pages over HTTP with a real database (Slice 3B, owner 2026-10-18).
//
// RESPONSIBILITIES:
// - Dock: carrier deliveries, one scan one label, repeats and reprints, the delivery receipt
// - Matching by pre-alert only; conflicts and unknown packages go to the unidentified queue, then assignment with a recorded check
// - Inspection station: condition, photos, weight and size, the random compliance draw
// - Printers and the print program: jobs queued by scans, reprints and tests, taken and finished with the program's key
// - Staff without these permissions see and do nothing
// - Slice 7: destination receiving: bundles then parcels, customs, ready for pickup, discrepancies, a hub and an onward dispatch
//
// IMPORTANT NOTES:
// - Needs VIXLY_TEST_SQL_SERVER
// - The scan app's calls carry the antiforgery token in a header, as ops-scan.js sends it
// - The customer email leaves through the outbox; the test runs the handler as the worker would
// =========================================================
public sealed partial class OperationsParcelHttpTests : IClassFixture<OperationsWebDatabase>, IAsyncLifetime
{
    private const string Password = "harbour lights at dawn";

    private readonly OperationsWebDatabase _database;

    private OperationsWebTestHost _host = null!;

    public OperationsParcelHttpTests(OperationsWebDatabase database)
    {
        _database = database;
    }

    public async Task InitializeAsync()
    {
        _host = await OperationsWebTestHost.StartAsync(_database.ConnectionString);
        _host.Devices.AutoApprove = true;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    // Owner, 2026-10-22 (parcel inventory, basic): what is on hand, oldest first, with totals; every move scanned, the package then the shelf.
    [SqlServerFact]
    public async Task OnHand_ListsWhatIsInTheWarehouse_AndTheMoveStationShelvesItByScan()
    {
        Guid tenant = NewTenant("shelfco", "Shelf Co");
        using CookieClient owner = await OwnerAsync("shelfco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana@example.com");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456770", "Shoes");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456771", "Books");
        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        string first = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456770")).GetProperty("number").GetString()!;
        string second = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456771")).GetProperty("number").GetString()!;
        (HttpResponseMessage _, string shelves) = await owner.GetAsync("/staff/locations/warehouse/" + warehouse + "/storage");
        await owner.PostAsync("/staff/locations/warehouse/" + warehouse + "/storage", shelves, ("code", "B-01"), ("zone", "storage"));

        // Both on hand, oldest first, without a shelf yet; the totals count them.
        (HttpResponseMessage listed, string onHand) = await owner.GetAsync("/staff/parcels/on-hand");
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.True(onHand.IndexOf(first, StringComparison.Ordinal) < onHand.IndexOf(second, StringComparison.Ordinal), "oldest first");
        Assert.Contains("Packages: 2 ·", onHand, StringComparison.Ordinal);
        Assert.Contains(anaCode, onHand, StringComparison.Ordinal);
        (HttpResponseMessage _, string unshelved) = await owner.GetAsync("/staff/parcels/on-hand?unshelved=true&warehouse=&zone=&days=");
        Assert.Contains("Packages: 2 ·", unshelved, StringComparison.Ordinal);

        // The move station: the package, then the shelf, each scan with Enter.
        (HttpResponseMessage _, string move) = await owner.GetAsync("/staff/parcels/move");
        (HttpResponseMessage _, string step2) = await owner.PostAsync("/staff/parcels/move", move, ("package", first.ToLowerInvariant()), ("key", NewKey()));
        Assert.Contains("value=\"" + first.ToLowerInvariant() + "\"", step2, StringComparison.Ordinal);
        string key = NewKey();
        (HttpResponseMessage _, string moved) = await owner.PostAsync("/staff/parcels/move", step2, ("package", first.ToLowerInvariant()), ("shelf", "b-01"), ("key", key));
        Assert.Contains(first + " is on shelf B-01.", moved, StringComparison.Ordinal);
        (HttpResponseMessage _, string unknownShelf) = await owner.PostAsync("/staff/parcels/move", step2, ("package", second), ("shelf", "Z-99"), ("key", NewKey()));
        Assert.DoesNotContain("is on shelf", unknownShelf, StringComparison.Ordinal);
        Assert.Contains("value=\"" + second + "\"", unknownShelf, StringComparison.Ordinal);

        // On the shelf now: one left without a shelf, and the shelf filter finds the other.
        (HttpResponseMessage _, string left) = await owner.GetAsync("/staff/parcels/on-hand?unshelved=true");
        Assert.True(left.Contains("Packages: 1 ·", StringComparison.Ordinal), Regex.Match(left, "data-totals=\"true\">(?<t>[^<]+)").Groups["t"].Value);
        Assert.Contains(second, left, StringComparison.Ordinal);
        Assert.DoesNotContain(">" + first + "<", left, StringComparison.Ordinal);
        (HttpResponseMessage _, string inStorage) = await owner.GetAsync("/staff/parcels/on-hand?zone=storage");
        Assert.Contains(">" + first + "<", inStorage, StringComparison.Ordinal);
        Assert.Contains("B-01", inStorage, StringComparison.Ordinal);
    }

    [SqlServerFact]
    public async Task Dock_ScansCarrierBarcodes_OneLabelPerScan_AndClosesTheDeliveryWithAReceipt()
    {
        Guid tenant = NewTenant("dockco", "Dock Co");
        using CookieClient owner = await OwnerAsync("dockco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana@example.com");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456784", "Two pairs of shoes");
        await PreAlertAsync(tenant, ana, "9400111899223397846256", "Vitamins");

        // The scan app may use the camera; it opens a delivery once, even when the button is pressed twice.
        (HttpResponseMessage page, string station) = await owner.GetAsync("/staff/scan?warehouse=" + warehouse);
        Assert.Contains("camera=(self)", page.Headers.GetValues("Permissions-Policy").Single(), StringComparison.Ordinal);
        Assert.Contains("data-warehouse=\"" + warehouse + "\"", station, StringComparison.Ordinal);
        string openKey = NewKey();
        (HttpResponseMessage opened, JsonElement delivery) = await owner.PostJsonAsync("/staff/scan/api/deliveries", station, new { warehouseId = warehouse, carrier = "UPS", key = openKey });
        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);
        Guid deliveryId = delivery.GetProperty("deliveryId").GetGuid();
        (HttpResponseMessage _, JsonElement again) = await owner.PostJsonAsync("/staff/scan/api/deliveries", station, new { warehouseId = warehouse, carrier = "UPS", key = openKey });
        Assert.Equal(deliveryId, again.GetProperty("deliveryId").GetGuid());
        (HttpResponseMessage noToken, JsonElement _) = await owner.PostJsonAsync("/staff/scan/api/deliveries", string.Empty, new { warehouseId = warehouse, carrier = "UPS", key = NewKey() });
        Assert.Equal(HttpStatusCode.BadRequest, noToken.StatusCode);

        // 1. The pre-alert matches: the customer's code comes back for the label, and the customer's declaration goes on the parcel.
        string scanKey = NewKey();
        JsonElement first = await ScanOkAsync(owner, station, deliveryId, "1z999aa1 0123 456784", scanKey);
        Assert.Equal("pre_alert", first.GetProperty("outcome").GetString());
        Assert.Equal(anaCode, first.GetProperty("customerCode").GetString());
        Assert.Matches("^PK\\d{8}$", first.GetProperty("number").GetString());
        Assert.False(first.GetProperty("queued").GetBoolean());
        Assert.Contains("<svg", first.GetProperty("barcode").GetString(), StringComparison.Ordinal);
        Guid parcel = first.GetProperty("parcelId").GetGuid();

        // The same scan sent twice (a retry, the offline queue) counts once; the package scanned again only prints its label again.
        JsonElement repeat = await ScanOkAsync(owner, station, deliveryId, "1Z999AA10123456784", scanKey);
        Assert.Equal("repeat", repeat.GetProperty("outcome").GetString());
        Assert.Equal(parcel, repeat.GetProperty("parcelId").GetGuid());
        JsonElement reprint = await ScanOkAsync(owner, station, deliveryId, "1Z999AA10123456784");
        Assert.Equal("reprint", reprint.GetProperty("outcome").GetString());
        Assert.Equal(parcel, reprint.GetProperty("parcelId").GetGuid());

        // 2. A USPS barcode with its ZIP prefix finds the number the customer announced.
        JsonElement usps = await ScanOkAsync(owner, station, deliveryId, "420331229400111899223397846256");
        Assert.Equal("pre_alert", usps.GetProperty("outcome").GetString());
        Guid second = usps.GetProperty("parcelId").GetGuid();

        // 3. Nothing announced: unidentified, and damage seen at the dock opens a hold at once.
        JsonElement unknown = await ScanOkAsync(owner, station, deliveryId, "TBA123456789000", damaged: true);
        Assert.Equal("unidentified", unknown.GetProperty("outcome").GetString());
        Assert.Equal(JsonValueKind.Null, unknown.GetProperty("customerCode").ValueKind);
        Guid orphan = unknown.GetProperty("parcelId").GetGuid();
        (HttpResponseMessage unreadable, JsonElement refused) = await ScanAsync(owner, station, deliveryId, "AB");
        Assert.Equal(HttpStatusCode.BadRequest, unreadable.StatusCode);
        Assert.Equal("This barcode is not a carrier tracking number.", refused.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, (await ScanAsync(owner, station, deliveryId, "42033122")).Response.StatusCode);

        // The parcel's own ID label scanned by mistake prints it again; it never becomes a parcel of its own.
        JsonElement ownLabel = await ScanOkAsync(owner, station, deliveryId, first.GetProperty("number").GetString()!);
        Assert.Equal("reprint", ownLabel.GetProperty("outcome").GetString());
        Assert.Equal(parcel, ownLabel.GetProperty("parcelId").GetGuid());

        (HttpResponseMessage _, string firstPage) = await owner.GetAsync("/staff/parcels/" + parcel);
        Assert.Contains("1Z999AA10123456784", firstPage, StringComparison.Ordinal);
        Assert.Contains("Two pairs of shoes", firstPage, StringComparison.Ordinal);
        Assert.Contains("Pre-alerted by the customer", firstPage, StringComparison.Ordinal);
        Assert.Contains("Received at WH1", firstPage, StringComparison.Ordinal);
        Assert.DoesNotContain("On hold", firstPage, StringComparison.Ordinal);

        // Staff read where the shipment goes, as the customer wrote it (owner, 2026-10-18).
        Assert.Contains("Where the shipment goes", firstPage, StringComparison.Ordinal);
        Assert.Contains("12 Rue Capois, Port-au-Prince, HT", firstPage, StringComparison.Ordinal);
        Assert.Contains("Ana Pierre · <a href=\"tel:+50937123456\" class=\"ops-phone-link\">+509 3712-3456</a>", firstPage, StringComparison.Ordinal);
        (HttpResponseMessage _, string secondPage) = await owner.GetAsync("/staff/parcels/" + second);
        Assert.Contains("9400111899223397846256", secondPage, StringComparison.Ordinal);
        Assert.Contains("Vitamins", secondPage, StringComparison.Ordinal);

        // The email leaves through the outbox: "your package arrived", with the link to the package.
        await DispatchAsync(parcel);
        OperationsCustomerMail mail = Assert.Single(_host.CustomerMailer.Sent, item => item.ToAddress == "ana@example.com");
        Assert.Equal(OperationsCustomerMailKind.ParcelReceived, mail.Kind);
        Assert.EndsWith("/customer/packages/" + parcel, mail.Link, StringComparison.Ordinal);

        // Closing the delivery gives the receipt for the driver: three pieces, one damaged. Closing twice gives the same receipt.
        (HttpResponseMessage closed, JsonElement receipt) = await owner.PostJsonAsync("/staff/scan/api/deliveries/" + deliveryId + "/close", station, new { });
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Guid receiptId = receipt.GetProperty("receiptId").GetGuid();
        string receiptNumber = receipt.GetProperty("number").GetString()!;
        (HttpResponseMessage _, JsonElement closedAgain) = await owner.PostJsonAsync("/staff/scan/api/deliveries/" + deliveryId + "/close", station, new { });
        Assert.Equal(receiptId, closedAgain.GetProperty("receiptId").GetGuid());
        HttpResponseMessage pdf = (await owner.GetAsync(receipt.GetProperty("url").GetString()!)).Response;
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString(await pdf.Content.ReadAsByteArrayAsync())[..4], StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsWarehouseReceipt stored = await context.WarehouseReceipts.SingleAsync(item => item.DeliveryId == deliveryId);
            Assert.Equal(3, stored.PieceCount);
            Assert.Equal(1, stored.DamagedCount);
        }

        // A closed delivery takes no new package, but a package already here still gets its label again.
        (HttpResponseMessage late, JsonElement lateError) = await ScanAsync(owner, station, deliveryId, "TBA555666777888");
        Assert.Equal(HttpStatusCode.BadRequest, late.StatusCode);
        Assert.Equal("This delivery is closed. Open a new one to keep scanning.", lateError.GetProperty("message").GetString());
        Assert.Equal("reprint", (await ScanOkAsync(owner, station, deliveryId, "1Z999AA10123456784")).GetProperty("outcome").GetString());

        (HttpResponseMessage receivingResponse, string receiving) = await owner.GetAsync("/staff/receiving");
        Assert.Contains("camera=()", receivingResponse.Headers.GetValues("Permissions-Policy").Single(), StringComparison.Ordinal);
        Assert.Contains(receiptNumber, receiving, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/receipts/" + receiptId + "\"", receiving, StringComparison.Ordinal);

        // The unidentified queue and search; the damaged package is on hold.
        (HttpResponseMessage _, string orphanPage) = await owner.GetAsync("/staff/parcels/" + orphan);
        Assert.Contains("On hold: Damaged", orphanPage, StringComparison.Ordinal);
        Assert.DoesNotContain("Where the shipment goes", orphanPage, StringComparison.Ordinal);
        (HttpResponseMessage _, string queue) = await owner.GetAsync("/staff/parcels/unidentified");
        Assert.Contains("TBA123456789000", queue, StringComparison.Ordinal);
        Assert.DoesNotContain("1Z999AA10123456784", queue, StringComparison.Ordinal);
        (HttpResponseMessage _, string search) = await owner.GetAsync("/staff/parcels?search=" + anaCode);
        Assert.Contains("1Z999AA10123456784", search, StringComparison.Ordinal);
        Assert.DoesNotContain("TBA123456789000", search, StringComparison.Ordinal);

        // Assigned only with what the customer proved, recorded in the history.
        (HttpResponseMessage _, string unproved) = await owner.PostAsync("/staff/parcels/" + orphan + "/assign", orphanPage, ("customer", anaCode), ("key", NewKey()));
        Assert.Contains("Choose what the customer gave", unproved, StringComparison.Ordinal);
        (HttpResponseMessage assigned, string _) = await owner.PostAsync("/staff/parcels/" + orphan + "/assign", orphanPage, ("customer", anaCode), ("verifiedBy", "order_number"), ("key", NewKey()));
        Assert.Equal("/staff/parcels/" + orphan + "?done=assigned", assigned.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string assignedPage) = await owner.GetAsync("/staff/parcels/" + orphan + "?done=assigned");
        Assert.Contains("Assigned to customer " + anaCode, assignedPage, StringComparison.Ordinal);
        Assert.Contains("Hold released: Unidentified", assignedPage, StringComparison.Ordinal);
        Assert.Contains("On hold: Waiting for the customer's information", assignedPage, StringComparison.Ordinal);

        // The two announced packages joined the shipment Ana announced them in; the one assigned later waits in a shipment without instructions (D-R1; owner, 2026-10-18).
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Guid? announcedIn = (await context.PreAlerts.FirstAsync(item => item.CustomerId == ana)).ShipmentId;
            Assert.Equal(announcedIn, (await context.Parcels.SingleAsync(item => item.Id == parcel)).ShipmentId);
            Assert.Equal(announcedIn, (await context.Parcels.SingleAsync(item => item.Id == second)).ShipmentId);
            Guid? waiting = (await context.Parcels.SingleAsync(item => item.Id == orphan)).ShipmentId;
            Assert.NotEqual(announcedIn, waiting);
            Assert.Null((await context.Shipments.SingleAsync(item => item.Id == waiting)).DestinationCountryCode);
            Assert.Equal(3, await context.Parcels.CountAsync(item => item.DeliveryId == deliveryId));
        }

        // The customer's page shows what is coming to them, never the street address of their mailbox (owner, 2026-10-18).
        await PreAlertAsync(tenant, ana, "TBA777888999000", "Headphones");
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync("/staff/customers/" + ana);
        Assert.Contains("Incoming packages", customerPage, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/parcels/" + parcel + "\"", customerPage, StringComparison.Ordinal);
        Assert.Contains("TBA777888999000", customerPage, StringComparison.Ordinal);
        Assert.Contains("Headphones", customerPage, StringComparison.Ordinal);
        Assert.DoesNotContain("8400 NW 25th St", customerPage, StringComparison.Ordinal);

        (HttpResponseMessage _, string history) = await owner.GetAsync("/staff/audit?area=receiving");
        Assert.Contains("ops.receiving.received", history, StringComparison.Ordinal);
    }

    // Slice 4D (owner, 2026-10-19): the dock puts a package in the shipment its pre-alert is in, never by guesswork; one whose pre-alert is in no
    // shipment waits for the customer. Staff see every pre-alert in the incoming list, and export it.
    [SqlServerFact]
    public async Task Dock_PlacesAPackageInItsPreAlertsShipment_OrLetsItWait_AndIncomingListsEveryPreAlert()
    {
        Guid tenant = NewTenant("inbound", "Inbound Co");
        using CookieClient owner = await OwnerAsync("inbound");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana@example.com");
        Guid second = Guid.Empty;
        Guid placed = Guid.Empty;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            IOperationsReceivingRepository receiving = scope.ServiceProvider.GetRequiredService<IOperationsReceivingRepository>();
            DateTimeOffset now = DateTimeOffset.UtcNow;
            Vixly.Operations.Domain.Shipments.OperationsShipment Shipment(string city) => Vixly.Operations.Domain.Shipments.OperationsShipment.Request(tenant, ana, warehouse,
                Vixly.Operations.Domain.Shipments.OperationsShipmentInstructions.HomeDelivery(OperationsPostalAddress.Create("1 Rue", null, city, null, null, "HT"), "Ana Pierre",
                    "+50937123456", Vixly.Operations.Domain.Shipments.OperationsShipmentOptions.None), now);
            Vixly.Operations.Domain.Shipments.OperationsShipment first = Shipment("Les Cayes");
            Vixly.Operations.Domain.Shipments.OperationsShipment other = Shipment("Jacmel");
            second = other.Id;
            receiving.Add(first);
            receiving.Add(other);
            OperationsPreAlert inOther = OperationsPreAlert.Announce(tenant, ana, warehouse, "UPS", "1Z999AA10123456788", "Shop", "Tape", 20m, "USD", DateOnly.FromDateTime(now.UtcDateTime), now);
            inOther.PlaceIn(other, now);
            placed = inOther.Id;
            receiving.Add(inOther);
            receiving.Add(OperationsPreAlert.Announce(tenant, ana, warehouse, "UPS", "1Z999AA10123456789", "Shop", "Boxes", 30m, "USD", null, now));
            receiving.Add(OperationsPreAlert.Announce(tenant, ana, warehouse, "FedEx", "123456789012", "Shop", "=HYPERLINK(\"x\")", 5m, "USD",
                DateOnly.FromDateTime(now.UtcDateTime).AddDays(-3), now));
            Assert.True(await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None));
        }

        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        Assert.Equal(anaCode, (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456788")).GetProperty("customerCode").GetString());
        Assert.Equal(anaCode, (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456789")).GetProperty("customerCode").GetString());

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsParcel tape = await context.Parcels.SingleAsync(item => item.CarrierTrackingNumber == "1Z999AA10123456788");
            OperationsParcel boxes = await context.Parcels.SingleAsync(item => item.CarrierTrackingNumber == "1Z999AA10123456789");
            Assert.Equal(second, tape.ShipmentId);
            Assert.False(tape.HoldReasons.HasFlag(OperationsHoldReasons.AwaitingShipment));
            Assert.True(boxes.HoldReasons.HasFlag(OperationsHoldReasons.AwaitingShipment));
            Assert.Equal("Boxes", boxes.DeclaredContents);
            Assert.False((await context.Shipments.SingleAsync(item => item.Id == boxes.ShipmentId)).HasInstructions);
        }

        (HttpResponseMessage _, string received) = await owner.GetAsync("/staff/parcels/incoming?view=received");
        Assert.Contains("1Z999AA10123456788", received, StringComparison.Ordinal);
        Assert.Contains("1Z999AA10123456789", received, StringComparison.Ordinal);
        Assert.DoesNotContain("123456789012", received, StringComparison.Ordinal);
        (HttpResponseMessage _, string overdue) = await owner.GetAsync("/staff/parcels/incoming?view=overdue");
        Assert.Contains("123456789012", overdue, StringComparison.Ordinal);
        Assert.Matches("<span>Past expected day</span>\\s*<span class=\"ops-status-chip__count\">1<", System.Net.WebUtility.HtmlDecode(overdue));
        Assert.Matches("<span>Received</span>\\s*<span class=\"ops-status-chip__count\">2<", System.Net.WebUtility.HtmlDecode(overdue));

        // The export: the same rows; a formula typed by a customer stays text.
        (HttpResponseMessage file, string csv) = await owner.GetAsync("/staff/parcels/incoming/export?view=all");
        Assert.True(file.IsSuccessStatusCode, file.StatusCode + " " + file.Headers.Location);
        Assert.Equal("text/csv", file.Content.Headers.ContentType?.MediaType);
        Assert.Contains("\"'=HYPERLINK(\"\"x\"\")\"", csv, StringComparison.Ordinal);
        Assert.Equal(4, csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.NotEqual(Guid.Empty, placed);
    }

    [SqlServerFact]
    public async Task OneNumberAnnouncedByTwoCustomers_LeavesTheParcelUnidentified()
    {
        Guid tenant = NewTenant("dispco", "Dispute Co");
        using CookieClient owner = await OwnerAsync("dispco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana@example.com");
        (Guid ben, string _) = await CustomerAsync(tenant, "ben@example.com");
        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "Amazon");

        // Nobody can take a neighbour's package by announcing its number too (review H1): a clerk checks first.
        await PreAlertAsync(tenant, ana, "TBA444333222", "Shoes");
        await PreAlertAsync(tenant, ben, "TBA444333222", "Shoes too");
        JsonElement two = await ScanOkAsync(owner, station, delivery, "TBA444333222");
        Assert.Equal("conflict", two.GetProperty("outcome").GetString());
        Assert.Equal(JsonValueKind.Null, two.GetProperty("customerCode").ValueKind);

        // One customer's announcement, even spelled with spaces, is that customer's package.
        await PreAlertAsync(tenant, ana, "TBA111222333", "Bag");
        JsonElement one = await ScanOkAsync(owner, station, delivery, "tba 111 222 333");
        Assert.Equal(anaCode, one.GetProperty("customerCode").GetString());

        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        Assert.Equal(1, await context.Parcels.CountAsync(item => item.CustomerId == null));
        Assert.Equal(2, await context.PreAlerts.CountAsync(item => item.Status == OperationsPreAlertStatus.Open));
    }

    [SqlServerFact]
    public async Task InspectionStation_ChecksCondition_Weighs_Measures_AndDrawsForCompliance()
    {
        Guid tenant = NewTenant("inspco", "Inspect Co");
        using CookieClient owner = await OwnerAsync("inspco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid lee, string code) = await CustomerAsync(tenant, "lee@example.com");
        await PreAlertAsync(tenant, lee, "1Z999AA10123456785", "Books");
        await PreAlertAsync(tenant, lee, "1Z999AA10123456786", "Lamp");
        await PreAlertAsync(tenant, lee, "1Z999AA10123456787", "Glasses");
        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        string number = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456785")).GetProperty("number").GetString()!;
        string drawn = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456786")).GetProperty("number").GetString()!;
        Guid broken = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456787")).GetProperty("parcelId").GetGuid();

        // The clerk scans the ID label (or the carrier barcode): the parcel, its customer and shipment are shown.
        (HttpResponseMessage _, string start) = await owner.GetAsync("/staff/inspection");
        Assert.Contains("name=\"code\"", start, StringComparison.Ordinal);
        (HttpResponseMessage found, string _) = await owner.GetAsync("/staff/inspection?code=" + number.ToLowerInvariant());
        string path = found.Headers.Location!.OriginalString;
        Guid parcel = Guid.Parse(path[^36..]);
        Assert.Equal(path, (await owner.GetAsync("/staff/inspection?code=1Z999AA10123456785")).Response.Headers.Location?.OriginalString);
        Assert.Equal(path, (await owner.GetAsync("/staff/inspection?code=" + Uri.EscapeDataString("]C1" + number))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string missing) = await owner.GetAsync("/staff/inspection?code=PK00000000");
        Assert.Contains("role=\"alert\"", missing, StringComparison.Ordinal);

        (HttpResponseMessage _, string form) = await owner.GetAsync(path);
        Assert.Contains(code, form, StringComparison.Ordinal);
        Assert.Contains("Books", form, StringComparison.Ordinal);
        Assert.Contains(drawn, form, StringComparison.Ordinal);

        // A photo of the package is required the first time; one of the label alone is not enough.
        (HttpResponseMessage _, string noPhoto) = await CheckAsync(owner, path, form, "intact", new[] { "photo_label" });
        Assert.Contains("Add a photo of the package", noPhoto, StringComparison.Ordinal);
        (HttpResponseMessage checkedOk, string _) = await CheckAsync(owner, path, form, "intact", new[] { "photo_package", "photo_label" });
        Assert.Equal("/staff/inspection?done=checked&last=" + number, checkedOk.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string next) = await owner.GetAsync(checkedOk.Headers.Location!.OriginalString);
        Assert.Contains(number + " checked.", next, StringComparison.Ordinal);

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/parcels/" + parcel);
        Assert.Contains("Checked: 2.5 kg", page, StringComparison.Ordinal);
        Assert.Contains("Condition recorded: Intact", page, StringComparison.Ordinal);
        Assert.DoesNotContain("Selected for compliance inspection", page, StringComparison.Ordinal);

        // The random draw sets some parcels aside for compliance inspection.
        _host.Draw.Picks = true;
        string drawnForm = (await owner.GetAsync("/staff/inspection?code=" + drawn)).Response.Headers.Location!.OriginalString;
        (HttpResponseMessage _, string drawnHtml) = await owner.GetAsync(drawnForm);
        (HttpResponseMessage selected, string _) = await CheckAsync(owner, drawnForm, drawnHtml, "intact", new[] { "photo_package" });
        _host.Draw.Picks = false;
        Assert.Equal("/staff/inspection?done=selected&last=" + drawn, selected.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string aside) = await owner.GetAsync(selected.Headers.Location!.OriginalString);
        Assert.Contains("selected for compliance inspection: set it aside", aside, StringComparison.Ordinal);

        // Damage found at the station needs its photo and puts the parcel on hold.
        (HttpResponseMessage _, string brokenForm) = await owner.GetAsync("/staff/inspection/" + broken);
        (HttpResponseMessage _, string noDamagePhoto) = await CheckAsync(owner, "/staff/inspection/" + broken, brokenForm, "damaged", new[] { "photo_package" });
        Assert.Contains("Add a photo of the package, and of the damage", noDamagePhoto, StringComparison.Ordinal);
        (HttpResponseMessage damaged, string _) = await CheckAsync(owner, "/staff/inspection/" + broken, brokenForm, "damaged", new[] { "photo_package", "photo_damage" });
        Assert.StartsWith("/staff/inspection?done=", damaged.Headers.Location?.OriginalString, StringComparison.Ordinal);
        (HttpResponseMessage _, string brokenPage) = await owner.GetAsync("/staff/parcels/" + broken);
        Assert.Contains("On hold: Damaged", brokenPage, StringComparison.Ordinal);

        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        OperationsParcel measured = await context.Parcels.SingleAsync(item => item.Id == parcel);
        Assert.Equal(2.5m, measured.WeightKg);
        Assert.Equal(10.5m, measured.HeightCm);
        Assert.Equal(1, await context.TrackingEvents.CountAsync(item => item.Code == OperationsTrackingCodes.InspectionRequired));
        Assert.Equal(5, await context.ParcelPhotos.CountAsync());
    }

    // Slice 4D step 2 (A-5): inspection prints the shipping label of a cleared parcel at once; one cleared later waits in the labels to print.
    [SqlServerFact]
    public async Task Inspection_PrintsTheShippingLabelOfAClearedParcel_AndTheOthersWaitInLabelsToPrint()
    {
        Guid tenant = NewTenant("labelco", "Label Co");
        using CookieClient owner = await OwnerAsync("labelco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid lee, string _) = await CustomerAsync(tenant, "lee@example.com");
        await PreAlertAsync(tenant, lee, "1Z999AA10123456785", "Books");
        Guid shippingPrinter = Guid.Empty;
        Guid idPrinter = Guid.Empty;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Printing.OperationsLabelPrinter shipping = Vixly.Operations.Domain.Printing.OperationsLabelPrinter.Create(tenant, warehouse, "Inspection 1",
                Vixly.Operations.Domain.Printing.OperationsPrinterConnection.Network, "192.168.1.60:9100", 203, DateTimeOffset.UtcNow, Vixly.Operations.Domain.Printing.OperationsLabelMedia.ShippingLabel);
            Vixly.Operations.Domain.Printing.OperationsLabelPrinter dock = Vixly.Operations.Domain.Printing.OperationsLabelPrinter.Create(tenant, warehouse, "Dock 1",
                Vixly.Operations.Domain.Printing.OperationsPrinterConnection.Network, "192.168.1.61:9100", 203, DateTimeOffset.UtcNow);
            (shippingPrinter, idPrinter) = (shipping.Id, dock.Id);
            context.AddRange(shipping, dock);
            // The second package's pre-alert is in no shipment yet.
            context.Add(OperationsPreAlert.Announce(tenant, lee, warehouse, "UPS", "1Z999AA10123456786", null, "Lamp", 40m, "USD", null, DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
        }

        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        Guid cleared = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456785")).GetProperty("parcelId").GetGuid();
        Guid waiting = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456786")).GetProperty("parcelId").GetGuid();

        // The station offers only the printers holding shipping labels.
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/inspection/" + cleared);
        Assert.Contains("name=\"shippingPrinter\"", form, StringComparison.Ordinal);
        Assert.DoesNotContain("Dock 1", form, StringComparison.Ordinal);
        // Owner, 2026-10-28 (option A): cleared but not paid: the station inspects it and prints no shipping label.
        (HttpResponseMessage labelled, string _) = await StationCheckAsync(owner, cleared, form, shippingPrinter);
        Assert.StartsWith("/staff/inspection?done=checked", labelled.Headers.Location?.OriginalString, StringComparison.Ordinal);
        (HttpResponseMessage _, string waitingForm) = await owner.GetAsync("/staff/inspection/" + waiting);
        (HttpResponseMessage notLabelled, string _) = await StationCheckAsync(owner, waiting, waitingForm, shippingPrinter);
        Assert.StartsWith("/staff/inspection?done=checked", notLabelled.Headers.Location?.OriginalString, StringComparison.Ordinal);

        string shipmentNumber = string.Empty;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsParcel first = await context.Parcels.SingleAsync(item => item.Id == cleared);
            Assert.Null(first.ShippingLabelUtc);
            Assert.Empty(await context.Set<Vixly.Operations.Domain.Printing.OperationsPrintJob>().Where(item => item.PrinterId == shippingPrinter).ToListAsync());
            Assert.Null((await context.Parcels.SingleAsync(item => item.Id == waiting)).ShippingLabelUtc);
        }

        // Not cleared: no label, and not in the labels to print; a dock printer never prints a shipping label.
        (HttpResponseMessage _, string waitingPage) = await owner.GetAsync("/staff/parcels/" + waiting);
        Assert.Contains("Printed once the parcel is cleared", waitingPage, StringComparison.Ordinal);
        (HttpResponseMessage refused, string _) = await owner.PostAsync("/staff/parcels/" + cleared + "/shipping-label", waitingPage, ("printer", idPrinter.ToString()));
        Assert.Contains("error=ops.printing.printer_not_found", refused.Headers.Location?.OriginalString, StringComparison.Ordinal);

        // Put in the shipment by the customer: cleared now, it waits in the labels to print until printed.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            IServiceProvider services = scope.ServiceProvider;
            OperationsDbContext context = services.GetRequiredService<OperationsDbContext>();
            Guid shipmentId = (await context.Parcels.SingleAsync(item => item.Id == cleared)).ShipmentId!.Value;
            OperationsParcel parcel = (await services.GetRequiredService<IOperationsTrackingRepository>().GetParcelAsync(waiting, CancellationToken.None))!;
            Vixly.Operations.Domain.Shipments.OperationsShipment target = (await services.GetRequiredService<IOperationsReceivingRepository>().GetShipmentAsync(shipmentId, CancellationToken.None))!;
            Assert.Null(await services.GetRequiredService<Vixly.Operations.Application.Shipments.OperationsPackageMover>().MoveParcelAsync(parcel, target, "mov:test:" + Guid.NewGuid().ToString("N"),
                OperationsTrackingActor.Customer, OperationsTrackingSource.Customer, null, DateTimeOffset.UtcNow, CancellationToken.None));
            Assert.True(await services.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None));
        }

        // Both cleared, still not paid: not in the labels to print, and the shipping label is refused.
        (HttpResponseMessage _, string unpaidList) = await owner.GetAsync("/staff/parcels/labels");
        Assert.DoesNotContain("/staff/parcels/" + waiting, unpaidList, StringComparison.Ordinal);
        (HttpResponseMessage _, string unpaidPage) = await owner.GetAsync("/staff/parcels/" + cleared);
        Assert.Contains("ops.printing.not_paid", (await owner.PostAsync("/staff/parcels/" + cleared + "/shipping-label", unpaidPage, ("printer", shippingPrinter.ToString())))
            .Response.Headers.Location?.OriginalString, StringComparison.Ordinal);

        // Paid: the shipment has its tracking number, and both labels wait in the labels to print.
        string tracking = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Make("VX", new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 });

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Guid paidId = (await context.Parcels.SingleAsync(item => item.Id == cleared)).ShipmentId!.Value;
            await context.Shipments.Where(item => item.Id == paidId).ExecuteUpdateAsync(set => set
                .SetProperty(item => item.Status, Vixly.Operations.Domain.Shipments.OperationsShipmentStatus.Booked)
                .SetProperty(item => item.TrackingNumber, tracking));
        }

        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/parcels/labels");
        Assert.Contains("/staff/parcels/" + waiting, list, StringComparison.Ordinal);
        Assert.Contains("/staff/parcels/" + cleared, list, StringComparison.Ordinal);
        Assert.Contains("Print them all", list, StringComparison.Ordinal);
        (HttpResponseMessage all, string _) = await owner.PostAsync("/staff/parcels/labels/print", list, ("warehouse", warehouse.ToString()), ("printer", shippingPrinter.ToString()));
        Assert.Contains("done=all_printed&count=2", all.Headers.Location?.OriginalString, StringComparison.Ordinal);
        (HttpResponseMessage _, string empty) = await owner.GetAsync("/staff/parcels/labels?warehouse=" + warehouse);
        Assert.Contains("Every cleared parcel has its shipping label.", empty, StringComparison.Ordinal);

        // The PDF to print from the browser.
        (HttpResponseMessage _, string clearedPage) = await owner.GetAsync("/staff/parcels/" + cleared);
        (HttpResponseMessage pdf, string _) = await owner.PostAsync("/staff/parcels/" + cleared + "/shipping-label/pdf", clearedPage);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            List<string> jobs = await context.Set<Vixly.Operations.Domain.Printing.OperationsPrintJob>().Where(item => item.PrinterId == shippingPrinter).Select(item => item.Payload).ToListAsync();
            Assert.Equal(2, jobs.Count);
            Assert.Contains(jobs, job => job.Contains("2 / 2", StringComparison.Ordinal));
            Assert.All(jobs, job => Assert.Contains("^FD" + tracking + "^FS", job, StringComparison.Ordinal));
            shipmentNumber = (await context.Shipments.SingleAsync(item => item.TrackingNumber == tracking)).Number!;
            Assert.StartsWith("SH", shipmentNumber, StringComparison.Ordinal);
        }
    }

    // Slice 4D step 3: undeclared parcels: what the label shows, a customer found by the mailbox code on it, the storage fee, the count, an auction.
    [SqlServerFact]
    public async Task UndeclaredParcels_AreInventoried_AssignedByTheirLabel_Counted_Charged_AndSoldAtAuction()
    {
        Guid tenant = NewTenant("undeclco", "Undeclared Co");
        using CookieClient owner = await OwnerAsync("undeclco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid _, string anaCode) = await CustomerAsync(tenant, "ana@example.com");

        // The storage terms: 10 free days, then 1.25 a day; a package keeps the terms in force when it arrived.
        (HttpResponseMessage _, string holds) = await owner.GetAsync("/staff/holds");
        Assert.Equal("/staff/holds?done=saved", (await owner.PostAsync("/staff/holds/storage-fee", holds, ("freeDays", "10"), ("fee", "1.25"))).Response.Headers.Location?.OriginalString);

        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "Amazon");
        Guid found = (await ScanOkAsync(owner, station, delivery, "TBA999000111")).GetProperty("parcelId").GetGuid();
        Guid stray = (await ScanOkAsync(owner, station, delivery, "TBA999000222")).GetProperty("parcelId").GetGuid();
        (HttpResponseMessage _, string strayForm) = await owner.GetAsync("/staff/inspection/" + stray);
        await CheckAsync(owner, "/staff/inspection/" + stray, strayForm, "intact", new[] { "photo_package" });

        // The clerk copies the label; the mailbox code on it points to Ana, checked before assigning.
        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/parcels/" + found);
        Assert.Contains("What the label shows", page, StringComparison.Ordinal);
        (HttpResponseMessage recorded, string _) = await owner.PostAsync("/staff/parcels/" + found + "/label-text", page, ("name", "Ana P."), ("code", anaCode.ToLowerInvariant()), ("sender", "Shoe store"));
        Assert.Equal("/staff/parcels/" + found + "?done=label_recorded", recorded.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string labelled) = await owner.GetAsync("/staff/parcels/" + found);
        Assert.Contains("The code on the label is " + anaCode, labelled, StringComparison.Ordinal);
        (HttpResponseMessage _, string byCode) = await owner.GetAsync("/staff/parcels/unidentified?search=" + anaCode);
        Assert.Contains("/staff/parcels/" + found, byCode, StringComparison.Ordinal);
        (HttpResponseMessage _, string byName) = await owner.GetAsync("/staff/parcels/unidentified?search=" + Uri.EscapeDataString("Shoe store"));
        Assert.Contains("/staff/parcels/" + found, byName, StringComparison.Ordinal);
        Assert.DoesNotContain("/staff/parcels/" + stray + "\"", byName, StringComparison.Ordinal);
        (HttpResponseMessage assigned, string _) = await owner.PostAsync("/staff/parcels/" + found + "/assign", labelled, ("customer", anaCode), ("verifiedBy", "label_code"), ("key", NewKey()));
        Assert.Equal("/staff/parcels/" + found + "?done=assigned", assigned.Headers.Location?.OriginalString);

        // The count of the undeclared area expects only the stray package now; scanned, it is found.
        (HttpResponseMessage _, string counts) = await owner.GetAsync("/staff/parcels/counts");
        (HttpResponseMessage started, string _) = await owner.PostAsync("/staff/parcels/counts", counts, ("warehouse", warehouse.ToString()));
        string countPath = started.Headers.Location!.OriginalString;
        Assert.Matches("^/staff/parcels/counts/[0-9a-f-]{36}$", countPath);
        Assert.Equal(countPath, (await owner.PostAsync("/staff/parcels/counts", counts, ("warehouse", warehouse.ToString()))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string count) = await owner.GetAsync(countPath);
        Assert.Contains("0 found, 0 missing, of 1", count, StringComparison.Ordinal);
        Assert.Contains("/staff/parcels/" + stray, count, StringComparison.Ordinal);
        Assert.DoesNotContain("/staff/parcels/" + found + "\"", count, StringComparison.Ordinal);
        string strayNumber = Regex.Match(count, "href=\"/staff/parcels/" + stray + "\">(?<number>PK[0-9]+)</a>").Groups["number"].Value;
        (HttpResponseMessage marked, string _) = await owner.PostAsync(countPath + "/mark", count, ("code", strayNumber.ToLowerInvariant()));
        Assert.Equal(countPath + "?done=marked", marked.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string afterMark) = await owner.GetAsync(countPath);
        Assert.Contains("1 found, 0 missing, of 1", afterMark, StringComparison.Ordinal);
        Assert.Equal(countPath + "?done=closed", (await owner.PostAsync(countPath + "/close", afterMark)).Response.Headers.Location?.OriginalString);

        // A second count marks it missing: a note is needed, then the Owner closes it.
        (HttpResponseMessage second, string _) = await owner.PostAsync("/staff/parcels/counts", counts, ("warehouse", warehouse.ToString()));
        string secondPath = second.Headers.Location!.OriginalString;
        Assert.NotEqual(countPath, secondPath);
        (HttpResponseMessage _, string secondPage) = await owner.GetAsync(secondPath);
        await owner.PostAsync(secondPath + "/mark", secondPage, ("parcel", stray.ToString()), ("result", "missing"));
        (HttpResponseMessage _, string noNote) = await owner.PostAsync(secondPath + "/close", secondPage);
        Assert.Contains("A missing parcel needs a note.", noNote, StringComparison.Ordinal);
        await owner.PostAsync(secondPath + "/mark", secondPage, ("parcel", stray.ToString()), ("result", "missing"), ("note", "Not on its shelf"));
        Assert.Equal(secondPath + "?done=closed", (await owner.PostAsync(secondPath + "/close", secondPage)).Response.Headers.Location?.OriginalString);

        // The storage fee after 15 days; a later change of the terms never applies backwards.
        (HttpResponseMessage _, string later) = await owner.GetAsync("/staff/holds");
        await owner.PostAsync("/staff/holds/storage-fee", later, ("freeDays", "0"), ("fee", "9.00"));
        await AgeAsync(tenant, stray, 15);
        (HttpResponseMessage _, string charged) = await owner.GetAsync("/staff/parcels/" + stray);
        Assert.Contains("6.25 USD so far (5 days)", charged, StringComparison.Ordinal);

        // Unclaimed after 30 days: sold at auction, with a note.
        await AgeAsync(tenant, stray, 35);
        (HttpResponseMessage _, string unclaimed) = await owner.GetAsync("/staff/holds");
        Assert.Equal("/staff/holds?done=decided", (await owner.PostAsync("/staff/holds/unclaimed/" + stray, unclaimed, ("decision", "auction"), ("note", "Lot 12, 40.00"), ("key", NewKey())))
            .Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string sold) = await owner.GetAsync("/staff/parcels/" + stray);
        Assert.Contains("Sold at auction", sold, StringComparison.Ordinal);
    }

    // Slice 4D step 4: a customer's ticket about a missing package; staff see the lookalikes, answer, and give the one found to the customer.
    [SqlServerFact]
    public async Task Tickets_ShowTheUndeclaredLookalikes_AnswerTheCustomer_AndGiveThePackageFound()
    {
        Guid tenant = NewTenant("ticketco", "Ticket Co");
        using CookieClient owner = await OwnerAsync("ticketco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana@example.com");
        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "Amazon");
        Guid found = (await ScanOkAsync(owner, station, delivery, "TBA777000111")).GetProperty("parcelId").GetGuid();
        (string otherStation, Guid other) = await OpenAsync(owner, warehouse, "UPS");
        Guid stray = (await ScanOkAsync(owner, otherStation, other, "1Z999AA10123456784")).GetProperty("parcelId").GetGuid();
        Guid ticketId;

        // Ana knows only the end of the tracking number; she sent the carrier's proof.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            DateTimeOffset now = DateTimeOffset.UtcNow;
            Vixly.Operations.Domain.Tickets.OperationsTicket ticket = Vixly.Operations.Domain.Tickets.OperationsTicket.Open(tenant, ana, warehouse,
                new Vixly.Operations.Domain.Tickets.OperationsTicketDetails("Amazon", "XYZ0777000111", "Amazon", "113-1", DateOnly.FromDateTime(now.UtcDateTime), "Tape"), "Front desk.", now);
            string key = await scope.ServiceProvider.GetRequiredService<IOperationsFileStore>().SaveAsync(tenant, "tickets", Png(), "image/png", CancellationToken.None);
            ticket.AttachProof(key, "image/png", new string('a', 64), now);
            scope.ServiceProvider.GetRequiredService<IOperationsTicketRepository>().Add(ticket);
            Assert.True(await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None));
            ticketId = ticket.Id;
        }

        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/tickets");
        Assert.Contains("/staff/tickets/" + ticketId, list, StringComparison.Ordinal);
        Assert.Contains("Waiting for us", list, StringComparison.Ordinal);
        string path = "/staff/tickets/" + ticketId;
        (HttpResponseMessage _, string page) = await owner.GetAsync(path);
        Assert.Contains(anaCode + " · Ana Pierre", page, StringComparison.Ordinal);
        Assert.Contains("Front desk.", page, StringComparison.Ordinal);
        Assert.Contains("/staff/parcels/" + found, page, StringComparison.Ordinal);
        Assert.DoesNotContain("/staff/parcels/" + stray, page, StringComparison.Ordinal);

        // The proof is the customer's file, served so it can never run as a page.
        (HttpResponseMessage proof, string _) = await owner.GetRawAsync(path + "/proof");
        Assert.Equal("image/png", proof.Content.Headers.ContentType?.MediaType);
        Assert.Equal("attachment", proof.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal("default-src 'none'; sandbox", proof.Headers.GetValues("Content-Security-Policy").Single());

        // An answer: the ticket waits for Ana, and she gets an email with the link to it.
        // Sent twice (a double click): one message, one email.
        string answerKey = NewKey();
        (HttpResponseMessage answered, string _) = await owner.PostAsync(path + "/answer", page, ("message", "Which name was on the label?"), ("key", answerKey));
        Assert.Equal(path + "?done=answered", answered.Headers.Location?.OriginalString);
        Assert.Equal(path + "?done=answered", (await owner.PostAsync(path + "/answer", page, ("message", "Which name was on the label?"), ("key", answerKey))).Response.Headers.Location?.OriginalString);
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsOutboxMessage message = await context.OutboxMessages.SingleAsync(item => item.StreamId == ticketId);
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            await scope.ServiceProvider.GetServices<IOperationsOutboxHandler>().Single(item => item.MessageType == message.Type).HandleAsync(message, CancellationToken.None);
        }

        OperationsCustomerMail mail = Assert.Single(_host.CustomerMailer.Sent, item => item.ToAddress == "ana@example.com");
        Assert.Equal(OperationsCustomerMailKind.TicketAnswered, mail.Kind);
        Assert.EndsWith("/customer/tickets/" + ticketId, mail.Link, StringComparison.Ordinal);

        // Another customer's package is never linked; the one found is given to Ana with how staff checked it, and the ticket is resolved.
        (HttpResponseMessage _, string again) = await owner.GetAsync(path);
        Assert.Single(Regex.Matches(again, "Which name was on the label\\?"));
        (HttpResponseMessage _, string refused) = await owner.PostAsync(path + "/answer", again, ("message", " "), ("key", NewKey()));
        Assert.Contains("Write a message of up to 1,000 characters.", refused, StringComparison.Ordinal);
        (HttpResponseMessage _, string notTheirs) = await owner.PostAsync(path + "/link", again, ("parcel", stray.ToString()), ("verifiedBy", "made_up"), ("key", NewKey()));
        Assert.DoesNotContain("ticket is resolved", notTheirs, StringComparison.Ordinal);
        (HttpResponseMessage linked, string _) = await owner.PostAsync(path + "/link", again, ("parcel", found.ToString()), ("verifiedBy", "order_number"), ("key", NewKey()));
        Assert.Equal(path + "?done=linked", linked.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string resolved) = await owner.GetAsync(path + "?done=linked");
        Assert.Contains("The package is the customer’s now and the ticket is resolved.", resolved, StringComparison.Ordinal);
        Assert.Contains("Resolved", resolved, StringComparison.Ordinal);
        (HttpResponseMessage _, string parcelPage) = await owner.GetAsync("/staff/parcels/" + found);
        Assert.Contains(anaCode, parcelPage, StringComparison.Ordinal);
        (HttpResponseMessage _, string open) = await owner.GetAsync("/staff/tickets");
        Assert.DoesNotContain("/staff/tickets/" + ticketId, open, StringComparison.Ordinal);
        (HttpResponseMessage _, string all) = await owner.GetAsync("/staff/tickets?status=resolved");
        Assert.Contains("/staff/tickets/" + ticketId, all, StringComparison.Ordinal);
    }

    // Slice 5A: the shipments desk lists the customer's shipment, shows its parcels, gives both documents and changes the service.
    [SqlServerFact]
    public async Task ShipmentsDesk_ListsAndShowsAShipment_GivesItsDocuments_AndChangesItsService()
    {
        Guid tenant = NewTenant("deskco", "Desk Co");
        using CookieClient owner = await OwnerAsync("deskco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana@example.com");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456700", "Two pairs of shoes");

        // The company prices ground and air standard for everyone.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            foreach (string service in new[] { "ground", "air_standard" })
            {
                context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, service, null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                    new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                        Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, DateTimeOffset.UtcNow));
            }

            await context.SaveChangesAsync();
        }

        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        Guid parcel = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456700")).GetProperty("parcelId").GetGuid();

        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/shipments");
        Assert.Contains(anaCode, list, StringComparison.Ordinal);
        Assert.Contains("0 expected, 1 received, 0 labelled", list, StringComparison.Ordinal);
        // The view chips (front-end markup since 2026-10-21): the name, then its count.
        Assert.Matches("To send(</span><span class=\"ops-status-chip__count\">| \\()1", list);
        string shipmentPath = Regex.Match(list, "href=\"(?<path>/staff/shipments/[0-9a-f-]{36})\"").Groups["path"].Value;
        Assert.NotEmpty(shipmentPath);
        (HttpResponseMessage _, string found) = await owner.GetAsync("/staff/shipments?search=" + anaCode.ToLowerInvariant());
        Assert.Contains(shipmentPath, found, StringComparison.Ordinal);
        (HttpResponseMessage _, string other) = await owner.GetAsync("/staff/shipments?search=C00000");
        Assert.DoesNotContain(shipmentPath, other, StringComparison.Ordinal);
        (HttpResponseMessage export, string csv) = await owner.GetAsync("/staff/shipments/export");
        Assert.Equal("text/csv", export.Content.Headers.ContentType?.MediaType);
        Assert.Contains(anaCode, csv, StringComparison.Ordinal);

        (HttpResponseMessage _, string page) = await owner.GetAsync(shipmentPath);
        Assert.Contains("/staff/parcels/" + parcel, page, StringComparison.Ordinal);
        Assert.Contains("Two pairs of shoes", page, StringComparison.Ordinal);
        Assert.Contains("Ana Pierre", page, StringComparison.Ordinal);
        Assert.Contains("value=\"ground\"", page, StringComparison.Ordinal);

        // Both documents as PDF; the first one numbers the shipment.
        foreach (string kind in new[] { "packing-list", "commercial-invoice" })
        {
            (HttpResponseMessage pdf, string body) = await owner.GetRawAsync(shipmentPath + "/documents/" + kind);
            Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
            Assert.StartsWith("%PDF", body, StringComparison.Ordinal);
            Assert.StartsWith(kind + "-SH", pdf.Content.Headers.ContentDisposition?.FileNameStar ?? pdf.Content.Headers.ContentDisposition?.FileName?.Trim('"'), StringComparison.Ordinal);
        }

        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(shipmentPath + "/documents/receipt")).Response.StatusCode);
        (HttpResponseMessage _, string numbered) = await owner.GetAsync("/staff/shipments");
        Assert.DoesNotContain("Not numbered yet", numbered, StringComparison.Ordinal);

        // The service: one the company prices, changed while the parcel is at the origin; one it does not price is refused.
        (HttpResponseMessage changed, string _) = await owner.PostAsync(shipmentPath + "/service", page, ("service", "ground"));
        Assert.Equal(shipmentPath + "?done=service", changed.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string afterChange) = await owner.GetAsync(shipmentPath + "?done=service");
        Assert.Contains("The service is changed.", afterChange, StringComparison.Ordinal);
        (HttpResponseMessage _, string refused) = await owner.PostAsync(shipmentPath + "/service", page, ("service", "ocean_full_container"));
        Assert.DoesNotContain("The service is changed.", refused, StringComparison.Ordinal);
        (HttpResponseMessage _, string byService) = await owner.GetAsync("/staff/shipments?service=ground");
        Assert.Contains(shipmentPath, byService, StringComparison.Ordinal);
    }

    // The Development demo day (owner, 2026-10-19): it goes through the real rules without a refusal, every stage shows, and the second company sees none of it.
    [SqlServerFact]
    public async Task DemoDay_FillsTheMainCompany_EveryStageShows_AndTheSecondCompanySeesNoneOfIt()
    {
        Guid main = NewTenant("bluewater-shipping", "Bluewater Shipping");
        Guid second = NewTenant("andes-courier", "Andes Courier");
        using CookieClient owner = await OwnerAsync("bluewater-shipping");
        using CookieClient other = await OwnerAsync("andes-courier");
        IOptions<OperationsDemoDataOptions> options = Options.Create(new OperationsDemoDataOptions());

        foreach ((Guid tenant, string slug, bool first) in new[] { (main, "bluewater-shipping", true), (second, "andes-courier", false) })
        {
            await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
            {
                scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
                await ActivatorUtilities.CreateInstance<OperationsDemoStaffSeeder>(scope.ServiceProvider, options).SeedAsync(tenant, slug, CancellationToken.None);
            }

            OperationsDemoScenario scenario = ActivatorUtilities.CreateInstance<OperationsDemoScenario>(_host.Services, options);
            Assert.True(await scenario.SeedAsync(tenant, slug, first, CancellationToken.None));
            Assert.False(await scenario.SeedAsync(tenant, slug, first, CancellationToken.None));
        }

        (HttpResponseMessage _, string shipments) = await owner.GetAsync("/staff/shipments");
        Assert.Contains("Les Cayes", shipments, StringComparison.Ordinal);
        Assert.Contains("Carlos Rojas", shipments, StringComparison.Ordinal);
        (HttpResponseMessage _, string incoming) = await owner.GetAsync("/staff/parcels/incoming?view=overdue");
        Assert.Contains("771234567890", incoming, StringComparison.Ordinal);
        (HttpResponseMessage _, string undeclared) = await owner.GetAsync("/staff/parcels/unidentified");
        Assert.Contains("1Z999AA10123454421", undeclared, StringComparison.Ordinal);
        (HttpResponseMessage _, string tickets) = await owner.GetAsync("/staff/tickets");
        Assert.Contains("1ZW45E670323454421", tickets, StringComparison.Ordinal);
        async Task<string> NumberAsync(string tracking)
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(main);
            return (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Parcels.SingleAsync(item => item.CarrierTrackingNumber == tracking)).Number!;
        }

        (HttpResponseMessage _, string holds) = await owner.GetAsync("/staff/holds");
        Assert.Contains(await NumberAsync("789900112277"), holds, StringComparison.Ordinal);
        Assert.Contains(await NumberAsync("TBA302775533110"), holds, StringComparison.Ordinal);
        (HttpResponseMessage _, string labels) = await owner.GetAsync("/staff/parcels/labels");
        // Owner, 2026-10-28 (option A): cleared but unpaid shipments wait for payment before their shipping labels.
        Assert.DoesNotContain(await NumberAsync("1Z999AA10123456701"), labels, StringComparison.Ordinal);
        Assert.DoesNotContain(await NumberAsync("TBA301884422190"), labels, StringComparison.Ordinal);
        (HttpResponseMessage _, string queue) = await owner.GetAsync("/staff/inspection/queue");
        Assert.Contains(await NumberAsync("771234567891"), queue, StringComparison.Ordinal);

        // The second company: its own shipment, none of the first company's.
        (HttpResponseMessage _, string theirs) = await other.GetAsync("/staff/shipments");
        Assert.Contains("Rosa Quispe", theirs, StringComparison.Ordinal);
        Assert.DoesNotContain("Carlos Rojas", theirs, StringComparison.Ordinal);
        (HttpResponseMessage _, string search) = await other.GetAsync("/staff/parcels?search=TBA301884422190");
        Assert.DoesNotContain("TBA301884422190", search.Replace("value=\"TBA301884422190\"", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
    }

    // Slice 5B step 1: the company records its policies with their documents, puts its cover under one, sets its liability, and an insured shipment has its certificate.
    [SqlServerFact]
    public async Task Insurance_RecordsPolicies_PutsTheCoverUnderOne_SetsLiability_AndCertifiesInsuredShipments()
    {
        Guid tenant = NewTenant("insureco", "Insure Co");
        using CookieClient owner = await OwnerAsync("insureco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana@example.com");

        (HttpResponseMessage _, string empty) = await owner.GetAsync("/staff/insurance");
        Assert.Contains("No policy recorded yet.", empty, StringComparison.Ordinal);

        // A cargo policy for customers' shipments; a liability kind for it is refused.
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/insurance/policies/new");
        (string, string)[] fields =
        {
            ("scope", "CustomerShipments"), ("kind", "OpenCargo"), ("insurer", "Atlantic Marine"), ("number", "OC-2026-1"), ("starts", "2026-01-01"),
            ("ends", DateTime.UtcNow.AddDays(20).ToString("yyyy-MM-dd")), ("currency", "USD"), ("limit_shipment", "25000"), ("deductible_amount", "250"), ("risks", "Loss"),
            ("risks", "Damage"), ("modes", "Air"), ("exclusions", "CashAndDocuments"), ("notice_days", "30"), ("declarations", "Monthly")
        };
        (HttpResponseMessage _, string wrongKind) = await owner.PostAsync("/staff/insurance/policies/new", form, fields.Select(field => field.Item1 == "kind" ? ("kind", "WarehouseLegalLiability") : field).ToArray());
        Assert.Contains("That kind of policy does not fit what it covers.", wrongKind, StringComparison.Ordinal);
        Assert.Contains("value=\"Atlantic Marine\"", wrongKind, StringComparison.Ordinal);
        (HttpResponseMessage saved, string _) = await owner.PostAsync("/staff/insurance/policies/new", form, fields);
        string policyPath = saved.Headers.Location!.OriginalString.Split('?')[0];
        Assert.Matches("^/staff/insurance/policies/[0-9a-f-]{36}$", policyPath);

        // Its document: a text file refused, a PDF kept and served as a sandboxed download.
        (HttpResponseMessage _, string policyPage) = await owner.GetAsync(policyPath);
        (HttpResponseMessage _, string refusedFile) = await owner.PostFormWithFileAsync(policyPath + "/documents", policyPage, "document", "policy.txt", "text/plain", "plain"u8.ToArray(), ("kind", "policy"));
        Assert.Contains("The document must be a PDF, PNG or JPEG file of up to 10 MB.", refusedFile, StringComparison.Ordinal);
        byte[] pdf = "%PDF-1.4\n%\u00e2\u00e3\n1 0 obj<<>>endobj\ntrailer<<>>\n%%EOF"u8.ToArray();
        (HttpResponseMessage filed, string _) = await owner.PostFormWithFileAsync(policyPath + "/documents", policyPage, "document", "OC-2026-1.pdf", "application/pdf", pdf, ("kind", "policy"));
        Assert.Equal(policyPath + "?done=document", filed.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string withDocument) = await owner.GetAsync(policyPath);
        string documentPath = Regex.Match(withDocument, "href=\"(?<path>" + Regex.Escape(policyPath) + "/documents/[0-9a-f-]{36})\"").Groups["path"].Value;
        (HttpResponseMessage download, string _) = await owner.GetRawAsync(documentPath);
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal("attachment", download.Content.Headers.ContentDisposition?.DispositionType);

        // The list flags it: it ends within 30 days.
        (HttpResponseMessage _, string overview) = await owner.GetAsync("/staff/insurance");
        Assert.Contains("Atlantic Marine OC-2026-1 ends on", overview, StringComparison.Ordinal);

        // The cover sold by air sits under it; the liability when not insured.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            context.Add(Vixly.Operations.Domain.Charges.OperationsInsurancePlan.Create(tenant, Vixly.Operations.Domain.Charges.OperationsTransportMode.Air,
                new Vixly.Operations.Domain.Charges.OperationsInsuranceTerms(Vixly.Operations.Domain.Charges.OperationsInsuranceMethod.Percent, 3m, 5m,
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsInsuranceBand>(), 5000m), null, DateTimeOffset.UtcNow.AddDays(-1)));
            await context.SaveChangesAsync();
        }

        Guid policyId = Guid.Parse(policyPath[(policyPath.LastIndexOf('/') + 1)..]);
        (HttpResponseMessage _, string covers) = await owner.GetAsync("/staff/insurance");
        Assert.Equal("/staff/insurance?done=cover", (await owner.PostAsync("/staff/insurance/covers/Air", covers, ("policy", policyId.ToString()))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string badLiability) = await owner.PostAsync("/staff/insurance/liability/Air", covers, ("basis", "PerWeight"), ("amount", ""), ("cap", "100"));
        Assert.Contains("Give the amount for", badLiability, StringComparison.Ordinal);
        Assert.Equal("/staff/insurance?done=liability", (await owner.PostAsync("/staff/insurance/liability/Air", covers, ("basis", "PerWeight"), ("amount", "9.07"), ("cap", "100"),
            ("customer_text", "Up to $9.07 per lb."))).Response.Headers.Location?.OriginalString);

        // A policy for the company's operations cannot stand behind a cover sold to customers.
        Assert.Equal(HttpStatusCode.Redirect, (await owner.PostAsync("/staff/insurance/policies/new", form, ("scope", "CompanyOperations"), ("kind", "FreightForwarderLiability"),
            ("insurer", "Gulfstream Mutual"), ("number", "FFL-1"), ("currency", "USD"))).Response.StatusCode);
        (HttpResponseMessage _, string withBoth) = await owner.GetAsync("/staff/insurance");
        Guid operations = Guid.Parse(Regex.Match(withBoth, "href=\"/staff/insurance/policies/(?<id>[0-9a-f-]{36})\"><strong>Gulfstream Mutual FFL-1").Groups["id"].Value);
        (HttpResponseMessage _, string scopeRefused) = await owner.PostAsync("/staff/insurance/covers/Air", withBoth, ("policy", operations.ToString()));
        Assert.Contains("A cover sold to customers sits only under a policy for customers", scopeRefused, StringComparison.Ordinal);

        // Ana insures a shipment: it has a certificate naming the policy, and staff open it from the shipment page.
        Guid shipmentId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Shipments.OperationsShipment shipment = Vixly.Operations.Domain.Shipments.OperationsShipment.Request(tenant, ana, warehouse,
                Vixly.Operations.Domain.Shipments.OperationsShipmentInstructions.HomeDelivery(OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"),
                    "Ana Pierre", "+50937123456", Vixly.Operations.Domain.Shipments.OperationsShipmentOptions.Insured).ForService("air_standard").AcceptTerms(), DateTimeOffset.UtcNow);
            scope.ServiceProvider.GetRequiredService<IOperationsReceivingRepository>().Add(shipment);
            scope.ServiceProvider.GetRequiredService<IOperationsReceivingRepository>().Add(OperationsPreAlert.Create(shipment, "UPS", "1Z999AA10123450011", "Shoe store", "Shoes", 300m, "USD", null, DateTimeOffset.UtcNow));
            await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None);
            shipmentId = shipment.Id;
        }

        (HttpResponseMessage certificate, string certificateBody) = await owner.GetRawAsync("/staff/shipments/" + shipmentId + "/certificate");
        Assert.Equal("application/pdf", certificate.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", certificateBody, StringComparison.Ordinal);
        Assert.StartsWith("insurance-certificate-IC", certificate.Content.Headers.ContentDisposition?.FileNameStar ?? certificate.Content.Headers.ContentDisposition?.FileName?.Trim('"'),
            StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Insurance.OperationsInsuranceCertificate issued = await context.InsuranceCertificates.SingleAsync(item => item.ShipmentId == shipmentId);
            Assert.Equal((policyId, Vixly.Operations.Domain.Insurance.OperationsCertificateStatus.Provisional), (issued.PolicyId!.Value, issued.Status));

            // Review: staff cannot move an insured shipment to another mode (the customer accepted the air terms).
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "ground", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
        }

        string insuredPath = "/staff/shipments/" + shipmentId;
        (HttpResponseMessage _, string insuredPage) = await owner.GetAsync(insuredPath);
        (HttpResponseMessage _, string modeRefused) = await owner.PostAsync(insuredPath + "/service", insuredPage, ("service", "ground"));
        Assert.Contains("The customer insured this shipment under the terms of its transport mode.", WebUtility.HtmlDecode(modeRefused), StringComparison.Ordinal);

        // Claims step 3 (2026-11-08): the shipment was booked last month and invoiced with its insurance; the policy declares monthly. The declaration takes it,
        // fixes its certificate from the invoice (booked before booking fixed it), is downloaded as a CSV and a PDF, is prepared once, and is marked as sent.
        DateOnly lastMonth = new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-1);
        DateTimeOffset bookedAt = new(lastMonth.Year, lastMonth.Month, 5, 12, 0, 0, TimeSpan.Zero);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            await context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE [ops].[Shipments] SET [Status] = 1, [BookedUtc] = {bookedAt}, [Number] = N'SH-DECL-1', [BookedCurrencyCode] = N'USD', [BookedTotal] = 29 WHERE [Id] = {shipmentId}");
            Vixly.Operations.Domain.Billing.OperationsInvoiceLine[] lines =
            {
                new(Vixly.Operations.Domain.Charges.OperationsChargeLineKind.Insurance, null, null, null, null, 1m, null, 9m, 9m, 0m, 0m, Vixly.Operations.Domain.Billing.OperationsTaxKind.Freight, false)
            };
            context.Add(Vixly.Operations.Domain.Billing.OperationsInvoice.Issue(tenant, "INV-DECL-1", new Vixly.Operations.Domain.Billing.OperationsInvoiceDraft(
                Vixly.Operations.Domain.Billing.OperationsInvoiceKind.Shipment, ana, warehouse, shipmentId, null, "SH-DECL-1", null, null, "USD", "en",
                new Vixly.Operations.Domain.Billing.OperationsInvoiceParty("Ana Pierre", null, "Port-au-Prince", "C1", "Ana", null, "+50937123456", "ana@example.com"), lines, null, false,
                Vixly.Operations.Domain.Billing.OperationsTaxRates.None, null), lastMonth.AddDays(4), bookedAt));
            await context.SaveChangesAsync();
        }

        string period = lastMonth.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + " – "
            + lastMonth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        (HttpResponseMessage _, string withDue) = await owner.GetAsync(policyPath);
        Assert.Contains("Prepare the declaration for " + period, WebUtility.HtmlDecode(withDue), StringComparison.Ordinal);
        Assert.Equal(policyPath + "?done=declaration#policy-declarations", (await owner.PostAsync(policyPath + "/declarations", withDue)).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string declared) = await owner.GetAsync(policyPath);
        string declarationId = Regex.Match(declared, "/staff/insurance/declarations/(?<id>[0-9a-f-]{36})\\?format=csv").Groups["id"].Value;
        Assert.NotEmpty(declarationId);
        Assert.DoesNotContain("Prepare the declaration for", WebUtility.HtmlDecode(declared), StringComparison.Ordinal);
        Assert.Contains("Not sent", declared, StringComparison.Ordinal);
        string certificateNumber;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Insurance.OperationsInsuranceCertificate final = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().InsuranceCertificates.AsNoTracking()
                .SingleAsync(item => item.ShipmentId == shipmentId);
            Assert.Equal((Vixly.Operations.Domain.Insurance.OperationsCertificateStatus.Final, (decimal?)9m, "USD", (Guid?)Guid.Parse(declarationId)),
                (final.Status, final.Premium, final.CurrencyCode, final.DeclarationId));
            certificateNumber = final.Number;
        }

        (HttpResponseMessage csv, string csvBody) = await owner.GetRawAsync("/staff/insurance/declarations/" + declarationId + "?format=csv");
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Certificate,Shipment,Booked on,From,To,Mode,Declared value,Premium,Currency", csvBody, StringComparison.Ordinal);
        Assert.Contains(certificateNumber + ",SH-DECL-1," + bookedAt.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), csvBody, StringComparison.Ordinal);
        Assert.Contains(",9.00,USD", csvBody, StringComparison.Ordinal);
        Assert.DoesNotContain("Ana", csvBody, StringComparison.Ordinal);
        Assert.StartsWith("%PDF", (await owner.GetRawAsync("/staff/insurance/declarations/" + declarationId + "?format=pdf")).Item2, StringComparison.Ordinal);

        // Once per period; then marked as sent, once.
        Assert.Contains("The declaration for this period is already prepared.", (await owner.PostAsync(policyPath + "/declarations", declared)).Html, StringComparison.Ordinal);
        Assert.Equal(policyPath + "?done=declaration_sent#policy-declarations",
            (await owner.PostAsync(policyPath + "/declarations/" + declarationId + "/sent", declared)).Response.Headers.Location?.OriginalString);
        Assert.DoesNotContain("Not sent", (await owner.GetAsync(policyPath)).Html, StringComparison.Ordinal);

        // Archived, the policy no longer stands behind the cover.
        (HttpResponseMessage _, string toArchive) = await owner.GetAsync(policyPath);
        Assert.Equal(policyPath + "?done=archived", (await owner.PostAsync(policyPath + "/archive", toArchive, ("archived", "true"))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string after) = await owner.GetAsync("/staff/insurance");
        Assert.DoesNotContain("selected value=\"" + policyId + "\"", after, StringComparison.Ordinal);
    }

    [SqlServerFact]
    public async Task Counter_FindsByPhone_CreatesTheShipment_AndTheLastParcelMakesItFinal()
    {
        Guid tenant = NewTenant("counterco", "Counter Co");
        using CookieClient owner = await OwnerAsync("counterco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana.counter@example.com");
        Guid destination;

        // The company has a pickup point in Port-au-Prince and prices air standard for everyone.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow;
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            context.AddRange(haiti, pickup);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            await context.SaveChangesAsync();
            destination = pickup.Id;
        }

        // The counter opens on its search box.
        (HttpResponseMessage start, string startPage) = await owner.GetAsync("/staff/counter");
        Assert.True(start.StatusCode == HttpStatusCode.OK, startPage);
        Assert.Contains("name=\"find\"", startPage, StringComparison.Ordinal);

        // The clerk types the end of the phone number: the one customer opens.
        (HttpResponseMessage found, string _) = await owner.GetAsync("/staff/counter?find=37123456");
        Assert.Equal("/staff/counter/customers/" + ana, found.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string nobody) = await owner.GetAsync("/staff/counter?find=nobody@example.com");
        Assert.Contains("No customer has this phone number, email or code.", WebUtility.HtmlDecode(nobody), StringComparison.Ordinal);
        (HttpResponseMessage _, string byCode) = await owner.GetAsync("/staff/counter?find=" + anaCode);
        Assert.Equal("/staff/counter/customers/" + ana, (await owner.GetAsync("/staff/counter?find=" + anaCode)).Response.Headers.Location?.OriginalString);
        Assert.NotNull(byCode);

        // A new shipment of two parcels, picked up in Port-au-Prince, by air.
        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        Assert.Contains("ana.counter@example.com", customerPage, StringComparison.Ordinal);

        // Owner, 2026-10-20: the customer's card calls for attention, and the next customer is one click away.
        Assert.Contains("data-standing=\"good\"", customerPage, StringComparison.Ordinal);
        Assert.Contains("In good standing", customerPage, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/counter\" accesskey=\"n\"", customerPage, StringComparison.Ordinal);
        (HttpResponseMessage created, string createdHtml) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "2"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})\\?done=created$").Groups["path"].Value;
        Assert.True(shipmentPath.Length > 0, created.StatusCode + " " + Regex.Match(createdHtml, "role=\"alert\">\\s*<div[^>]*>(?<m>[\\s\\S]*?)</div>").Groups["m"].Value);
        Guid shipmentId = Guid.Parse(shipmentPath[(shipmentPath.LastIndexOf('/') + 1)..]);

        // A parcel without a description is refused, and what the clerk typed stays.
        (HttpResponseMessage _, string shipmentPage) = await owner.GetAsync(shipmentPath);
        Assert.Contains("0 of 2 parcels", WebUtility.HtmlDecode(shipmentPage), StringComparison.Ordinal);
        (HttpResponseMessage noContents, string refused) = await owner.PostAsync(shipmentPath + "/parcels", shipmentPage, ("key", FormKey(shipmentPage, shipmentPath + "/parcels")),
            ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"), ("contents", " "), ("value", "40"));
        Assert.Null(noContents.Headers.Location);
        Assert.Contains("value=\"2.5\"", refused, StringComparison.Ordinal);

        // The first parcel: entered, a label to print; the count can still be corrected only before the first parcel.
        (HttpResponseMessage first, string _) = await owner.PostAsync(shipmentPath + "/parcels", refused, ("key", FormKey(refused, shipmentPath + "/parcels")),
            ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"), ("contents", "Clothes"), ("value", "40"));
        Assert.Equal(shipmentPath + "?done=added", first.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string afterFirst) = await owner.GetAsync(shipmentPath + "?done=added");
        Assert.Contains("1 of 2 parcels", WebUtility.HtmlDecode(afterFirst), StringComparison.Ordinal);
        Assert.Contains("href=\"" + customerPath + "\" accesskey=\"x\"", afterFirst, StringComparison.Ordinal);
        Assert.Matches("/staff/parcels/[0-9a-f-]{36}/label", afterFirst);
        (HttpResponseMessage _, string countLocked) = await owner.PostAsync(shipmentPath + "/count", afterFirst, ("parcelCount", "3"));
        Assert.Contains("The count can only be corrected on a shipment made at the counter, before its first parcel.", WebUtility.HtmlDecode(countLocked), StringComparison.Ordinal);

        // The second and last parcel: the shipment is final, with its amount and a booked event on each parcel.
        (HttpResponseMessage last, string _) = await owner.PostAsync(shipmentPath + "/parcels", afterFirst, ("key", FormKey(afterFirst, shipmentPath + "/parcels")),
            ("weight", "1,5"), ("length", "20"), ("width", "20"), ("height", "10"), ("contents", "Shoes"), ("value", "60"));
        Assert.Equal(shipmentPath + "?done=booked", last.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string booked) = await owner.GetAsync(shipmentPath + "?done=booked");
        Assert.Contains("The last parcel is in: the shipment is final.", WebUtility.HtmlDecode(booked), StringComparison.Ordinal);
        Assert.DoesNotContain(shipmentPath + "/parcels\"", booked, StringComparison.Ordinal);

        // Owner, 2026-10-27: every ID label of the shipment at once, one per page; each line keeps its own.
        string labels = "/staff/shipments/" + shipmentId + "/labels";
        Assert.Contains("Print all ID labels (2)", booked, StringComparison.Ordinal);
        Assert.Contains("action=\"" + labels + "\"", booked, StringComparison.Ordinal);
        Assert.DoesNotContain("Send all to printer", booked, StringComparison.Ordinal);
        (HttpResponseMessage allIds, string allIdsPdf) = await owner.PostAsync(labels, booked, ("kind", "id"));
        Assert.Equal("application/pdf", allIds.Content.Headers.ContentType?.MediaType);
        Assert.Equal(2, Regex.Matches(allIdsPdf, "/Type\\s*/Page[^s]").Count);

        // Owner, 2026-10-28 (option A): not paid yet, so no shipping labels: the bar says they print after payment, and a direct request is refused.
        Assert.Contains("Shipping labels print once the shipment is paid.", booked, StringComparison.Ordinal);
        Assert.DoesNotContain("Print all shipping labels", booked, StringComparison.Ordinal);
        (HttpResponseMessage unpaid, string _) = await owner.PostAsync(labels, booked, ("kind", "shipping"), ("back", "counter"));
        Assert.Equal(shipmentPath + "?error=ops.printing.not_paid", unpaid.Headers.Location?.OriginalString);
        Assert.Contains("Not paid yet: the shipping label prints once the shipment is paid", (await owner.GetAsync(unpaid.Headers.Location!.OriginalString)).Html, StringComparison.Ordinal);

        // With an ID-label printer in the warehouse: all of them sent at once, as one print job each.
        string printersPath = "/staff/locations/warehouse/" + warehouse + "/printers";
        (HttpResponseMessage _, string printersPage) = await owner.GetAsync(printersPath);
        await owner.PostAsync(printersPath + "/", printersPage, ("name", "Counter 1"), ("connection", "network"), ("address", "10.0.0.51:9100"), ("dpi", "203"), ("media", "id"));
        (HttpResponseMessage _, string withPrinter) = await owner.GetAsync(shipmentPath);
        Assert.Contains("Send all to printer", withPrinter, StringComparison.Ordinal);
        Guid counterPrinter = Guid.Parse(Regex.Match(withPrinter, "<option value=\"(?<id>[0-9a-f-]{36})\">Counter 1</option>").Groups["id"].Value);
        (HttpResponseMessage sent, string _) = await owner.PostAsync(labels, withPrinter, ("kind", "id"), ("printer", counterPrinter.ToString()), ("back", "counter"));
        Assert.Equal(shipmentPath + "?done=labels_sent&count=2&waiting=0", sent.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string sentPage) = await owner.GetAsync(sent.Headers.Location!.OriginalString);
        Assert.Contains("2 labels sent to the printer.", sentPage, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(2, await context.PrintJobs.CountAsync(job => job.PrinterId == counterPrinter));
        }

        // The staff shipment page offers the same, and each parcel's own ID label.
        (HttpResponseMessage _, string staffShipment) = await owner.GetAsync("/staff/shipments/" + shipmentId);
        Assert.Contains("Print all ID labels (2)", staffShipment, StringComparison.Ordinal);
        Assert.Equal(2, Regex.Matches(staffShipment, "href=\"/staff/parcels/[0-9a-f-]{36}/label\"").Count);

        // More boxes need a new shipment.
        (HttpResponseMessage _, string third) = await owner.PostAsync(shipmentPath + "/parcels", afterFirst, ("key", Guid.NewGuid().ToString("N")),
            ("weight", "1"), ("length", "10"), ("width", "10"), ("height", "10"), ("contents", "Toys"), ("value", "10"));
        Assert.Contains("This shipment is final: it can no longer change.", WebUtility.HtmlDecode(third), StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsShipment shipment = await context.Shipments.SingleAsync(item => item.Id == shipmentId);
            Assert.Equal((OperationsShipmentStatus.Booked, 2, true, warehouse), (shipment.Status, shipment.ParcelCount!.Value, shipment.CreatedAtCounter, shipment.OriginWarehouseId));
            Assert.True(shipment.BookedTotal is > 0m);
            Assert.NotNull(shipment.BookedUtc);
            List<Guid> parcels = await context.Parcels.Where(item => item.ShipmentId == shipmentId).Select(item => item.Id).ToListAsync();
            Assert.Equal(2, parcels.Count);
            Assert.Equal(2, await context.TrackingEvents.CountAsync(item => parcels.Contains(item.SubjectId) && item.Code == OperationsTrackingCodes.Booked));
            Assert.Equal(2, await context.TrackingEvents.CountAsync(item => parcels.Contains(item.SubjectId) && item.Source == OperationsTrackingSource.Counter
                && item.Code == OperationsTrackingCodes.ReceivedAtOrigin));
        }

        // The customer's shipments at the counter show it final.
        (HttpResponseMessage _, string listed) = await owner.GetAsync(customerPath);
        Assert.Contains(shipmentPath, listed, StringComparison.Ordinal);
        Assert.Contains("Final", listed, StringComparison.Ordinal);

        // Not in good standing (owner, 2026-10-20): the card says why, and no new shipment is taken.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsCustomer suspended = await context.Customers.SingleAsync(item => item.Id == ana);
            suspended.ChangeStatus(OperationsCustomerStatus.Suspended, "Unpaid invoices", DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }

        (HttpResponseMessage _, string refusedCard) = await owner.GetAsync(customerPath);
        Assert.Contains("data-standing=\"bad\"", refusedCard, StringComparison.Ordinal);
        Assert.Contains("The account is suspended: no new shipment or parcel until it is reactivated.", WebUtility.HtmlDecode(refusedCard), StringComparison.Ordinal);
        Assert.DoesNotContain("action=\"" + customerPath + "/shipments\"", refusedCard, StringComparison.Ordinal);
        (HttpResponseMessage _, string stillRefused) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", Guid.NewGuid().ToString("N")),
            ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        Assert.Contains("This customer’s account is not active.", WebUtility.HtmlDecode(stillRefused), StringComparison.Ordinal);
    }

    // Slice 5C (C-2, C-4): at the dock, the station check of the last declared parcel makes a portal shipment final; more parcels than declared wait for the customer.
    [SqlServerFact]
    public async Task StationCheck_OfTheLastDeclaredParcel_MakesTheShipmentFinal_AndMoreThanDeclaredWaits()
    {
        Guid tenant = NewTenant("dockbook", "Dock Book");
        using CookieClient owner = await OwnerAsync("dockbook");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.dock@example.com");
        Guid printer;
        Guid exact;
        Guid over;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow;
            Vixly.Operations.Domain.Printing.OperationsLabelPrinter shipping = Vixly.Operations.Domain.Printing.OperationsLabelPrinter.Create(tenant, warehouse, "Inspection 1",
                Vixly.Operations.Domain.Printing.OperationsPrinterConnection.Network, "192.168.1.60:9100", 203, now, Vixly.Operations.Domain.Printing.OperationsLabelMedia.ShippingLabel);
            context.Add(shipping);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));

            // One shipment declares one box and one comes; the other declares one box and two come.
            OperationsShipment one = Portal(tenant, ana, warehouse, now);
            OperationsShipment more = Portal(tenant, ana, warehouse, now);
            context.AddRange(one, more);
            context.Add(Vixly.Operations.Domain.Receiving.OperationsPreAlert.Create(one, "UPS", "1Z999AA10123457001", "Shoe store", "Shoes", 80m, "USD", null, now));
            context.Add(Vixly.Operations.Domain.Receiving.OperationsPreAlert.Create(more, "UPS", "1Z999AA10123457002", "Shoe store", "Shoes", 80m, "USD", null, now));
            context.Add(Vixly.Operations.Domain.Receiving.OperationsPreAlert.Create(more, "UPS", "1Z999AA10123457003", "Shoe store", "Socks", 20m, "USD", null, now));
            await context.SaveChangesAsync();
            (printer, exact, over) = (shipping.Id, one.Id, more.Id);
        }

        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        foreach (string tracking in new[] { "1Z999AA10123457001", "1Z999AA10123457002", "1Z999AA10123457003" })
        {
            Guid parcel = (await ScanOkAsync(owner, station, delivery, tracking)).GetProperty("parcelId").GetGuid();
            (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/inspection/" + parcel);
            (HttpResponseMessage checkedAt, string _) = await StationCheckAsync(owner, parcel, form, printer);
            Assert.StartsWith("/staff/inspection?done=", checkedAt.Headers.Location?.OriginalString, StringComparison.Ordinal);
        }

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsShipment booked = await context.Shipments.SingleAsync(item => item.Id == exact);
            Assert.Equal(OperationsShipmentStatus.Booked, booked.Status);
            Assert.True(booked.BookedTotal is > 0m);
            Assert.Equal(1, await context.TrackingEvents.CountAsync(item => item.Code == OperationsTrackingCodes.Booked && item.Source == OperationsTrackingSource.Scan
                && context.Parcels.Any(parcel => parcel.Id == item.SubjectId && parcel.ShipmentId == exact)));
            Assert.Equal(OperationsShipmentStatus.Open, (await context.Shipments.SingleAsync(item => item.Id == over)).Status);
        }

        // The counter shows the second one as more parcels than declared.
        (HttpResponseMessage _, string customer) = await owner.GetAsync("/staff/counter/customers/" + ana);
        Assert.Contains("More parcels than declared", customer, StringComparison.Ordinal);
    }

    private static OperationsShipment Portal(Guid tenant, Guid customer, Guid warehouse, DateTimeOffset now)
    {
        OperationsShipment shipment = OperationsShipment.Request(tenant, customer, warehouse,
            OperationsShipmentInstructions.HomeDelivery(OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), "Ana Pierre", "+50937123456",
                OperationsShipmentOptions.None).ForService("air_standard"), now);
        shipment.DeclareParcelCount(1, 0, now);
        return shipment;
    }

    // Slice 5D (owner, 2026-10-20): two insurance products side by side at the counter, with their price for the shipment; the customer accepts, the clerk records it.
    [SqlServerFact]
    public async Task Counter_OffersEachInsuranceProduct_WithItsPrice_AndRecordsTheCustomersChoice()
    {
        Guid tenant = NewTenant("insureco", "Insure Co");
        using CookieClient owner = await OwnerAsync("insureco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.insure@example.com");
        Guid destination;
        Guid basic;
        Guid full;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            context.AddRange(haiti, pickup);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            Vixly.Operations.Domain.Charges.OperationsInsurancePlan cheap = Vixly.Operations.Domain.Charges.OperationsInsurancePlan.Create(tenant, Vixly.Operations.Domain.Charges.OperationsTransportMode.Air,
                new Vixly.Operations.Domain.Charges.OperationsInsuranceTerms(Vixly.Operations.Domain.Charges.OperationsInsuranceMethod.Percent, 2m, 5m,
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsInsuranceBand>(), 1000m, null), null, now, "Basic");
            Vixly.Operations.Domain.Charges.OperationsInsurancePlan rich = Vixly.Operations.Domain.Charges.OperationsInsurancePlan.Create(tenant, Vixly.Operations.Domain.Charges.OperationsTransportMode.Air,
                new Vixly.Operations.Domain.Charges.OperationsInsuranceTerms(Vixly.Operations.Domain.Charges.OperationsInsuranceMethod.Percent, 5m, 10m,
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsInsuranceBand>(), null, null), null, now, "Full value");
            rich.Describe("Full value", "Everything you declared, no deductible.", null, null, 1, now);
            context.AddRange(cheap, rich);
            await context.SaveChangesAsync();
            (destination, basic, full) = (pickup.Id, cheap.Id, rich.Id);
        }

        // The new shipment lists both products with their rule and pitch; insured without a choice is refused.
        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        Assert.Contains("value=\"" + basic + "\"", customerPage, StringComparison.Ordinal);
        Assert.Contains("Full value", customerPage, StringComparison.Ordinal);
        Assert.Contains("Everything you declared, no deductible.", customerPage, StringComparison.Ordinal);
        Assert.Contains("2% of the declared value, at least 5.00 USD", WebUtility.HtmlDecode(customerPage), StringComparison.Ordinal);
        (string, string)[] fields = { ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "2"),
            ("recipient", "Jean Baptiste"), ("recipientPhone", "+50937000000") };

        // Slice 5D: the estimate beside the new shipment, before any parcel: the rates, and Full value on the 400 USD the customer expects to declare (5% = 20.00).
        Assert.Contains("data-estimate=\"" + customerPath + "/estimate\"", customerPage, StringComparison.Ordinal);
        string early = WebUtility.HtmlDecode((await owner.PostAsync(customerPath + "/estimate", customerPage,
            fields.Append(("insurance", full.ToString())).Append(("expectedValue", "400")).ToArray())).Html);
        Assert.Contains("Shipment estimate", early, StringComparison.Ordinal);
        Assert.Contains("from 0: 3.00 USD / kg", early, StringComparison.Ordinal);
        Assert.Contains("20.00 USD", early, StringComparison.Ordinal);
        Assert.Contains("With Basic", early, StringComparison.Ordinal);
        Assert.DoesNotContain("<html", early, StringComparison.Ordinal);

        // Review of 5D: 5 000 USD is above Basic's maximum (1 000): Basic is not possible, never its minimum premium; Full value is 250.00 (5%).
        string tooMuch = WebUtility.HtmlDecode((await owner.PostAsync(customerPath + "/estimate", customerPage,
            fields.Append(("insurance", basic.ToString())).Append(("expectedValue", "5,000")).ToArray())).Html);
        Assert.Contains("not possible for this value", tooMuch, StringComparison.Ordinal);
        Assert.Contains("250.00 USD", tooMuch, StringComparison.Ordinal);
        (HttpResponseMessage _, string notAccepted) = await owner.PostAsync(customerPath + "/shipments", customerPage,
            fields.Append(("key", Guid.NewGuid().ToString("N"))).Append(("insurance", full.ToString())).ToArray());
        Assert.Contains("Accept the insurance terms to insure the shipment.", WebUtility.HtmlDecode(notAccepted), StringComparison.Ordinal);
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage,
            fields.Append(("key", Guid.NewGuid().ToString("N"))).Append(("insurance", full.ToString())).Append(("insuranceAccepted", "true")).ToArray());
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
        Assert.NotEmpty(shipmentPath);
        Guid shipmentId = Guid.Parse(shipmentPath[(shipmentPath.LastIndexOf('/') + 1)..]);

        // Review of 5D: the page to sign works from the start, before any parcel.
        (HttpResponseMessage first, string firstBody) = await owner.GetRawAsync(shipmentPath + "/declaration");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.StartsWith("%PDF", firstBody, StringComparison.Ordinal);

        // A parcel of 400 USD: Basic costs 8.00 (2%), Full value 20.00 (5%); the freight alone is 9.00 (2.5 kg billed as 3 kg x 3).
        (HttpResponseMessage _, string shipmentPage) = await owner.GetAsync(shipmentPath);
        await owner.PostAsync(shipmentPath + "/parcels", shipmentPage, ("key", FormKey(shipmentPage, shipmentPath + "/parcels")),
            ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"), ("contents", "Laptop"), ("value", "400"));
        (HttpResponseMessage _, string withParcel) = await owner.GetAsync(shipmentPath);
        string shown = WebUtility.HtmlDecode(withParcel);
        Assert.Contains("+8.00 USD · total 17.00 USD", shown, StringComparison.Ordinal);
        Assert.Contains("+20.00 USD · total 29.00 USD", shown, StringComparison.Ordinal);

        // The estimate beside the shipment: the parcel by its number and size, the insurance, the total, and what if.
        Assert.Contains("id=\"shipment-estimate\"", withParcel, StringComparison.Ordinal);
        Assert.Matches("PK\\d+\\s*<small>2.5 kg · 30 × 20 × 10 cm · billed 3 kg</small>", shown);
        Assert.Contains("With Basic", shown, StringComparison.Ordinal);

        // The customer takes Basic instead; without their acceptance it is refused.
        (HttpResponseMessage _, string unaccepted) = await owner.PostAsync(shipmentPath + "/insurance", withParcel, ("insurance", basic.ToString()));
        Assert.Contains("Accept the insurance terms to insure the shipment.", WebUtility.HtmlDecode(unaccepted), StringComparison.Ordinal);
        Assert.Equal(shipmentPath + "?done=insurance",
            (await owner.PostAsync(shipmentPath + "/insurance", withParcel, ("insurance", basic.ToString()), ("insuranceAccepted", "true"))).Response.Headers.Location?.OriginalString);

        Guid clerk;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsShipment shipment = await context.Shipments.SingleAsync(item => item.Id == shipmentId);
            Assert.Equal(basic, shipment.InsurancePlanId);
            Assert.True(shipment.Options.HasFlag(OperationsShipmentOptions.Insured));
            Assert.NotNull(shipment.InsuranceAcceptedUtc);
            Assert.NotNull(shipment.InsuranceRecordedByUserId);
            clerk = shipment.InsuranceRecordedByUserId!.Value;
            Assert.Equal(basic, (await context.InsuranceCertificates.SingleAsync(item => item.ShipmentId == shipmentId && item.Status != Vixly.Operations.Domain.Insurance.OperationsCertificateStatus.Void)).PlanId);
            Assert.NotEqual(Guid.Empty, clerk);
        }

        // Slice 5D (D-8): the page to sign is a PDF; a signature on screen is kept with the shipment; anything but a PNG is refused.
        (HttpResponseMessage declaration, string declarationBody) = await owner.GetRawAsync(shipmentPath + "/declaration");
        Assert.Equal("application/pdf", declaration.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", declarationBody, StringComparison.Ordinal);
        (HttpResponseMessage _, string toSign) = await owner.GetAsync(shipmentPath);
        Assert.Contains("data-signature-pad", toSign, StringComparison.Ordinal);
        Assert.Contains("The signature could not be read.", WebUtility.HtmlDecode((await owner.PostAsync(shipmentPath + "/signature", toSign, ("signature", "data:image/png;base64,AAAA"))).Html),
            StringComparison.Ordinal);
        const string pixel = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==";
        Assert.Equal(shipmentPath + "?done=signed", (await owner.PostAsync(shipmentPath + "/signature", toSign, ("signature", "data:image/png;base64," + pixel))).Response.Headers.Location?.OriginalString);
        Assert.Contains("Signed on screen on", (await owner.GetAsync(shipmentPath)).Html, StringComparison.Ordinal);
        Assert.StartsWith("%PDF", (await owner.GetRawAsync(shipmentPath + "/declaration")).Item2, StringComparison.Ordinal);

        // Review of 5D: another insurance makes the signature stale; the counter asks for it again.
        (HttpResponseMessage _, string signedPage) = await owner.GetAsync(shipmentPath);
        Assert.Equal(shipmentPath + "?done=insurance",
            (await owner.PostAsync(shipmentPath + "/insurance", signedPage, ("insurance", full.ToString()), ("insuranceAccepted", "true"))).Response.Headers.Location?.OriginalString);
        Assert.DoesNotContain("Signed on screen on", (await owner.GetAsync(shipmentPath)).Html, StringComparison.Ordinal);

        // The company decides staff may not change it: the choice is no longer offered and the server refuses it.
        (HttpResponseMessage _, string insurancePage) = await owner.GetAsync("/staff/insurance");
        Assert.Equal("/staff/insurance?done=settings", (await owner.PostAsync("/staff/insurance/settings", insurancePage, ("staff_may_change", "false"))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string locked) = await owner.GetAsync(shipmentPath);
        Assert.DoesNotContain("action=\"" + shipmentPath + "/insurance\"", locked, StringComparison.Ordinal);
        Assert.DoesNotContain("done=insurance", (await owner.PostAsync(shipmentPath + "/insurance", withParcel, ("insurance", ""), ("insuranceAccepted", "true"))).Response.Headers.Location?.OriginalString ?? string.Empty,
            StringComparison.Ordinal);

        // Claims step 3 (2026-11-08): the second parcel books it; its certificate keeps the value and the premium it was booked and invoiced with (design section 4).
        (HttpResponseMessage _, string second) = await owner.GetAsync(shipmentPath);
        await owner.PostAsync(shipmentPath + "/parcels", second, ("key", FormKey(second, shipmentPath + "/parcels")),
            ("weight", "1"), ("length", "20"), ("width", "10"), ("height", "10"), ("contents", "Charger"), ("value", "100"));

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(OperationsShipmentStatus.Booked, (await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == shipmentId)).Status);
            Vixly.Operations.Domain.Insurance.OperationsInsuranceCertificate booked = await context.InsuranceCertificates.AsNoTracking()
                .SingleAsync(item => item.ShipmentId == shipmentId && item.Status != Vixly.Operations.Domain.Insurance.OperationsCertificateStatus.Void);
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await context.Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == shipmentId);
            decimal invoiced = invoice.Lines.Where(line => line.ChargeKind == Vixly.Operations.Domain.Charges.OperationsChargeLineKind.Insurance).Sum(line => line.Amount);
            Assert.Equal((Vixly.Operations.Domain.Insurance.OperationsCertificateStatus.Final, (decimal?)500m, "USD"), (booked.Status, booked.DeclaredValue, booked.CurrencyCode));
            Assert.True(invoiced > 0m);
            Assert.Equal(invoiced, booked.Premium);
        }
    }

    // Slice 5E step 3: supplies at the counter, on the shipment being processed and ordered on their own.
    [SqlServerFact]
    public async Task Counter_SellsSupplies_OnTheShipmentUntilFinal_AndOnTheirOwn_WithDiscountsByPolicy()
    {
        Guid tenant = NewTenant("supplydesk", "Supply Desk");
        (CookieClient owner, string ownerKey) = await OwnerWithKeyAsync("supplydesk");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.supplies@example.com");
        Guid destination;
        (Guid tape, Guid boxM, Guid boxL) = (Guid.Empty, Guid.Empty, Guid.Empty);

        // A pickup point, air standard for everyone, and three supplies: tape (barcode 0123, 5 in stock), a medium box (10 or more at 2.00) and a large box.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            context.AddRange(haiti, pickup);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            Vixly.Operations.Domain.Supplies.OperationsSupply Supply(string code, string name, decimal price, string[] barcodes, Vixly.Operations.Domain.Supplies.OperationsSupplyBreak[]? breaks) =>
                Vixly.Operations.Domain.Supplies.OperationsSupply.Create(tenant, new Vixly.Operations.Domain.Supplies.OperationsSupplyDetails(code, name, null, null, null,
                    Vixly.Operations.Domain.Supplies.OperationsSupplyCategory.Boxes, true), barcodes, Vixly.Operations.Domain.Supplies.OperationsSupplyPrice.Create(price, breaks, null, now), now);
            Vixly.Operations.Domain.Supplies.OperationsSupply t = Supply("TAPE", "Packing tape", 4.50m, new[] { "0123" }, null);
            Vixly.Operations.Domain.Supplies.OperationsSupply m = Supply("BOX-M", "Medium box", 2.50m, Array.Empty<string>(), new[] { new Vixly.Operations.Domain.Supplies.OperationsSupplyBreak(10, 2.00m) });
            Vixly.Operations.Domain.Supplies.OperationsSupply l = Supply("BOX-L", "Large box", 3.75m, Array.Empty<string>(), null);
            context.AddRange(t, m, l);
            Vixly.Operations.Domain.Supplies.OperationsSupplyStock stock = Vixly.Operations.Domain.Supplies.OperationsSupplyStock.Create(tenant, t.Id, warehouse, now);
            Vixly.Operations.Domain.Supplies.OperationsSupplyMovement received = Vixly.Operations.Domain.Supplies.OperationsSupplyMovement.Received(tenant, t.Id, warehouse, 5, null, null, null, Guid.NewGuid(), Guid.NewGuid(), now);
            stock.Apply(received, now);
            context.AddRange(stock, received);
            await context.SaveChangesAsync();
            (destination, tape, boxM, boxL) = (pickup.Id, t.Id, m.Id, l.Id);
        }

        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
        Assert.NotEmpty(shipmentPath);

        // A scan of the barcode adds one tape; the item code scanned again adds another; the same form twice adds once (ADR-0019).
        (HttpResponseMessage _, string page) = await owner.GetAsync(shipmentPath);
        Assert.Contains("data-supplies", page, StringComparison.Ordinal);
        Assert.Contains("only be added before the last parcel", WebUtility.HtmlDecode(page), StringComparison.Ordinal);
        string key = Key();
        Assert.Equal(shipmentPath + "?done=supply", (await owner.PostAsync(shipmentPath + "/supplies", page, ("key", key), ("scan", "0123"))).Response.Headers.Location?.OriginalString);
        Assert.Equal(shipmentPath + "?done=supply", (await owner.PostAsync(shipmentPath + "/supplies", page, ("key", key), ("scan", "0123"))).Response.Headers.Location?.OriginalString);
        Assert.Equal(shipmentPath + "?done=supply", (await owner.PostAsync(shipmentPath + "/supplies", page, ("key", Key()), ("scan", "tape"))).Response.Headers.Location?.OriginalString);
        Assert.Contains("No supply in use matches", WebUtility.HtmlDecode((await owner.PostAsync(shipmentPath + "/supplies", page, ("key", Key()), ("scan", "zebra"))).Html), StringComparison.Ordinal);

        // A name matching two boxes lists them; the clerk picks the large one.
        string choices = WebUtility.HtmlDecode((await owner.PostAsync(shipmentPath + "/supplies", page, ("key", Key()), ("scan", "box"))).Html);
        Assert.Contains("Medium box", choices, StringComparison.Ordinal);
        Assert.Contains("Large box", choices, StringComparison.Ordinal);
        // None in stock: added with a warning (the company allows it by default, S-9).
        Assert.Equal(shipmentPath + "?done=supply_short", (await owner.PostAsync(shipmentPath + "/supplies", page, ("key", Key()), ("supply", boxL.ToString()))).Response.Headers.Location?.OriginalString);
        Assert.Contains("check the shelf", WebUtility.HtmlDecode((await owner.GetAsync(shipmentPath + "?done=supply_short")).Html), StringComparison.Ordinal);

        // The estimate counts them: 2 tapes 9.00, the large box 3.75.
        (HttpResponseMessage _, string withSupplies) = await owner.GetAsync(shipmentPath);
        string shown = WebUtility.HtmlDecode(withSupplies);
        Assert.Contains("2 × TAPE · Packing tape", shown, StringComparison.Ordinal);
        Assert.Contains("12.75 USD", shown, StringComparison.Ordinal);

        // Discounts by policy (10% per line by default): 5% with a reason is fine; 30% from a clerk needs an approval, a wrong one is refused.
        string tapeLine = Regex.Match(withSupplies, "action=\"(?<a>/staff/counter/sales/[0-9a-f-]{36}/lines/[0-9a-f-]{36})\"").Groups["a"].Value;
        Assert.NotEmpty(tapeLine);
        Assert.Contains("Give the reason for the discount.", WebUtility.HtmlDecode((await owner.PostAsync(tapeLine, withSupplies, ("key", Key()), ("shipment", ShipmentId(shipmentPath)),
            ("quantity", "2"), ("discount", "5"))).Html), StringComparison.Ordinal);
        using CookieClient clerk = await ClerkAsync(owner, "supplydesk");
        (HttpResponseMessage _, string clerkPage) = await clerk.GetAsync(shipmentPath);
        Assert.Equal(shipmentPath + "?done=line", (await clerk.PostAsync(tapeLine, clerkPage, ("key", Key()), ("shipment", ShipmentId(shipmentPath)), ("quantity", "2"), ("discount", "5"),
            ("reason", "Regular customer"))).Response.Headers.Location?.OriginalString);
        string needs = WebUtility.HtmlDecode((await clerk.PostAsync(tapeLine, clerkPage, ("key", Key()), ("shipment", ShipmentId(shipmentPath)), ("quantity", "2"),
            ("discount", "30"), ("reason", "Damaged roll"))).Html);
        Assert.Contains("above your limit", needs, StringComparison.Ordinal);
        string wrong = WebUtility.HtmlDecode((await clerk.PostAsync(tapeLine, clerkPage, ("key", Key()), ("shipment", ShipmentId(shipmentPath)), ("quantity", "2"),
            ("discount", "30"), ("reason", "Damaged roll"), ("approver_email", "grace@supplydesk.example"), ("approver_code", "123456"))).Html);
        Assert.Contains("The approval was not accepted.", wrong, StringComparison.Ordinal);
        Assert.Contains("A discount is from 0 to 99.99%", WebUtility.HtmlDecode((await owner.PostAsync(tapeLine, withSupplies, ("key", Key()), ("shipment", ShipmentId(shipmentPath)),
            ("quantity", "2"), ("discount", "100"), ("reason", "Free"))).Html), StringComparison.Ordinal);
        // The owner, who may approve discounts, types their email and the next code of their app on the clerk's screen.
        Assert.Equal(shipmentPath + "?done=line", (await clerk.PostAsync(tapeLine, clerkPage, ("key", Key()), ("shipment", ShipmentId(shipmentPath)), ("quantity", "2"),
            ("discount", "30"), ("reason", "Damaged roll"), ("approver_email", "grace@supplydesk.example"), ("approver_code", Code(ownerKey, DateTime.UtcNow.AddSeconds(30))))).Response.Headers.Location?.OriginalString);

        // The last parcel makes the shipment final: its supplies are sold from the stock; no more supplies on it.
        (HttpResponseMessage _, string beforeParcel) = await owner.GetAsync(shipmentPath);
        await owner.PostAsync(shipmentPath + "/parcels", beforeParcel, ("key", FormKey(beforeParcel, shipmentPath + "/parcels")),
            ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"), ("contents", "Clothes"), ("value", "40"));
        (HttpResponseMessage _, string final) = await owner.GetAsync(shipmentPath);
        Assert.DoesNotContain("name=\"scan\"", final, StringComparison.Ordinal);
        Assert.Contains("This shipment is final", WebUtility.HtmlDecode((await owner.PostAsync(shipmentPath + "/supplies", page, ("key", Key()), ("scan", "0123"))).Html), StringComparison.Ordinal);

        // Supplies on their own: an order, confirmed with its number and its stock; cancelled, the stock comes back.
        (HttpResponseMessage started, string _) = await owner.PostAsync(customerPath + "/orders", customerPage);
        string orderPath = started.Headers.Location?.OriginalString ?? string.Empty;
        Assert.Matches("^/staff/counter/orders/[0-9a-f-]{36}$", orderPath);
        Assert.Equal(orderPath, (await owner.PostAsync(customerPath + "/orders", customerPage)).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string order) = await owner.GetAsync(orderPath);
        // Review of 5E: a name with a space is searched, never taken for a broken barcode.
        Assert.Equal(orderPath + "?done=supply", (await owner.PostAsync(orderPath + "/supplies", order, ("key", Key()), ("scan", "Packing tape"))).Response.Headers.Location?.OriginalString);
        Assert.Equal(orderPath + "?done=confirmed", (await owner.PostAsync(orderPath + "/confirm", order)).Response.Headers.Location?.OriginalString);
        Assert.Matches("SO\\d{8}", (await owner.GetAsync(orderPath)).Html);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Supplies.OperationsSupplySale onShipment = await context.SupplySales.SingleAsync(sale => sale.ShipmentId != null);
            Assert.Equal(Vixly.Operations.Domain.Supplies.OperationsSupplySaleStatus.Confirmed, onShipment.Status);
            Vixly.Operations.Domain.Supplies.OperationsSupplySaleLine discounted = onShipment.Lines.Single(line => line.SupplyId == tape);
            Assert.Equal((30m, 6.30m), (discounted.DiscountPercent, discounted.Amount));
            Assert.NotNull(discounted.DiscountApprovedByUserId);
            Assert.Equal(2, (await context.SupplyStocks.SingleAsync(stock => stock.SupplyId == tape)).OnHand);
        }

        // Slice 5F (I-7): confirmed, the order has its invoice; it is cancelled by the void of that invoice, not here (the invoice test goes on from there).
        Assert.Contains("ask for the void of the invoice", WebUtility.HtmlDecode((await owner.PostAsync(orderPath + "/cancel", order)).Html), StringComparison.Ordinal);
        Assert.NotEqual(Guid.Empty, boxM);
    }

    // Slice 5F step 1: invoices issued by themselves at final and on a confirmed order, taxes by kind, credit notes and voids decided by another person.
    [SqlServerFact]
    public async Task Invoices_AreIssuedByThemselves_WithTaxesByKind_AndCorrectedOnlyWithAnotherPersonsApproval()
    {
        Guid tenant = NewTenant("invoiceco", "Invoice Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("invoiceco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana.invoices@example.com");
        Guid destination;
        Guid tape;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            context.AddRange(haiti, pickup);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            Vixly.Operations.Domain.Supplies.OperationsSupply t = Vixly.Operations.Domain.Supplies.OperationsSupply.Create(tenant, new Vixly.Operations.Domain.Supplies.OperationsSupplyDetails("TAPE",
                "Packing tape", "Ruban adhésif", null, null, Vixly.Operations.Domain.Supplies.OperationsSupplyCategory.Tape, true), new[] { "0123" },
                Vixly.Operations.Domain.Supplies.OperationsSupplyPrice.Create(4.50m, null, null, now), now);
            Vixly.Operations.Domain.Supplies.OperationsSupplyStock stock = Vixly.Operations.Domain.Supplies.OperationsSupplyStock.Create(tenant, t.Id, warehouse, now);
            Vixly.Operations.Domain.Supplies.OperationsSupplyMovement received = Vixly.Operations.Domain.Supplies.OperationsSupplyMovement.Received(tenant, t.Id, warehouse, 5, null, null, null, Guid.NewGuid(), Guid.NewGuid(), now);
            stock.Apply(received, now);
            context.AddRange(t, stock, received);

            // Owner, 2026-10-29 (B-4): the invoice prints the legal identity of the branch it is issued in.
            Guid originBranchId = (await context.Warehouses.SingleAsync(item => item.Id == warehouse)).BranchId;
            OperationsBranch origin = await context.Branches.SingleAsync(item => item.Id == originBranchId);
            origin.Update(new OperationsLocationDetails(origin.Code, origin.Name, origin.Address, origin.Phone, origin.Email, origin.OpeningHours, origin.ShowOnSite), origin.CountryCode,
                new OperationsBranchLegal("Northwind Freight Florida LLC", "EIN 12-3456789", "Licensed ocean intermediary."), origin.Status, now);
            await context.SaveChangesAsync();
            (destination, tape) = (pickup.Id, t.Id);
        }

        // Settings → Invoices: 7% on supplies, a line per kind, a note; a rate above 100% is refused.
        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/invoices");
        Assert.Contains("A tax rate is a percentage from 0 to 100", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/invoices", settingsPage, ("taxName", "Sales tax"),
            ("suppliesRate", "150"))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/settings/invoices?done=1", (await owner.PostAsync("/staff/settings/invoices", settingsPage, ("taxName", "Sales tax"), ("taxNumber", "TX-778"),
            ("freightRate", "0"), ("insuranceRate", "0"), ("suppliesRate", "7"), ("chargesRate", "0"), ("perKind", "true"), ("noteEn", "Pay at the counter."))).Response.Headers.Location?.OriginalString);

        // A shipment with two tapes becomes final at its parcel: its invoice is issued with it.
        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
        (HttpResponseMessage _, string page) = await owner.GetAsync(shipmentPath);
        await owner.PostAsync(shipmentPath + "/supplies", page, ("key", Key()), ("scan", "0123"));
        await owner.PostAsync(shipmentPath + "/supplies", page, ("key", Key()), ("scan", "0123"));
        (HttpResponseMessage _, string beforeParcel) = await owner.GetAsync(shipmentPath);
        await owner.PostAsync(shipmentPath + "/parcels", beforeParcel, ("key", FormKey(beforeParcel, shipmentPath + "/parcels")),
            ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"), ("contents", "Clothes"), ("value", "40"));
        string final = WebUtility.HtmlDecode((await owner.GetAsync(shipmentPath)).Html);
        string number = Regex.Match(final, "Invoice (?<n>INV\\d{8})").Groups["n"].Value;
        Assert.NotEmpty(number);
        Guid invoiceId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await context.Invoices.SingleAsync();
            Vixly.Operations.Domain.Shipments.OperationsShipment shipment = await context.Shipments.SingleAsync(item => item.Id == invoice.ShipmentId);
            Assert.Equal((number, Vixly.Operations.Domain.Billing.OperationsInvoiceKind.Shipment, warehouse, anaCode), (invoice.Number, invoice.Kind, invoice.WarehouseId, invoice.Party.CustomerCode));
            Assert.Equal(9.00m, invoice.Lines.Where(line => line.SupplyId == tape).Sum(line => line.Amount));
            // Only the supplies are taxed (7% of 9.00); the freight is what the shipment was booked at.
            Assert.Equal((0.63m, shipment.BookedTotal + 9.63m, "EIN 12-3456789", "Pay at the counter.\nLicensed ocean intermediary."),
                (invoice.TaxTotal, invoice.Total, invoice.Party.TaxNumber, invoice.Note));
            Assert.Equal("Northwind Freight Florida LLC", invoice.Party.CompanyName);
            invoiceId = invoice.Id;
        }

        // The list finds it by the customer's code; the invoice shows its lines and taxes; the PDF prints; the currency is now fixed.
        Assert.Contains(number, (await owner.GetAsync("/staff/invoices?q=" + anaCode)).Html, StringComparison.Ordinal);
        Assert.DoesNotContain(number, (await owner.GetAsync("/staff/invoices?q=nobody")).Html, StringComparison.Ordinal);
        string invoicePage = WebUtility.HtmlDecode((await owner.GetAsync("/staff/invoices/" + invoiceId)).Html);
        Assert.Contains("Packing tape (TAPE)", invoicePage, StringComparison.Ordinal);
        Assert.Contains("Sales tax · Supplies 7 %", invoicePage, StringComparison.Ordinal);
        (HttpResponseMessage pdf, string pdfText) = await owner.GetAsync("/staff/invoices/" + invoiceId + "/pdf");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", pdfText, StringComparison.Ordinal);
        Assert.Matches("name=\"currencyCode\" disabled", (await owner.GetAsync("/staff/settings")).Html);

        // A credit note for one tape (4.50, its tax 0.32), asked by the owner: one request at a time, and never decided by the one who asked.
        string tapeLine = Regex.Matches(invoicePage, "name=\"amount_(?<id>[0-9a-f]{32})\"").Last().Groups["id"].Value;
        Assert.Equal("/staff/invoices/" + invoiceId + "?done=requested", (await owner.PostAsync("/staff/invoices/" + invoiceId + "/credits", invoicePage, ("key", Key()),
            ("amount_" + tapeLine, "4.50"), ("reason", "Damaged roll"))).Response.Headers.Location?.OriginalString);
        Assert.Contains("already waiting for a decision", WebUtility.HtmlDecode((await owner.PostAsync("/staff/invoices/" + invoiceId + "/credits", invoicePage, ("key", Key()),
            ("amount_" + tapeLine, "1"), ("reason", "Again"))).Html), StringComparison.Ordinal);
        string waiting = WebUtility.HtmlDecode((await owner.GetAsync("/staff/invoices/" + invoiceId)).Html);
        Assert.Contains("Another person with the right to approve credits decides it.", waiting, StringComparison.Ordinal);
        string decide = Regex.Match(waiting, "/staff/invoices/credits/[0-9a-f-]{36}/decide").Value;
        Assert.Empty(decide);
        (HttpResponseMessage _, string requests) = await owner.GetAsync("/staff/invoices/credits");
        decide = Regex.Match(requests, "/staff/invoices/credits/[0-9a-f-]{36}/decide").Value;
        Assert.Empty(decide);

        // Finance, who may approve credits, approves it: numbered, and the invoice owes 4.82 less.
        using CookieClient finance = await PersonAsync(owner, "invoiceco", "Finance", "fin", "ops.invoices.view", "ops.credits.approve");
        (HttpResponseMessage _, string toApprove) = await finance.GetAsync("/staff/invoices/credits");
        Assert.Contains(number, toApprove, StringComparison.Ordinal);
        decide = Regex.Match(toApprove, "/staff/invoices/credits/[0-9a-f-]{36}/decide").Value;
        Assert.Equal("/staff/invoices/credits?done=approved", (await finance.PostAsync(decide, toApprove, ("approve", "true"), ("back", "credits"))).Response.Headers.Location?.OriginalString);
        Guid creditId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsCreditNote credit = await context.CreditNotes.SingleAsync();
            Assert.Matches("^CN\\d{8}$", credit.Number);
            Assert.Equal(4.82m, (await context.Invoices.SingleAsync(item => item.Id == invoiceId)).CreditedTotal);
            creditId = credit.Id;
        }

        Assert.Equal("application/pdf", (await owner.GetAsync("/staff/invoices/" + invoiceId + "/pdf?credit=" + creditId)).Response.Content.Headers.ContentType?.MediaType);

        // An order of one tape has its own invoice; it is cancelled only by the approved void of that invoice, and its stock comes back.
        (HttpResponseMessage started, string _) = await owner.PostAsync(customerPath + "/orders", customerPage);
        string orderPath = started.Headers.Location?.OriginalString ?? string.Empty;
        (HttpResponseMessage _, string order) = await owner.GetAsync(orderPath);
        await owner.PostAsync(orderPath + "/supplies", order, ("key", Key()), ("scan", "0123"));
        Assert.Equal(orderPath + "?done=confirmed", (await owner.PostAsync(orderPath + "/confirm", order)).Response.Headers.Location?.OriginalString);
        Assert.Matches("Invoice INV\\d{8}", WebUtility.HtmlDecode((await owner.GetAsync(orderPath)).Html));
        Assert.Contains("ask for the void of the invoice", WebUtility.HtmlDecode((await owner.PostAsync(orderPath + "/cancel", order)).Html), StringComparison.Ordinal);
        Guid orderInvoice;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await context.Invoices.SingleAsync(item => item.Kind == Vixly.Operations.Domain.Billing.OperationsInvoiceKind.SupplyOrder);
            Assert.Equal((4.82m, "Packing tape"), (invoice.Total, invoice.Lines.Single().Label));
            Assert.Equal(2, (await context.SupplyStocks.SingleAsync(stock => stock.SupplyId == tape)).OnHand);
            orderInvoice = invoice.Id;
        }

        string orderInvoicePage = (await owner.GetAsync("/staff/invoices/" + orderInvoice)).Html;
        Assert.Equal("/staff/invoices/" + orderInvoice + "?done=requested", (await owner.PostAsync("/staff/invoices/" + orderInvoice + "/credits", orderInvoicePage, ("key", Key()),
            ("void", "true"), ("reason", "Changed their mind"))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string financeView) = await finance.GetAsync("/staff/invoices/" + orderInvoice);
        decide = Regex.Match(financeView, "/staff/invoices/credits/[0-9a-f-]{36}/decide").Value;
        Assert.Equal("/staff/invoices/" + orderInvoice + "?done=approved", (await finance.PostAsync(decide, financeView, ("approve", "true"), ("back", "invoice"))).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(Vixly.Operations.Domain.Billing.OperationsInvoiceStatus.Voided, (await context.Invoices.SingleAsync(item => item.Id == orderInvoice)).Status);
            Assert.Equal(Vixly.Operations.Domain.Supplies.OperationsSupplySaleStatus.Cancelled, (await context.SupplySales.SingleAsync(sale => sale.ShipmentId == null)).Status);
            Assert.Equal(3, (await context.SupplyStocks.SingleAsync(stock => stock.SupplyId == tape)).OnHand);
        }

        // A clerk at the counter prints the invoices of the counter but has no invoices page.
        using CookieClient clerk = await ClerkAsync(owner, "invoiceco");
        Assert.Contains("You do not have the right to see invoices.", WebUtility.HtmlDecode((await clerk.GetAsync("/staff/invoices")).Html), StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await clerk.GetAsync("/staff/invoices/" + invoiceId + "/pdf")).Response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, (await finance.GetAsync("/staff/invoices/" + Guid.NewGuid() + "/pdf")).Response.StatusCode);
    }

    // Slice 5F step 2b: credit accounts: the credit department opens one; the cashier bills it and the shipment is released; above the limit the charge waits for another
    // person; paying at the cashier takes it off the account; the statement; a hold needs a reason and a close needs nothing owed.
    [SqlServerFact]
    public async Task Credit_TheCashierBillsTheAccount_AboveTheLimitTheCreditDepartmentDecides()
    {
        Guid tenant = NewTenant("creditco", "Credit Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("creditco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana.credit@example.com");
        Guid destination;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            context.AddRange(haiti, pickup);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            Vixly.Operations.Domain.Settings.OperationsTenantSettings settings = await context.TenantSettings.FirstOrDefaultAsync()
                ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(tenant, now);
            settings.RequireSecondFactor(true, now);
            settings.ChangeWork(Vixly.Operations.Domain.Settings.OperationsWeightUnit.Kilogram, Vixly.Operations.Domain.Settings.OperationsDimensionUnit.Centimetre, false, true,
                Vixly.Operations.Domain.Settings.OperationsDeliveryModes.Pickup, now);

            if (context.Entry(settings).State == EntityState.Detached)
            {
                context.Add(settings);
            }

            await context.SaveChangesAsync();
            destination = pickup.Id;
        }

        // Settings → Credit: 15 days; above the limit, ask the credit department.
        (HttpResponseMessage _, string creditSettings) = await owner.GetAsync("/staff/settings/credit");
        Assert.Equal("/staff/settings/credit?done=1", (await owner.PostAsync("/staff/settings/credit", creditSettings, ("terms", "15"), ("overLimit", "AskCreditDepartment"),
            ("statements", "true"))).Response.Headers.Location?.OriginalString);

        // Two final shipments with their invoices.
        string customerPath = "/staff/counter/customers/" + ana;
        async Task<Guid> ShipmentAsync()
        {
            (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
            (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
                ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
                ("recipientPhone", "+50937000000"));
            string path = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
            (HttpResponseMessage _, string before) = await owner.GetAsync(path);
            await owner.PostAsync(path + "/parcels", before, ("key", FormKey(before, path + "/parcels")), ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"),
                ("contents", "Clothes"), ("value", "40"));
            return Guid.Parse(path[^36..]);
        }

        Guid first = await ShipmentAsync();
        Guid second = await ShipmentAsync();
        Dictionary<Guid, Vixly.Operations.Domain.Billing.OperationsInvoice> invoices;

        async Task<Dictionary<Guid, Vixly.Operations.Domain.Billing.OperationsInvoice>> InvoicesAsync()
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Invoices.AsNoTracking().ToDictionaryAsync(invoice => invoice.ShipmentId!.Value);
        }

        invoices = await InvoicesAsync();
        string Money(decimal amount) => amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

        // The credit department opens Ana's account with exactly the first invoice as its limit; the same form twice is one account.
        // Credit accounts (owner, 2026-11-11, section 8): not before the company's contract is uploaded (a real PDF only).
        (HttpResponseMessage _, string accounts) = await owner.GetAsync("/staff/credit");
        (string, string)[] openForm = { ("code", anaCode), ("limit", Money(invoices[first].Total)), ("terms", "") };
        Assert.Contains("Upload your credit contract first", WebUtility.HtmlDecode((await owner.PostAsync("/staff/credit/accounts", accounts, openForm)).Html), StringComparison.Ordinal);
        (HttpResponseMessage _, string contractPage) = await owner.GetAsync("/staff/credit/contract");
        Assert.Contains("/samples/credit-contract-sample-fr.docx", contractPage, StringComparison.Ordinal);
        Assert.Contains("must be a PDF", WebUtility.HtmlDecode((await owner.PostFilesAsync("/staff/credit/contract", contractPage,
            new[] { ("file_en", "contract.pdf", System.Text.Encoding.ASCII.GetBytes("not a pdf at all, only words")) })).Html), StringComparison.Ordinal);
        byte[] contractPdf;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            contractPdf = scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsLabelRenderer>().RenderCreditTerms(
                new Vixly.Operations.Application.Billing.OperationsCreditTermsSheet("Credit Co", "Sample", null, 1m, 30, "USD", null, null, 1, new DateOnly(2026, 11, 11)));
        }

        Assert.Equal("/staff/credit/contract?done=1", (await owner.PostFilesAsync("/staff/credit/contract", contractPage, new[] { ("file_en", "contract.pdf", contractPdf) }))
            .Response.Headers.Location?.OriginalString);
        Assert.Equal("/staff/credit/customers/" + ana + "?done=opened", (await owner.PostAsync("/staff/credit/accounts", accounts, openForm)).Response.Headers.Location?.OriginalString);
        Assert.Equal("/staff/credit/customers/" + ana + "?done=opened", (await owner.PostAsync("/staff/credit/accounts", accounts, openForm)).Response.Headers.Location?.OriginalString);

        // Waiting for Ana's signature: the account shows it with the QR code; nothing can be charged; then she signs (here through the same service the portal calls).
        string waitingPage = WebUtility.HtmlDecode((await owner.GetAsync("/staff/credit/customers/" + ana)).Html);
        Assert.Contains("Waiting for the customer's signature since", waitingPage, StringComparison.Ordinal);
        Assert.Contains("data:image/svg+xml;base64,", waitingPage, StringComparison.Ordinal);
        Assert.Contains("on hold or closed", WebUtility.HtmlDecode((await owner.PostAsync("/staff/cashier/invoices/" + invoices[first].Id + "/bill-account",
            (await owner.GetAsync("/staff/cashier/invoices/" + invoices[first].Id)).Html)).Html), StringComparison.Ordinal);
        Assert.Contains(anaCode, (await owner.GetAsync("/staff/credit?filter=not_signed")).Html, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            IServiceProvider services = scope.ServiceProvider;
            Vixly.Operations.Domain.Billing.OperationsCreditAccount opened = (await services.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsCreditRepository>()
                .FindByCustomerAsync(ana, CancellationToken.None))!;
            Vixly.Operations.Application.Billing.OperationsCreditContracts contracts = services.GetRequiredService<Vixly.Operations.Application.Billing.OperationsCreditContracts>();
            (Vixly.Operations.Domain.Billing.OperationsCreditSignature signature, byte[] signedPdf) = await contracts.SignAsync(tenant, opened,
                (await services.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsCustomerRepository>().GetAsync(ana, CancellationToken.None))!,
                (await contracts.LatestAsync(CancellationToken.None))!, true, "Ana Pierre", "203.0.113.9", "Test browser", DateTimeOffset.UtcNow, CancellationToken.None);
            Assert.True(await services.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None));
            Assert.True(signedPdf.Length > contractPdf.Length);
            Assert.Equal((1, "Ana Pierre"), (signature.ContractVersion, signature.TypedName));
        }

        string signedPage = WebUtility.HtmlDecode((await owner.GetAsync("/staff/credit/customers/" + ana)).Html);
        Assert.Contains("by Ana Pierre (contract version 1)", signedPage, StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await owner.GetAsync("/staff/credit/customers/" + ana + "/signed")).Response.Content.Headers.ContentType?.MediaType);

        // The cashier bills the first invoice: on account, due in 15 days, the shipment released.
        string firstPath = "/staff/cashier/invoices/" + invoices[first].Id;
        (HttpResponseMessage _, string firstPage) = await owner.GetAsync(firstPath);
        Assert.Contains(firstPath + "/bill-account", firstPage, StringComparison.Ordinal);
        Assert.Equal(firstPath + "?done=billed", (await owner.PostAsync(firstPath + "/bill-account", firstPage)).Response.Headers.Location?.OriginalString);
        Vixly.Operations.Domain.Billing.OperationsInvoice billed = (await InvoicesAsync())[first];
        Assert.Equal((Vixly.Operations.Domain.Billing.OperationsPaymentState.OnAccount, true), (billed.PaymentState, billed.Released));
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow).AddDays(15), billed.DueOn);

        // Owner, 2026-10-28: charged to the account is a payment: the shipment gets its tracking number; the one still owed does not.
        async Task<string?> TrackingAsync(Guid shipmentId)
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Shipments.Where(item => item.Id == shipmentId).Select(item => item.TrackingNumber).SingleAsync();
        }

        Assert.NotNull(await TrackingAsync(first));
        Assert.Null(await TrackingAsync(second));
        Assert.Contains("Charged to account", WebUtility.HtmlDecode((await owner.GetAsync("/staff/shipments")).Html), StringComparison.Ordinal);

        // The second goes above the limit: it waits; the owner asked, so a finance person decides.
        string secondPath = "/staff/cashier/invoices/" + invoices[second].Id;
        (HttpResponseMessage _, string secondPage) = await owner.GetAsync(secondPath);
        Assert.Equal(secondPath + "?done=awaiting_credit", (await owner.PostAsync(secondPath + "/bill-account", secondPage)).Response.Headers.Location?.OriginalString);
        Assert.False((await InvoicesAsync())[second].Released);
        (HttpResponseMessage _, string charges) = await owner.GetAsync("/staff/credit/charges");
        Assert.Contains("You asked for this charge: another person decides it.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/credit/charges/" + invoices[second].Id, charges,
            ("approve", "true"))).Html), StringComparison.Ordinal);
        using CookieClient credit = await PersonWithSecondFactorAsync(owner, "creditco", "Credit", "credit", "ops.customers.credit");
        (HttpResponseMessage _, string toDecide) = await credit.GetAsync("/staff/credit/charges");
        Assert.Contains("Give a reason", WebUtility.HtmlDecode((await credit.PostAsync("/staff/credit/charges/" + invoices[second].Id, toDecide, ("approve", "false"))).Html),
            StringComparison.Ordinal);
        Assert.Equal("/staff/credit/charges?done=1", (await credit.PostAsync("/staff/credit/charges/" + invoices[second].Id, toDecide, ("approve", "true"))).Response.Headers.Location?.OriginalString);
        Assert.True((await InvoicesAsync())[second].Released);

        // The account: both owed, nothing available; the statement.
        string account = WebUtility.HtmlDecode((await owner.GetAsync("/staff/credit/customers/" + ana)).Html);
        Assert.Contains(invoices[first].Number, account, StringComparison.Ordinal);
        Assert.Contains(invoices[second].Number, account, StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await owner.GetAsync("/staff/credit/customers/" + ana + "/statement")).Response.Content.Headers.ContentType?.MediaType);

        // Credit accounts (owner, 2026-11-11): the cashier shows the balance; a charged invoice has no Pay, it is paid on the account.
        decimal balance = invoices[first].Total + invoices[second].Total;
        string cashier = WebUtility.HtmlDecode((await owner.GetAsync("/staff/cashier?customer=" + ana)).Html);
        Assert.Contains("Account balance: " + balance.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("en-US")), cashier, StringComparison.Ordinal);
        Assert.DoesNotContain("/staff/cashier/invoices/" + invoices[first].Id + "\"", cashier, StringComparison.Ordinal);
        Assert.DoesNotContain(firstPath + "/pay", (await owner.GetAsync(firstPath)).Html, StringComparison.Ordinal);

        // A payment of any amount on the account, in cash: the first charge in full, then 1.00 off the second; more than the balance is refused.
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", warehouse.ToString()), ("float", "100"));
        string deskPath = "/staff/cashier/accounts/" + ana;
        (HttpResponseMessage _, string desk) = await owner.GetAsync(deskPath);
        Assert.Contains("data-tenders-partial", desk, StringComparison.Ordinal);
        Assert.Contains("more than the balance", WebUtility.HtmlDecode((await owner.PostAsync(deskPath + "/pay", desk, ("key", Key()), ("warehouse", warehouse.ToString()),
            ("method_1", "Cash"), ("amount_1", Money(balance + 1m)))).Html), StringComparison.Ordinal);
        string payKey = Key();
        (string, string)[] payForm = { ("key", payKey), ("warehouse", warehouse.ToString()), ("method_1", "Cash"), ("amount_1", Money(invoices[first].Total + 1m)), ("given_1", Money(invoices[first].Total + 5m)) };
        (HttpResponseMessage received, string _) = await owner.PostAsync(deskPath + "/pay", desk, payForm);
        string receiptPath = received.Headers.Location?.OriginalString ?? string.Empty;
        Assert.Matches("^/staff/cashier/account-payments/[0-9a-f-]{36}$", receiptPath);
        Assert.Equal(receiptPath, (await owner.PostAsync(deskPath + "/pay", desk, payForm)).Response.Headers.Location?.OriginalString);
        Dictionary<Guid, Vixly.Operations.Domain.Billing.OperationsInvoice> afterPayment = await InvoicesAsync();
        Assert.Equal(Vixly.Operations.Domain.Billing.OperationsPaymentState.Paid, afterPayment[first].PaymentState);
        Assert.Equal(invoices[second].Total - 1m, afterPayment[second].Owed);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsAccountPayment made = await context.AccountPayments.AsNoTracking().SingleAsync();
            Assert.Equal((invoices[first].Total + 1m, balance, 4m), (made.Total, made.BalanceBefore, made.Change));
            Assert.StartsWith("RCP", made.Number, StringComparison.Ordinal);
            Assert.Equal(2, await context.Payments.CountAsync(payment => payment.AccountPaymentId == made.Id));
            Assert.Equal(100m + invoices[first].Total + 1m, (await context.CashDrawers.AsNoTracking().SingleAsync()).Expected);
        }

        string receipt = WebUtility.HtmlDecode((await owner.GetAsync(receiptPath)).Html);
        Assert.Contains(invoices[first].Number, receipt, StringComparison.Ordinal);
        Assert.Contains(invoices[second].Number, receipt, StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await owner.GetAsync(receiptPath + "/receipt")).Response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(receiptPath, (await owner.GetAsync("/staff/credit/customers/" + ana)).Html, StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await owner.GetAsync("/staff/credit/customers/" + ana + "/statement")).Response.Content.Headers.ContentType?.MediaType);

        // The credit department alone does not take payments: no Receive a payment (hidden as well as refused).
        Assert.DoesNotContain(deskPath, (await credit.GetAsync("/staff/credit/customers/" + ana)).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await credit.GetAsync(deskPath)).Response.StatusCode);

        // A hold needs a reason; a close needs nothing owed.
        string accountPath = "/staff/credit/customers/" + ana;
        (HttpResponseMessage _, string change) = await owner.GetAsync(accountPath);
        Assert.Contains("Give a reason", WebUtility.HtmlDecode((await owner.PostAsync(accountPath, change, ("limit", "50.00"), ("terms", ""), ("status", "OnHold"), ("reason", ""))).Html),
            StringComparison.Ordinal);
        Assert.Contains("can be closed only once nothing is owed", WebUtility.HtmlDecode((await owner.PostAsync(accountPath, change, ("limit", "50.00"), ("terms", ""), ("status", "Closed"),
            ("reason", "Moving away"))).Html), StringComparison.Ordinal);
        Assert.Equal(accountPath + "?done=changed", (await owner.PostAsync(accountPath, change, ("limit", "50.00"), ("terms", "20"), ("status", "OnHold"), ("reason", "Overdue")))
            .Response.Headers.Location?.OriginalString);

        // With the contract: a higher limit and new terms wait for Ana's signature; the account keeps its signed figures meanwhile.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Billing.OperationsCreditAccount changed = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().CreditAccounts.AsNoTracking()
                .SingleAsync(item => item.CustomerId == ana);
            Assert.Equal((invoices[first].Total, (int?)null, true, 20, 50m), (changed.Limit, changed.TermsDays, changed.AwaitsSignature, changed.PendingTermsDays!.Value, changed.PendingLimit!.Value));
        }
        Assert.Contains("Charged to the customer's credit account", WebUtility.HtmlDecode((await owner.GetAsync(secondPath)).Html), StringComparison.Ordinal);

        // The monthly notice: none the month it was opened, then once next month for an account with something owed.
        for (int round = 0; round < 2; round++)
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Application.Billing.OperationsStatementNotices notices = scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Billing.OperationsStatementNotices>();
            Assert.Equal(0, await notices.SendAsync(tenant, "creditco", DateTimeOffset.UtcNow, CancellationToken.None));
            Assert.Equal(round == 0 ? 1 : 0, await notices.SendAsync(tenant, "creditco", DateTimeOffset.UtcNow.AddMonths(1).AddDays(-DateTimeOffset.UtcNow.Day + 2), CancellationToken.None));
        }
    }

    // Slice 6A: bundles: the desk's ready groups, a bundle opened twice is one, the fill station refuses what does not belong (unpaid, unknown), warns past the target,
    // shows the shipment, takes out; closed with its weight and voided with a reason; a consolidated shipment repacked into a box that goes in whole.
    [SqlServerFact]
    public async Task Bundles_FillByScan_RefuseWhatDoesNotBelong_AndRepackConsolidatedShipments()
    {
        Guid tenant = NewTenant("bundleco", "Bundle Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("bundleco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.bundle@example.com");
        Guid destination;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup air = Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup.Create(tenant, "air_standard", now);
            air.Change(true, null, 1, 5, 5000m, true, now);
            context.AddRange(haiti, pickup, air);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            await context.SaveChangesAsync();
            destination = pickup.Id;
        }

        // Settings → Bundles: the company's types; consolidated shipments are repacked.
        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/bundles");
        Assert.Equal("/staff/settings/bundles?done=1", (await owner.PostAsync("/staff/settings/bundles", settingsPage, ("types", "Sack\nPallet"), ("rule", "Warn"), ("way", "Repack")))
            .Response.Headers.Location?.OriginalString);

        // Three final shipments: one to pay, one left unpaid, one consolidated with two parcels.
        string customerPath = "/staff/counter/customers/" + ana;
        async Task<Guid> ShipmentAsync(int parcels, bool consolidate)
        {
            (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
            List<(string, string)> fields = new() { ("key", FormKey(customerPage, customerPath + "/shipments")), ("origin", warehouse.ToString()), ("destination", destination.ToString()),
                ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", parcels.ToString(System.Globalization.CultureInfo.InvariantCulture)), ("recipient", "Jean Baptiste"),
                ("recipientPhone", "+50937000000") };
            if (consolidate)
            {
                fields.Add(("consolidate", "true"));
            }

            (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, fields.ToArray());
            string path = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;

            for (int piece = 0; piece < parcels; piece++)
            {
                (HttpResponseMessage _, string before) = await owner.GetAsync(path);
                await owner.PostAsync(path + "/parcels", before, ("key", FormKey(before, path + "/parcels")), ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"),
                    ("contents", "Clothes"), ("value", "40"));
            }

            return Guid.Parse(path[^36..]);
        }

        Guid paid = await ShipmentAsync(1, false);
        Guid unpaid = await ShipmentAsync(1, false);
        Guid consolidated = await ShipmentAsync(2, true);
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", warehouse.ToString()), ("float", "100"));
        Dictionary<Guid, string> numbers = new();

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();

            foreach (Vixly.Operations.Domain.Billing.OperationsInvoice invoice in await context.Invoices.Where(item => item.ShipmentId == paid || item.ShipmentId == consolidated).ToListAsync())
            {
                (HttpResponseMessage _, string payPage) = await owner.GetAsync("/staff/cashier/invoices/" + invoice.Id);
                await owner.PostAsync("/staff/cashier/invoices/" + invoice.Id + "/pay", payPage, ("key", Key()), ("method_1", "Cash"),
                    ("amount_1", invoice.Total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));
            }

            foreach (OperationsParcel parcel in await context.Parcels.Where(item => item.ShipmentId == paid || item.ShipmentId == unpaid || item.ShipmentId == consolidated).ToListAsync())
            {
                numbers[parcel.Id] = parcel.Number!;
            }
        }

        async Task<OperationsParcel> ParcelAsync(Guid shipment)
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Parcels.AsNoTracking().FirstAsync(item => item.ShipmentId == shipment);
        }

        // The desk: one parcel ready; the unpaid one and the consolidated ones (to repack first) wait.
        string desk = WebUtility.HtmlDecode((await owner.GetAsync("/staff/bundles")).Html);
        Assert.Contains("PAP1 · Capois", desk, StringComparison.Ordinal);
        Assert.Contains("shipments: 1", desk, StringComparison.Ordinal);

        // A bundle with a 2 kg target, opened twice with the same form: one bundle.
        (HttpResponseMessage _, string deskPage) = await owner.GetAsync("/staff/bundles");
        string bundleKey = Key();
        (string, string)[] bundleForm = { ("key", bundleKey), ("warehouse", warehouse.ToString()), ("destination", "w:" + destination.ToString("N")), ("service", "air_standard"), ("type", "Sack"),
            ("basis", "Weight"), ("target", "2") };
        string bundlePath = Regex.Match((await owner.PostAsync("/staff/bundles", deskPage, bundleForm)).Response.Headers.Location?.OriginalString ?? string.Empty,
            "^/staff/bundles/[0-9a-f-]{36}").Value;
        Assert.NotEmpty(bundlePath);
        Assert.StartsWith(bundlePath + "?", (await owner.PostAsync("/staff/bundles", deskPage, bundleForm)).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Contains("Choose one of the company’s bundle types.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/bundles", deskPage, ("key", Key()),
            ("warehouse", warehouse.ToString()), ("destination", "w:" + destination.ToString("N")), ("service", "air_standard"), ("type", "Crate"), ("basis", "Free"))).Html), StringComparison.Ordinal);
        string bundleNumber = Regex.Match((await owner.GetAsync(bundlePath)).Html, "Bundle (?<number>BD[0-9]+)").Groups["number"].Value;
        Assert.Matches("^BD\\d{8}$", bundleNumber);
        Assert.Equal("application/pdf", (await owner.GetAsync(bundlePath + "/label")).Response.Content.Headers.ContentType?.MediaType);

        // The fill station: the bundle's barcode first, then parcels.
        (HttpResponseMessage _, string station) = await owner.GetAsync("/staff/bundles/fill");
        Assert.Equal(bundlePath + "/fill", (await owner.PostAsync("/staff/bundles/fill", station, ("code", bundleNumber.ToLowerInvariant()))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string fill) = await owner.GetAsync(bundlePath + "/fill");
        Task<(HttpResponseMessage Response, string Html)> Scan(string code) => owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()), ("code", code));

        OperationsParcel waiting = await ParcelAsync(unpaid);
        Assert.Contains("Refused: its shipment is not paid yet.", WebUtility.HtmlDecode((await Scan(waiting.Number!)).Html), StringComparison.Ordinal);
        Assert.Contains("This barcode is not a parcel, a bundle or a box here.", WebUtility.HtmlDecode((await Scan("PK00000000")).Html), StringComparison.Ordinal);
        OperationsParcel loose = (await ParcelAsync(consolidated));
        Assert.Contains("is repacked first", WebUtility.HtmlDecode((await Scan(loose.Number!)).Html).Replace("’", "'", StringComparison.Ordinal), StringComparison.Ordinal);

        OperationsParcel ready = await ParcelAsync(paid);
        string added = (await Scan(ready.Number!)).Response.Headers.Location?.OriginalString ?? string.Empty;
        Assert.Equal(bundlePath + "/fill?note=past.added&parcel=" + ready.Id, added);
        string afterScan = WebUtility.HtmlDecode((await owner.GetAsync(added)).Html);
        Assert.Contains("The bundle is past its target.", afterScan, StringComparison.Ordinal);
        Assert.Contains("1 of 1 in bundles, 1 here", afterScan, StringComparison.Ordinal);
        Assert.Contains("note=repeat", (await Scan(ready.Number!)).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal((OperationsMilestone.Consolidated, true), ((await ParcelAsync(paid)).Milestone, (await ParcelAsync(paid)).BundleId is not null));

        // Taken out (a wrong scan): back to final; scanned again.
        (HttpResponseMessage _, string filled) = await owner.GetAsync(bundlePath + "/fill");
        Assert.Equal(bundlePath + "/fill?note=out", (await owner.PostAsync(bundlePath + "/take-out", filled, ("parcel", ready.Id.ToString()))).Response.Headers.Location?.OriginalString);
        Assert.Equal(OperationsMilestone.Booked, (await ParcelAsync(paid)).Milestone);
        await Scan(ready.Number!);

        // The consolidated shipment is repacked: its two parcels into one box, closed, then the box into the bundle.
        string boxes = WebUtility.HtmlDecode((await owner.GetAsync("/staff/bundles/boxes")).Html);
        Assert.Contains("Repacked into one box", boxes, StringComparison.Ordinal);
        (HttpResponseMessage started, string _) = await owner.PostAsync("/staff/bundles/boxes", (await owner.GetAsync("/staff/bundles/boxes")).Html, ("shipment", consolidated.ToString()), ("key", Key()));
        string boxPath = started.Headers.Location?.OriginalString ?? string.Empty;
        Assert.Matches("^/staff/bundles/boxes/[0-9a-f-]{36}$", boxPath);
        (HttpResponseMessage _, string boxPage) = await owner.GetAsync(boxPath);
        string boxNumber = Regex.Match(WebUtility.HtmlDecode(boxPage), "Repack box (?<number>CB[0-9]+)").Groups["number"].Value;
        Assert.Contains("Every parcel of the shipment", WebUtility.HtmlDecode((await owner.PostAsync(boxPath + "/scan", boxPage, ("key", Key()), ("code", loose.Number!))).Html) +
            WebUtility.HtmlDecode((await owner.PostAsync(boxPath + "/close", boxPage, ("weight", "6"), ("length", "40"), ("width", "30"), ("height", "20"))).Html), StringComparison.Ordinal);
        Assert.Contains("Close the box with its weight and size first.", WebUtility.HtmlDecode((await Scan(boxNumber)).Html), StringComparison.Ordinal);

        foreach (string number in numbers.Where(pair => pair.Key != loose.Id).Select(pair => pair.Value))
        {
            await owner.PostAsync(boxPath + "/scan", boxPage, ("key", Key()), ("code", number));
        }

        Assert.Contains("note=closed", (await owner.PostAsync(boxPath + "/close", boxPage, ("weight", "6"), ("length", "40"), ("width", "30"), ("height", "20"))).Response.Headers.Location
            ?.OriginalString, StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await owner.GetAsync(boxPath + "/label")).Response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("note=past.added", (await Scan(boxNumber)).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        string bundlePage = WebUtility.HtmlDecode((await owner.GetAsync(bundlePath)).Html);
        Assert.Contains(boxNumber, bundlePage, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Equal(Vixly.Operations.Domain.Bundles.OperationsConsolidationWay.Repack,
                (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Shipments.AsNoTracking().SingleAsync(item => item.Id == consolidated)).ConsolidationWay);
        }

        // Closed with its weight and size; voided with a reason, its parcels and box are ready again.
        (HttpResponseMessage _, string closePage) = await owner.GetAsync(bundlePath);
        Assert.Equal(bundlePath + "?done=closed", (await owner.PostAsync(bundlePath + "/close", closePage, ("weight", "9.5"), ("length", "60"), ("width", "40"), ("height", "40"))).Response
            .Headers.Location?.OriginalString);
        Assert.Contains("This bundle is not open.", WebUtility.HtmlDecode((await Scan(ready.Number!)).Html), StringComparison.Ordinal);
        (HttpResponseMessage _, string voidPage) = await owner.GetAsync(bundlePath);
        Assert.Contains("Give a short reason.", WebUtility.HtmlDecode((await owner.PostAsync(bundlePath + "/void", voidPage, ("reason", " "))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/bundles?done=voided", (await owner.PostAsync(bundlePath + "/void", voidPage, ("reason", "Wrong flight"))).Response.Headers.Location?.OriginalString);
        Assert.Equal((OperationsMilestone.Booked, (Guid?)null), ((await ParcelAsync(paid)).Milestone, (await ParcelAsync(paid)).BundleId));

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Bundles.OperationsRepackBox box = await context.RepackBoxes.AsNoTracking().SingleAsync();
            Assert.Equal((Vixly.Operations.Domain.Bundles.OperationsRepackBoxStatus.Closed, (Guid?)null), (box.Status, box.BundleId));
            Assert.Equal(new[] { "ops.tracking.bundle_closed", "ops.tracking.bundle_created", "ops.tracking.bundle_voided" },
                (await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectKind == OperationsTrackingSubject.Bundle).Select(item => item.Code).ToListAsync()).Order(StringComparer.Ordinal));
        }

        // A worker who only fills bundles cannot open one.
        using CookieClient worker = await PersonAsync(owner, "bundleco", "Bundler", "bundler", "ops.bundles.fill");
        (HttpResponseMessage _, string workerDesk) = await worker.GetAsync("/staff/bundles");
        Assert.DoesNotContain("action=\"/staff/bundles\"", workerDesk, StringComparison.Ordinal);
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await worker.PostAsync("/staff/bundles", workerDesk, bundleForm.Select(field => field.Item1 == "key" ? ("key", Key()) : field).ToArray())).Html).ToLowerInvariant(), StringComparison.Ordinal);
    }

    // Slice 6B step 1: carriers and rates; a dispatch takes a closed bundle, is closed with a leg, departs and arrives; the parcel follows and the customer sees it; manifests print.
    [SqlServerFact]
    public async Task Dispatch_ManifestsBundles_DepartsAndArrives_AndTheParcelFollows()
    {
        Guid tenant = NewTenant("dispatchco", "Dispatch Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("dispatchco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.dispatch@example.com");
        Guid destination;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup air = Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup.Create(tenant, "air_standard", now);
            air.Change(true, null, 1, 5, 5000m, true, now);
            context.AddRange(haiti, pickup, air);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            await context.SaveChangesAsync();
            destination = pickup.Id;
        }

        // Carriers: an airline with its prefix; a bad prefix and a second carrier of the same name are refused; a rate per kg from today.
        (HttpResponseMessage _, string carriersPage) = await owner.GetAsync("/staff/carriers");
        Assert.Contains("An airline prefix is three digits", WebUtility.HtmlDecode((await owner.PostAsync("/staff/carriers", carriersPage, ("name", "Ocean Line"), ("kind", "Ocean"),
            ("prefix", "123"))).Html), StringComparison.Ordinal);
        string carrierPath = (await owner.PostAsync("/staff/carriers", carriersPage, ("name", "Sky Cargo"), ("kind", "Air"), ("account", "ACC-77"), ("prefix", "123"))).Response.Headers.Location
            ?.OriginalString ?? string.Empty;
        Assert.Matches("^/staff/carriers/[0-9a-f-]{36}\\?done=saved$", carrierPath);
        Assert.Contains("Another carrier already has that name.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/carriers", carriersPage, ("name", "sky cargo"), ("kind", "Air"))).Html),
            StringComparison.Ordinal);
        string carrier = carrierPath[..carrierPath.IndexOf('?', StringComparison.Ordinal)];
        (HttpResponseMessage _, string carrierPage) = await owner.GetAsync(carrier);
        string today = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        Assert.Contains("Check the rate", WebUtility.HtmlDecode((await owner.PostAsync(carrier + "/rates", carrierPage, ("destination", "w:" + destination.ToString("N")), ("perBundle", "40"),
            ("starts", today))).Html), StringComparison.Ordinal);
        Assert.Equal(carrier + "?done=rate", (await owner.PostAsync(carrier + "/rates", carrierPage, ("destination", "w:" + destination.ToString("N")), ("perWeight", "2.5"), ("minimum", "50"),
            ("starts", today))).Response.Headers.Location?.OriginalString);
        Assert.Contains("50.00 USD", WebUtility.HtmlDecode((await owner.GetAsync(carrier)).Html), StringComparison.Ordinal);

        // One paid shipment, bundled and closed.
        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
        (HttpResponseMessage _, string shipmentPage) = await owner.GetAsync(shipmentPath);
        await owner.PostAsync(shipmentPath + "/parcels", shipmentPage, ("key", FormKey(shipmentPage, shipmentPath + "/parcels")), ("weight", "4"), ("length", "30"), ("width", "20"),
            ("height", "10"), ("contents", "Shoes"), ("value", "60"));
        Guid shipment = Guid.Parse(shipmentPath[^36..]);
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", warehouse.ToString()), ("float", "100"));
        OperationsParcel parcel;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await context.Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == shipment);
            (HttpResponseMessage _, string payPage) = await owner.GetAsync("/staff/cashier/invoices/" + invoice.Id);
            await owner.PostAsync("/staff/cashier/invoices/" + invoice.Id + "/pay", payPage, ("key", Key()), ("method_1", "Cash"),
                ("amount_1", invoice.Total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));
            parcel = await context.Parcels.AsNoTracking().SingleAsync(item => item.ShipmentId == shipment);
        }

        async Task<OperationsParcel> ParcelAsync()
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Parcels.AsNoTracking().SingleAsync(item => item.Id == parcel.Id);
        }

        (HttpResponseMessage _, string deskPage) = await owner.GetAsync("/staff/bundles");
        string bundlePath = Regex.Match((await owner.PostAsync("/staff/bundles", deskPage, ("key", Key()), ("warehouse", warehouse.ToString()), ("destination", "w:" + destination.ToString("N")),
            ("service", "air_standard"), ("basis", "Free"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/bundles/[0-9a-f-]{36}").Value;
        string bundleNumber = Regex.Match((await owner.GetAsync(bundlePath)).Html, "Bundle (?<number>BD[0-9]+)").Groups["number"].Value;
        (HttpResponseMessage _, string fill) = await owner.GetAsync(bundlePath + "/fill");
        await owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()), ("code", parcel.Number!));
        (HttpResponseMessage _, string closePage) = await owner.GetAsync(bundlePath);
        await owner.PostAsync(bundlePath + "/close", closePage, ("weight", "5"), ("length", "40"), ("width", "30"), ("height", "20"));
        Assert.Equal("application/pdf", (await owner.GetAsync(bundlePath + "/manifest")).Response.Content.Headers.ContentType?.MediaType);

        // A dispatch planned twice with the same form: one dispatch; the bundle fits it.
        (HttpResponseMessage _, string dispatchesPage) = await owner.GetAsync("/staff/dispatches");
        Assert.Contains("1 closed bundles not on a dispatch", WebUtility.HtmlDecode(dispatchesPage), StringComparison.Ordinal);
        (string, string)[] dispatchForm = { ("key", Key()), ("warehouse", warehouse.ToString()), ("destination", "w:" + destination.ToString("N")), ("service", "air_standard"),
            ("cutoff", DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd'T'HH:mm", System.Globalization.CultureInfo.InvariantCulture)) };
        string dispatchPath = Regex.Match((await owner.PostAsync("/staff/dispatches", dispatchesPage, dispatchForm)).Response.Headers.Location?.OriginalString ?? string.Empty,
            "^/staff/dispatches/[0-9a-f-]{36}").Value;
        Assert.NotEmpty(dispatchPath);
        Assert.StartsWith(dispatchPath + "?", (await owner.PostAsync("/staff/dispatches", dispatchesPage, dispatchForm)).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        (HttpResponseMessage _, string dispatchPage) = await owner.GetAsync(dispatchPath);
        Assert.Matches("Dispatch DSP\\d{8}", WebUtility.HtmlDecode(dispatchPage));
        Assert.Contains(bundleNumber, dispatchPage, StringComparison.Ordinal);

        // Closing needs a leg; the bundle is scanned in (twice: once); then a leg with the carrier; closed: the parcel is manifested and the bundle can no longer be voided.
        Assert.Equal(dispatchPath + "?done=bundle", (await owner.PostAsync(dispatchPath + "/bundles", dispatchPage, ("number", bundleNumber.ToLowerInvariant()))).Response.Headers.Location?.OriginalString);
        Assert.Equal(dispatchPath + "?done=bundle", (await owner.PostAsync(dispatchPath + "/bundles", dispatchPage, ("number", bundleNumber))).Response.Headers.Location?.OriginalString);
        Assert.Contains("A dispatch needs at least one bundle and one leg to close.", WebUtility.HtmlDecode((await owner.PostAsync(dispatchPath + "/close", dispatchPage)).Html),
            StringComparison.Ordinal);
        Assert.Equal(dispatchPath + "?done=leg", (await owner.PostAsync(dispatchPath + "/legs", dispatchPage, ("carrier", carrier[^36..]), ("kind", "Ground"), ("from", "MIA"), ("to", "PAP"),
            ("reference", "123-45678901"))).Response.Headers.Location?.OriginalString);
        Assert.Equal(dispatchPath + "?done=closed", (await owner.PostAsync(dispatchPath + "/close", dispatchPage)).Response.Headers.Location?.OriginalString);
        Assert.Equal(dispatchPath + "?done=closed", (await owner.PostAsync(dispatchPath + "/close", dispatchPage)).Response.Headers.Location?.OriginalString);
        Assert.Equal(OperationsMilestone.Manifested, (await ParcelAsync()).Milestone);
        (HttpResponseMessage _, string voidPage) = await owner.GetAsync(bundlePath);
        Assert.Contains("can no longer be voided", WebUtility.HtmlDecode((await owner.PostAsync(bundlePath + "/void", voidPage, ("reason", "Wrong flight"))).Html), StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await owner.GetAsync(dispatchPath + "/manifest")).Response.Content.Headers.ContentType?.MediaType);

        // Step 2: the shipment has its house number under the dispatch; its house air waybill and the letter of instruction print; the instructions are kept.
        string closedPage = WebUtility.HtmlDecode((await owner.GetAsync(dispatchPath)).Html);
        string dispatchNumber = Regex.Match(closedPage, "Dispatch (?<number>DSP[0-9]+)").Groups["number"].Value;
        Assert.Contains(dispatchNumber + "-001", closedPage, StringComparison.Ordinal);
        Assert.Contains("Worked out when the dispatch leaves", closedPage, StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await owner.GetAsync(dispatchPath + "/hawb?shipment=" + shipment)).Response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("application/pdf", (await owner.GetAsync(dispatchPath + "/hawb")).Response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(dispatchPath + "/hawb?shipment=" + Guid.NewGuid())).Response.StatusCode);
        Assert.Equal(dispatchPath + "?done=instructions", (await owner.PostAsync(dispatchPath + "/instructions", dispatchPage, ("collect", "false"), ("exportReference", "X20261021000001"),
            ("documents", "CommercialInvoice"), ("documents", "PackingList"), ("handling", "Keep dry"))).Response.Headers.Location?.OriginalString);
        Assert.Equal("application/pdf", (await owner.GetAsync(dispatchPath + "/sli")).Response.Content.Headers.ContentType?.MediaType);

        // The flight is cancelled after closing: the parcel goes back to consolidated, the bundle is free and its house numbers go.
        string firstPath = dispatchPath;
        Assert.Equal(firstPath + "?done=cancelled", (await owner.PostAsync(firstPath + "/cancel", dispatchPage, ("reason", "Flight cancelled"))).Response.Headers.Location?.OriginalString);
        Assert.Equal((OperationsMilestone.Consolidated, false), ((await ParcelAsync()).Milestone, (await owner.GetAsync(firstPath + "/hawb")).Response.IsSuccessStatusCode));

        // Planned again with two legs: the airline to SDQ, then a truck to PAP (the same leg form posted twice adds one leg).
        (HttpResponseMessage _, string desk2) = await owner.GetAsync("/staff/dispatches");
        dispatchPath = Regex.Match((await owner.PostAsync("/staff/dispatches", desk2, ("key", Key()), ("warehouse", warehouse.ToString()), ("destination", "w:" + destination.ToString("N")),
            ("service", "air_standard"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/dispatches/[0-9a-f-]{36}").Value;
        Assert.NotEqual(firstPath, dispatchPath);
        (HttpResponseMessage _, string planned) = await owner.GetAsync(dispatchPath);
        dispatchPage = planned;
        Assert.Contains(bundleNumber, dispatchPage, StringComparison.Ordinal);
        await owner.PostAsync(dispatchPath + "/bundles", dispatchPage, ("number", bundleNumber));
        string legKey = Key();
        (string, string)[] firstLeg = { ("key", legKey), ("carrier", carrier[^36..]), ("kind", "Air"), ("from", "MIA"), ("to", "SDQ"), ("reference", "45678901") };
        await owner.PostAsync(dispatchPath + "/legs", dispatchPage, firstLeg);
        await owner.PostAsync(dispatchPath + "/legs", dispatchPage, firstLeg);
        await owner.PostAsync(dispatchPath + "/legs", dispatchPage, ("key", Key()), ("kind", "Ground"), ("from", "SDQ"), ("to", "PAP"), ("driver", "Paul"));
        Assert.Equal(dispatchPath + "?done=closed", (await owner.PostAsync(dispatchPath + "/close", dispatchPage)).Response.Headers.Location?.OriginalString);
        dispatchNumber = Regex.Match(WebUtility.HtmlDecode((await owner.GetAsync(dispatchPath)).Html), "Dispatch (?<number>DSP[0-9]+)").Groups["number"].Value;
        await owner.PostAsync(dispatchPath + "/instructions", dispatchPage, ("collect", "false"), ("exportReference", "X20261021000001"), ("documents", "CommercialInvoice"), ("documents", "PackingList"));

        // The legs leave and arrive in order (the first by air: its carrier's kind): the parcel departed the origin, went in transit at SDQ and reached the destination country, at the times typed.
        Guid leg;
        Guid truck;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Dispatch.OperationsDispatch dispatch = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Dispatches.AsNoTracking()
                .SingleAsync(item => item.Status == Vixly.Operations.Domain.Dispatch.OperationsDispatchStatus.Closed);
            Assert.Equal(2, dispatch.Legs.Count);
            leg = dispatch.Legs.Single(item => item.Sequence == 1).Id;
            truck = dispatch.Legs.Single(item => item.Sequence == 2).Id;
            Assert.Equal(Vixly.Operations.Domain.Dispatch.OperationsCarrierKind.Air, dispatch.Legs.Single(item => item.Id == leg).Kind);
            Assert.Equal("123-45678901", dispatch.MasterWaybill(await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Carriers.AsNoTracking().ToDictionaryAsync(item => item.Id)));
        }

        // A few minutes ago, never yesterday: the carrier's rate starts today (two hours ago failed in the first hours of a UTC day).
        string at = DateTime.UtcNow.AddMinutes(-5).ToString("yyyy-MM-dd'T'HH:mm", System.Globalization.CultureInfo.InvariantCulture);
        Assert.Contains("Legs leave in order", WebUtility.HtmlDecode((await owner.PostAsync(dispatchPath + "/legs/" + leg + "/arrive", dispatchPage, ("at", at))).Html), StringComparison.Ordinal);
        Assert.Contains("Check the time", WebUtility.HtmlDecode((await owner.PostAsync(dispatchPath + "/legs/" + leg + "/depart", dispatchPage, ("at", DateTime.UtcNow.AddDays(2)
            .ToString("yyyy-MM-dd'T'HH:mm", System.Globalization.CultureInfo.InvariantCulture)))).Html), StringComparison.Ordinal);
        Assert.Equal(dispatchPath + "?done=departed", (await owner.PostAsync(dispatchPath + "/legs/" + leg + "/depart", dispatchPage, ("at", at))).Response.Headers.Location?.OriginalString);
        Assert.Equal(OperationsMilestone.DepartedOrigin, (await ParcelAsync()).Milestone);

        // The cost at departure: 5 kg chargeable at 2.50 is below the 50.00 minimum; the shipment carries it all. Corrected from the carrier's invoice, with a note.
        string departedPage = WebUtility.HtmlDecode((await owner.GetAsync(dispatchPath)).Html);
        Assert.Contains("50.00 USD", departedPage, StringComparison.Ordinal);
        Assert.Contains("Give a reason.", WebUtility.HtmlDecode((await owner.PostAsync(dispatchPath + "/cost", dispatchPage, ("total", "75"), ("note", ""))).Html), StringComparison.Ordinal);
        Assert.Equal(dispatchPath + "?done=cost", (await owner.PostAsync(dispatchPath + "/cost", dispatchPage, ("total", "75"), ("note", "Fuel surcharge"))).Response.Headers.Location?.OriginalString);
        Assert.Equal(dispatchPath + "?done=costed", (await owner.PostAsync(dispatchPath + "/recost", dispatchPage)).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Dispatch.OperationsDispatch costed = await context.Dispatches.AsNoTracking().SingleAsync(item => item.Status == Vixly.Operations.Domain.Dispatch.OperationsDispatchStatus.Departed);
            Assert.Equal((50m, 75m, "Fuel surcharge"), (costed.CostComputed!.Value, costed.CostTotal!.Value, costed.CostNote));
            Vixly.Operations.Domain.Dispatch.OperationsDispatchShipment row = await context.DispatchShipments.AsNoTracking().SingleAsync();
            Assert.Equal((dispatchNumber + "-001", 1, 75m), (row.HouseNumber, row.Pieces, row.CostShare!.Value));
            Assert.Equal(("X20261021000001", Vixly.Operations.Domain.Dispatch.OperationsDispatchDocuments.CommercialInvoice | Vixly.Operations.Domain.Dispatch.OperationsDispatchDocuments.PackingList),
                (costed.ExportReference, costed.Documents));
        }
        // Slice 8: the carrier's bill, entered by one person and approved by another, replaces the estimate in the shipment's cost; paid up to its amount.
        string billDay = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        string carrierId = carrier[^36..];
        (HttpResponseMessage _, string newBill) = await owner.GetAsync("/staff/bills/new");
        Assert.Contains("Sky Cargo", newBill, StringComparison.Ordinal);
        (string, string)[] billFields = { ("party", "Carrier:" + carrierId), ("reference", "SC-1001"), ("category", "Freight"), ("billedOn", billDay), ("dueOn", billDay), ("amount", "120.00"),
            ("share_number_0", dispatchNumber), ("share_amount_0", "110") };
        Assert.Contains("A share’s number is neither a dispatch nor a shipment.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/bills/new", newBill,
            billFields.Take(6).Append(("share_number_0", "DSP-NOPE")).Append(("share_amount_0", "10")).ToArray())).Html), StringComparison.Ordinal);
        string billPath = (await owner.PostAsync("/staff/bills/new", newBill, billFields)).Response.Headers.Location?.OriginalString ?? string.Empty;
        Assert.Matches("^/staff/bills/[0-9a-f-]{36}\\?done=saved$", billPath);
        billPath = billPath[..billPath.IndexOf('?', StringComparison.Ordinal)];
        Assert.Contains("A bill with that number from this vendor is already entered.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/bills/new", newBill, billFields)).Html),
            StringComparison.Ordinal);
        (HttpResponseMessage _, string ownBill) = await owner.GetAsync(billPath);
        Assert.DoesNotContain("/decide", ownBill, StringComparison.Ordinal);
        Assert.Contains("The bill changed since you opened it.", WebUtility.HtmlDecode((await owner.PostAsync(billPath + "/decide", ownBill, ("approve", "true"), ("version", "1"))).Html),
            StringComparison.Ordinal);

        async Task<(decimal? Billed, decimal Share)> CostAsync()
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            return ((await context.Dispatches.AsNoTracking().SingleAsync(item => item.Number == dispatchNumber)).BilledTotal,
                (await context.DispatchShipments.AsNoTracking().SingleAsync()).CostShare!.Value);
        }

        Assert.Equal(((decimal?)null, 75m), await CostAsync());
        using CookieClient finance = await PersonAsync(owner, "dispatchco", "Finance", "fin", "ops.bills.approve", "ops.costs.view");
        (HttpResponseMessage _, string toApprove) = await finance.GetAsync(billPath);
        Assert.Equal(billPath + "?done=approved", (await finance.PostAsync(billPath + "/decide", toApprove, ("approve", "true"), ("version", BillVersion(toApprove)))).Response.Headers.Location?.OriginalString);
        Assert.Equal(((decimal?)110m, 110m), await CostAsync());
        Assert.Contains("110.00 USD", WebUtility.HtmlDecode((await owner.GetAsync(dispatchPath)).Html), StringComparison.Ordinal);
        (HttpResponseMessage _, string toPay) = await finance.GetAsync(billPath);
        Assert.Contains("That is more than is still owed on the bill.", WebUtility.HtmlDecode((await finance.PostAsync(billPath + "/pay", toPay, ("paidOn", billDay), ("amount", "200"),
            ("method", "BankTransfer"))).Html), StringComparison.Ordinal);
        Assert.Equal(billPath + "?done=paid", (await finance.PostAsync(billPath + "/pay", toPay, ("paidOn", billDay), ("amount", "120.00"), ("method", "Cheque"), ("reference", "CHQ 512")))
            .Response.Headers.Location?.OriginalString);
        Assert.Contains("data-bill-status=\"Paid\"", (await finance.GetAsync(billPath)).Html, StringComparison.Ordinal);
        Assert.DoesNotContain("/void", (await finance.GetAsync(billPath)).Html, StringComparison.Ordinal);

        // Another vendor's bill put on the shipment itself (a customs broker): a direct cost of that shipment; the profit counts both.
        (HttpResponseMessage _, string vendorsPage) = await owner.GetAsync("/staff/vendors");
        Assert.Equal("/staff/vendors?done=saved", (await owner.PostAsync("/staff/vendors", vendorsPage, ("name", "Port Brokers"), ("category", "Customs"))).Response.Headers.Location
            ?.OriginalString);
        Guid shipmentForCost;
        string shipmentNumber;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Dispatch.OperationsDispatchShipment row = await context.DispatchShipments.AsNoTracking().SingleAsync();
            shipmentForCost = row.ShipmentId;
            shipmentNumber = (await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == row.ShipmentId)).Number!;
        }

        (HttpResponseMessage _, string brokerForm) = await owner.GetAsync("/staff/bills/new");
        string broker = Regex.Match(brokerForm, "value=\"(?<v>Vendor:[0-9a-f-]{36})\"").Groups["v"].Value;
        Assert.Contains("A dispatch takes only its carriers’ bills", WebUtility.HtmlDecode((await owner.PostAsync("/staff/bills/new", brokerForm, ("party", broker), ("reference", "PB-76"),
            ("category", "Customs"), ("billedOn", billDay), ("dueOn", billDay), ("amount", "40.00"), ("share_number_0", dispatchNumber), ("share_amount_0", "15"))).Html), StringComparison.Ordinal);
        string brokerPath = (await owner.PostAsync("/staff/bills/new", brokerForm, ("party", broker), ("reference", "PB-77"), ("category", "Customs"), ("billedOn", billDay), ("dueOn", billDay),
            ("amount", "40.00"), ("share_number_0", shipmentNumber.ToLowerInvariant()), ("share_amount_0", "15"))).Response.Headers.Location?.OriginalString ?? string.Empty;
        brokerPath = brokerPath[..brokerPath.IndexOf('?', StringComparison.Ordinal)];
        (HttpResponseMessage _, string brokerPage) = await finance.GetAsync(brokerPath);
        await finance.PostAsync(brokerPath + "/decide", brokerPage, ("approve", "true"), ("version", BillVersion(brokerPage)));

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Application.Payables.OperationsShipmentProfit profit = Assert.Single(await scope.ServiceProvider
                .GetRequiredService<Vixly.Operations.Application.Payables.OperationsProfitCalculator>().ForAsync(new[] { shipmentForCost }, CancellationToken.None));
            Assert.Equal((110m, 15m, false), (profit.CarrierCost, profit.DirectCost, profit.Estimated));
        }

        Assert.Equal(HttpStatusCode.OK, (await finance.GetAsync("/staff/profit")).Response.StatusCode);
        Assert.Contains("Profit per shipment", WebUtility.HtmlDecode((await finance.GetAsync("/staff/profit")).Html), StringComparison.Ordinal);
        Assert.Equal("text/csv", (await finance.GetAsync("/staff/profit/export")).Response.Content.Headers.ContentType?.MediaType);

        // Voided (nothing paid), the broker's bill stops counting.
        (HttpResponseMessage _, string brokerVoid) = await finance.GetAsync(brokerPath);
        Assert.Equal(brokerPath + "?done=voided", (await finance.PostAsync(brokerPath + "/void", brokerVoid, ("reason", "Entered twice"))).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Equal(0m, Assert.Single(await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Payables.OperationsProfitCalculator>()
                .ForAsync(new[] { shipmentForCost }, CancellationToken.None)).DirectCost);
        }

        Assert.Contains("A dispatch that has left cannot be cancelled.", WebUtility.HtmlDecode((await owner.PostAsync(dispatchPath + "/cancel", dispatchPage, ("reason", "Late"))).Html),
            StringComparison.Ordinal);
        Assert.Equal(dispatchPath + "?done=arrived", (await owner.PostAsync(dispatchPath + "/legs/" + leg + "/arrive", dispatchPage)).Response.Headers.Location?.OriginalString);
        Assert.Equal(OperationsMilestone.DepartedOrigin, (await ParcelAsync()).Milestone);
        Assert.Equal(dispatchPath + "?done=departed", (await owner.PostAsync(dispatchPath + "/legs/" + truck + "/depart", dispatchPage)).Response.Headers.Location?.OriginalString);
        Assert.Equal(OperationsMilestone.InTransit, (await ParcelAsync()).Milestone);
        Assert.Equal(dispatchPath + "?done=arrived", (await owner.PostAsync(dispatchPath + "/legs/" + truck + "/arrive", dispatchPage)).Response.Headers.Location?.OriginalString);
        Assert.Equal(OperationsMilestone.ArrivedDestinationCountry, (await ParcelAsync()).Milestone);
        Assert.Contains("Arrived", WebUtility.HtmlDecode((await owner.GetAsync(dispatchPath)).Html), StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            List<OperationsTrackingEvent> events = await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectId == parcel.Id).ToListAsync();
            OperationsTrackingEvent departed = events.Single(item => item.Code == "ops.tracking.departed_origin");
            Assert.Equal("air", departed.Arguments()["mode"]);
            Assert.True(Math.Abs((departed.OccurredUtc - DateTimeOffset.UtcNow.AddMinutes(-5)).TotalMinutes) < 2);
            Assert.Equal(2, events.Count(item => item.Code == "ops.tracking.manifested"));
            Assert.Single(events, item => item.Code == "ops.tracking.event_voided");
            Assert.Equal("SDQ", events.Single(item => item.Code == "ops.tracking.in_transit").Arguments()["place"]);
            Assert.Single(events, item => item.Code == "ops.tracking.arrived_destination_country");
            Guid second = Guid.Parse(dispatchPath[^36..]);
            Assert.Equal(new[] { "ops.tracking.dispatch_arrived", "ops.tracking.dispatch_arrived", "ops.tracking.dispatch_closed", "ops.tracking.dispatch_departed", "ops.tracking.dispatch_departed" },
                (await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectKind == OperationsTrackingSubject.Dispatch && item.SubjectId == second).Select(item => item.Code).ToListAsync())
                    .Order(StringComparer.Ordinal));
        }

        // A second dispatch, closed with nothing to close, is cancelled with a reason.
        (HttpResponseMessage _, string again) = await owner.GetAsync("/staff/dispatches");
        string secondPath = Regex.Match((await owner.PostAsync("/staff/dispatches", again, ("key", Key()), ("warehouse", warehouse.ToString()), ("destination", "w:" + destination.ToString("N")),
            ("service", "air_standard"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/dispatches/[0-9a-f-]{36}").Value;
        (HttpResponseMessage _, string secondPage) = await owner.GetAsync(secondPath);
        Assert.Contains("Give a reason.", WebUtility.HtmlDecode((await owner.PostAsync(secondPath + "/cancel", secondPage, ("reason", " "))).Html), StringComparison.Ordinal);
        Assert.Equal(secondPath + "?done=cancelled", (await owner.PostAsync(secondPath + "/cancel", secondPage, ("reason", "Flight full"))).Response.Headers.Location?.OriginalString);

        // Someone without the right sees neither page.
        using CookieClient worker = await PersonAsync(owner, "dispatchco", "Bundler", "bundler.dispatch", "ops.bundles.fill");
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await worker.GetAsync("/staff/dispatches")).Html).ToLowerInvariant(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await worker.GetAsync(dispatchPath)).Response.StatusCode);
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await worker.GetAsync("/staff/carriers")).Html).ToLowerInvariant(), StringComparison.Ordinal);
    }

    // Slice 6C: the events workspace finds a shipment by its number; notes stay internal; a delay on the shipment reaches its parcel and the customer (one email);
    // the company's own cause; a standard cause switched off; a void takes the copies with it; someone without the right sees nothing.
    [SqlServerFact]
    public async Task Events_RecordNotesDelaysAndExceptions_ReachTheParcels_AndAreVoidedWithTheirCopies()
    {
        Guid tenant = NewTenant("eventco", "Event Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("eventco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.events@example.com");
        Guid destination;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup air = Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup.Create(tenant, "air_standard", now);
            air.Change(true, null, 1, 5, 5000m, true, now);
            context.AddRange(haiti, pickup, air);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            await context.SaveChangesAsync();
            destination = pickup.Id;
        }

        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
        (HttpResponseMessage _, string shipmentPage) = await owner.GetAsync(shipmentPath);
        await owner.PostAsync(shipmentPath + "/parcels", shipmentPage, ("key", FormKey(shipmentPage, shipmentPath + "/parcels")), ("weight", "4"), ("length", "30"), ("width", "20"),
            ("height", "10"), ("contents", "Shoes"), ("value", "60"));
        Guid shipment = Guid.Parse(shipmentPath[^36..]);
        string number;
        OperationsParcel parcel;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            number = (await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == shipment)).Number!;
            parcel = await context.Parcels.AsNoTracking().SingleAsync(item => item.ShipmentId == shipment);
        }

        // Found by its number (typed in lower case); an unknown number is not found.
        (HttpResponseMessage _, string search) = await owner.GetAsync("/staff/events");
        Assert.Contains("Nothing with that number was found here.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/events", search, ("query", "NOPE123"))).Html), StringComparison.Ordinal);
        string timeline = (await owner.PostAsync("/staff/events", search, ("query", number.ToLowerInvariant()))).Response.Headers.Location?.OriginalString ?? string.Empty;
        Assert.Equal("/staff/events/Shipment/" + shipment, timeline);
        (HttpResponseMessage _, string page) = await owner.GetAsync(timeline);

        // A note needs its text and stays internal; a delay needs a cause; the same form posted twice records one.
        Assert.Contains("Write the note.", WebUtility.HtmlDecode((await owner.PostAsync(timeline, page, ("key", Key()), ("eventKind", "Note"), ("note", " "))).Html), StringComparison.Ordinal);
        Assert.Equal(timeline + "?done=recorded", (await owner.PostAsync(timeline, page, ("key", Key()), ("eventKind", "Note"), ("note", "Customer called about the shoes"))).Response.Headers.Location?.OriginalString);
        Assert.Contains("Choose a cause the company offers.", WebUtility.HtmlDecode((await owner.PostAsync(timeline, page, ("key", Key()), ("eventKind", "Delay"), ("cause", "nonsense"))).Html), StringComparison.Ordinal);
        string delayKey = Key();
        (string, string)[] delay = { ("key", delayKey), ("eventKind", "Delay"), ("cause", "weather"), ("message", "Storm in Miami") };
        Assert.Equal(timeline + "?done=recorded", (await owner.PostAsync(timeline, page, delay)).Response.Headers.Location?.OriginalString);
        Assert.Equal(timeline + "?done=recorded", (await owner.PostAsync(timeline, page, delay)).Response.Headers.Location?.OriginalString);
        string history = WebUtility.HtmlDecode((await owner.GetAsync(timeline)).Html);
        Assert.Contains("Delayed: Bad weather — Storm in Miami", history, StringComparison.Ordinal);
        Assert.Contains("Customer called about the shoes", history, StringComparison.Ordinal);
        Assert.Contains("Delayed: Bad weather — Storm in Miami · via " + number, WebUtility.HtmlDecode((await owner.GetAsync("/staff/events/Parcel/" + parcel.Id)).Html), StringComparison.Ordinal);

        Guid delayId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsTrackingEvent source = await context.TrackingEvents.AsNoTracking().SingleAsync(item => item.SubjectId == shipment && item.Code == "ops.tracking.delayed");
            delayId = source.Id;
            OperationsTrackingEvent copy = await context.TrackingEvents.AsNoTracking().SingleAsync(item => item.SubjectId == parcel.Id && item.Code == "ops.tracking.delayed");
            Assert.Equal((source.Id, OperationsTrackingVisibility.Customer), (copy.CausedByEventId!.Value, copy.Visibility));
            Assert.Equal(1, await context.OutboxMessages.AsNoTracking().CountAsync(item => item.Type == "ops.events.update.v1" && item.TenantId == tenant));
            Assert.Equal(OperationsTrackingVisibility.Internal, (await context.TrackingEvents.AsNoTracking().SingleAsync(item => item.Code == "ops.tracking.note")).Visibility);
        }

        // Settings → Events: the company's own cause (English required); a standard cause switched off is no longer offered; emails switched off.
        (HttpResponseMessage _, string settings) = await owner.GetAsync("/staff/settings/events");
        Assert.Contains("Check the text", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/events/causes", settings, ("kind", "Exception"), ("en", "<b>x</b>"))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/settings/events?done=1", (await owner.PostAsync("/staff/settings/events/causes", settings, ("kind", "Exception"), ("en", "Wrong size declared"),
            ("fr", "Mauvaise taille déclarée"))).Response.Headers.Location?.OriginalString);
        List<(string, string)> keep = Vixly.Operations.Domain.Events.OperationsEventReasons.Delay.Concat(Vixly.Operations.Domain.Events.OperationsEventReasons.Exception)
            .Where(code => code != "weather").Select(code => ("enabled", code)).ToList();
        Assert.Equal("/staff/settings/events?done=1", (await owner.PostAsync("/staff/settings/events", settings, keep.ToArray())).Response.Headers.Location?.OriginalString);
        string own;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            own = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().EventReasons.AsNoTracking().SingleAsync()).Code;
        }

        string parcelTimeline = "/staff/events/Parcel/" + parcel.Id;
        (HttpResponseMessage _, string parcelPage) = await owner.GetAsync(parcelTimeline);
        Assert.DoesNotContain("value=\"weather\"", parcelPage, StringComparison.Ordinal);
        Assert.Contains("Choose a cause the company offers.", WebUtility.HtmlDecode((await owner.PostAsync(parcelTimeline, parcelPage, ("key", Key()), ("eventKind", "Delay"), ("cause", "weather"))).Html),
            StringComparison.Ordinal);
        Assert.Equal(parcelTimeline + "?done=recorded", (await owner.PostAsync(parcelTimeline, parcelPage, ("key", Key()), ("eventKind", "Exception"), ("cause", own))).Response.Headers.Location?.OriginalString);
        Assert.Contains("Exception: Wrong size declared", WebUtility.HtmlDecode((await owner.GetAsync(parcelTimeline)).Html), StringComparison.Ordinal);

        // The delay voided with a reason: its copy on the parcel goes too; a copy cannot be voided alone.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Guid copyId = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().TrackingEvents.AsNoTracking().SingleAsync(item => item.CausedByEventId == delayId)).Id;
            Assert.Contains("Only an event recorded by hand here can be voided.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/events/void/" + copyId, page, ("reason", "x"))).Html),
                StringComparison.Ordinal);
        }

        Assert.Contains("Say why it is voided.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/events/void/" + delayId, page, ("reason", " "))).Html), StringComparison.Ordinal);
        Assert.Equal(timeline + "?done=voided", (await owner.PostAsync("/staff/events/void/" + delayId, page, ("reason", "Wrong shipment"))).Response.Headers.Location?.OriginalString);
        Assert.Equal(timeline + "?done=voided", (await owner.PostAsync("/staff/events/void/" + delayId, page, ("reason", "Wrong shipment"))).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(2, await context.TrackingEvents.AsNoTracking().CountAsync(item => item.Code == "ops.tracking.event_voided"));
        }

        // Someone without the right sees nothing.
        using CookieClient worker = await PersonAsync(owner, "eventco", "Bundler", "bundler.events", "ops.bundles.fill");
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await worker.PostAsync("/staff/events", (await worker.GetAsync("/staff/events")).Html, ("query", number))).Html)
            .ToLowerInvariant(), StringComparison.Ordinal);
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await worker.GetAsync(timeline)).Html).ToLowerInvariant(), StringComparison.Ordinal);
    }

    // Slice 5F step 4: cards through the company's own Stripe account: the keys checked and never shown again, a reader, Stripe's payment page as a QR code,
    // paid only on Stripe's signed word (once), a reader payment checked against Stripe; cards turned off.
    [SqlServerFact]
    public async Task Cards_ConnectStripe_PayOnThePageOrAReader_OnlyOnStripesWord()
    {
        Guid tenant = NewTenant("cardco", "Card Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("cardco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.card@example.com");
        Guid destination;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            context.AddRange(haiti, pickup);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            await context.SaveChangesAsync();
            destination = pickup.Id;
        }

        // Settings → Payments: wrong keys refused (shape, then Stripe); the right ones kept, only their last characters shown; the webhook's address given.
        const string secret = "sk_test_good51234567890ABCD";
        const string webhookSecret = "whsec_test_0123456789abcdef0123";
        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/payments");
        Assert.Contains("https://cardco.techcrafters.ltd/hooks/stripe", settingsPage, StringComparison.Ordinal);
        string connect = "/staff/settings/payments/card/connect";
        Assert.Contains("card=ops.cards.keys_invalid", (await owner.PostAsync(connect, settingsPage, ("secretKey", "sk_live_short"), ("publishableKey", "pk_test_x"),
            ("webhookSecret", webhookSecret))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Contains("card=ops.cards.keys_invalid", (await owner.PostAsync(connect, settingsPage, ("secretKey", "sk_test_wrong1234567890ABCD"),
            ("publishableKey", "pk_test_0123456789abcdefghij"), ("webhookSecret", webhookSecret))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        // 2026-11-03: a restricted key without Checkout Sessions is refused, and nothing is kept.
        _host.Cards.KeyWithoutCheckout = "sk_test_good51234567890NOCO";
        Assert.Contains("card=ops.cards.permissions_missing", (await owner.PostAsync(connect, settingsPage, ("secretKey", "sk_test_good51234567890NOCO"),
            ("publishableKey", "pk_test_0123456789abcdefghij"), ("webhookSecret", webhookSecret))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Contains("rk_", WebUtility.HtmlDecode(settingsPage), StringComparison.Ordinal);
        Assert.Equal("/staff/settings/payments?done=connected#cards", (await owner.PostAsync(connect, settingsPage, ("secretKey", secret),
            ("publishableKey", "pk_test_0123456789abcdefghij"), ("webhookSecret", webhookSecret))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string connected) = await owner.GetAsync("/staff/settings/payments");
        Assert.Contains("Cash Co Stripe", connected, StringComparison.Ordinal);
        Assert.Contains("ABCD", connected, StringComparison.Ordinal);
        Assert.DoesNotContain(secret, connected, StringComparison.Ordinal);
        Assert.DoesNotContain(webhookSecret, connected, StringComparison.Ordinal);
        Assert.Equal("/staff/settings/payments?done=saved#cards", (await owner.PostAsync("/staff/settings/payments/card/readers", connected, ("warehouse", warehouse.ToString()),
            ("label", "Front desk"), ("reader", "tmr_FrontDesk01"))).Response.Headers.Location?.OriginalString);
        Assert.Contains("card=ops.cards.reader_invalid", (await owner.PostAsync("/staff/settings/payments/card/readers", connected, ("warehouse", warehouse.ToString()),
            ("label", "Twice"), ("reader", "tmr_FrontDesk01"))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Billing.OperationsCardProvider kept = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().CardProviders.AsNoTracking().SingleAsync();
            Assert.DoesNotContain("good5", kept.SecretKeyProtected, StringComparison.Ordinal);
            Assert.DoesNotContain("0123456789abcdef", kept.WebhookSecretProtected, StringComparison.Ordinal);
        }

        // Two final shipments, each with its invoice.
        async Task<(Guid Id, decimal Owed)> InvoiceAsync(int nth)
        {
            string customerPath = "/staff/counter/customers/" + ana;
            (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
            (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
                ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"),
                ("recipient", "Jean Baptiste"), ("recipientPhone", "+50937000000"));
            string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
            (HttpResponseMessage _, string beforeParcel) = await owner.GetAsync(shipmentPath);
            await owner.PostAsync(shipmentPath + "/parcels", beforeParcel, ("key", FormKey(beforeParcel, shipmentPath + "/parcels")),
                ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"), ("contents", "Clothes"), ("value", "40"));
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Invoices.AsNoTracking()
                .OrderBy(item => item.CreatedUtc).ToListAsync())[nth];
            return (invoice.Id, invoice.Owed);
        }

        (Guid first, decimal owed) = await InvoiceAsync(0);
        string invoicePath = "/staff/cashier/invoices/" + first;
        (HttpResponseMessage _, string payPage) = await owner.GetAsync(invoicePath);
        Assert.Contains("Card: payment page (QR code)", WebUtility.HtmlDecode(payPage), StringComparison.Ordinal);
        Assert.Contains("Card on Front desk", WebUtility.HtmlDecode(payPage), StringComparison.Ordinal);
        Assert.DoesNotContain("<option value=\"Card\"", payPage, StringComparison.Ordinal);

        // Stripe's page: the QR code and its link; nothing is paid on the page's word.
        string chargePath = (await owner.PostAsync(invoicePath + "/card", payPage)).Response.Headers.Location!.OriginalString;
        Assert.Matches("^/staff/cashier/card/[0-9a-f-]{36}$", chargePath);
        Guid chargeId = Guid.Parse(chargePath[^36..]);
        string session = "cs_test_" + chargeId.ToString("N");
        Assert.Equal(owed, _host.Cards.Asked[session].Amount);
        Assert.Equal("https://cardco.techcrafters.ltd/staff/cashier/card/" + chargeId, _host.Cards.Asked[session].ReturnUrl);
        (HttpResponseMessage _, string waiting) = await owner.GetAsync(chargePath);
        Assert.Contains("data:image/svg+xml;base64,", waiting, StringComparison.Ordinal);
        Assert.Contains("https://checkout.stripe.com/c/pay/" + session, waiting, StringComparison.Ordinal);
        Assert.Contains("data-card-status=\"started\"", waiting, StringComparison.Ordinal);

        // Stripe's webhook: refused unsigned or signed with another secret; signed right, recorded once (sent twice).
        string Money(decimal amount) => (amount * 100m).ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        string payload = "{\"id\":\"evt_1\",\"type\":\"checkout.session.completed\",\"data\":{\"object\":{\"id\":\"" + session + "\",\"payment_status\":\"paid\",\"status\":\"complete\","
            + "\"payment_intent\":\"pi_test_" + chargeId.ToString("N") + "\",\"amount_total\":" + Money(owed) + ",\"currency\":\"usd\",\"metadata\":{\"vixly_charge\":\"" + chargeId + "\"}}}}";

        async Task<HttpStatusCode> HookAsync(string body, string? key)
        {
            using HttpClient stripe = _host.Client("cardco.techcrafters.ltd");
            using HttpRequestMessage request = new(HttpMethod.Post, "/hooks/stripe") { Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json") };

            if (key is not null)
            {
                string stamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture);
                byte[] mac = System.Security.Cryptography.HMACSHA256.HashData(System.Text.Encoding.UTF8.GetBytes(key), System.Text.Encoding.UTF8.GetBytes(stamp + "." + body));
                request.Headers.Add("Stripe-Signature", "t=" + stamp + ",v1=" + Convert.ToHexStringLower(mac));
            }

            return (await stripe.SendAsync(request)).StatusCode;
        }

        Assert.Equal(HttpStatusCode.BadRequest, await HookAsync(payload, null));
        Assert.Equal(HttpStatusCode.BadRequest, await HookAsync(payload, "whsec_someone_else_0123456789"));
        Assert.Contains("data-card-status=\"started\"", (await owner.GetAsync(chargePath)).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, await HookAsync(payload, webhookSecret));
        Assert.Equal(HttpStatusCode.OK, await HookAsync(payload, webhookSecret));
        string paidPage = WebUtility.HtmlDecode((await owner.GetAsync(chargePath)).Html);
        Assert.Contains("Paid by card: Stripe confirmed it.", paidPage, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsPayment payment = await context.Payments.AsNoTracking().SingleAsync(item => item.InvoiceId == first);
            Assert.Equal(Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Card, Assert.Single(payment.Tenders).Method);
            Assert.Equal("pi_test_" + chargeId.ToString("N"), payment.Tenders[0].Reference);
            Assert.Equal(0m, (await context.Invoices.AsNoTracking().SingleAsync(item => item.Id == first)).Owed);
        }

        // A reader: Stripe asked to take the card on it; paid there, the check against Stripe records it (no webhook needed).
        (Guid second, decimal secondOwed) = await InvoiceAsync(1);
        (HttpResponseMessage _, string secondPage) = await owner.GetAsync("/staff/cashier/invoices/" + second);
        Guid readerId = Guid.Parse(Regex.Match(secondPage, "name=\"reader\" value=\"(?<id>[0-9a-f-]{36})\"").Groups["id"].Value);
        string readerPath = (await owner.PostAsync("/staff/cashier/invoices/" + second + "/card", secondPage, ("reader", readerId.ToString()))).Response.Headers.Location!.OriginalString;
        Guid readerCharge = Guid.Parse(readerPath[^36..]);
        Assert.Contains("process:tmr_FrontDesk01", _host.Cards.ReaderCalls);
        Assert.Contains("Waiting for the card on Front desk", WebUtility.HtmlDecode((await owner.GetAsync(readerPath)).Html), StringComparison.Ordinal);
        _host.Cards.Pay("pi_test_" + readerCharge.ToString("N"));
        Assert.Contains("Paid by card", WebUtility.HtmlDecode((await owner.GetAsync(readerPath)).Html), StringComparison.Ordinal);
        Assert.Equal(secondOwed, _host.Cards.Asked["pi_test_" + readerCharge.ToString("N")].Amount);

        // Second review: a card refund Stripe does not answer stays pending (the amount reserved) and is finished from the invoice, once at Stripe.
        using CookieClient finance = await PersonAsync(owner, "cardco", "Finance", "fin", "ops.invoices.view", "ops.credits.approve");
        string creditPage = (await owner.GetAsync("/staff/invoices/" + first)).Html;
        string line = Regex.Match(creditPage, "name=\"amount_(?<id>[0-9a-f]{32})\"").Groups["id"].Value;
        await owner.PostAsync("/staff/invoices/" + first + "/credits", creditPage, ("key", Key()), ("amount_" + line, "1.00"), ("reason", "Goodwill"));
        (HttpResponseMessage _, string toApprove) = await finance.GetAsync("/staff/invoices/credits");
        await finance.PostAsync(Regex.Match(toApprove, "/staff/invoices/credits/[0-9a-f-]{36}/decide").Value, toApprove, ("approve", "true"), ("back", "credits"));
        string refundable = (await owner.GetAsync("/staff/invoices/" + first)).Html;
        _host.Cards.RefundUnavailableOnce = true;
        Assert.Contains("why=ops.cards.provider_unavailable", (await owner.PostAsync("/staff/invoices/" + first + "/refunds", refundable, ("key", Key()), ("method", "Card"),
            ("amount", "1.00"), ("reason", "Goodwill"))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        string pendingPage = (await owner.GetAsync("/staff/invoices/" + first)).Html;
        Assert.Contains("data-refund-pending", pendingPage, StringComparison.Ordinal);
        Assert.Empty(_host.Cards.Refunds);
        string pendingKey = Regex.Match(pendingPage, "data-refund-pending>.*?name=\"key\" value=\"(?<key>[0-9a-f]{32})\"", RegexOptions.Singleline).Groups["key"].Value;
        Assert.Equal("/staff/invoices/" + first + "?done=refunded", (await owner.PostAsync("/staff/invoices/" + first + "/refunds", pendingPage, ("key", pendingKey), ("method", "Card"),
            ("amount", "1.00"), ("reason", "Goodwill"))).Response.Headers.Location?.OriginalString);
        Assert.Equal(("pi_test_" + chargeId.ToString("N"), 1.00m), Assert.Single(_host.Cards.Refunds));
        Assert.DoesNotContain("data-refund-pending", (await owner.GetAsync("/staff/invoices/" + first)).Html, StringComparison.Ordinal);

        // Review: a cancelled page is expired at Stripe first; one Stripe already took is recorded as paid instead of cancelled.
        (Guid third, decimal _) = await InvoiceAsync(2);
        (HttpResponseMessage _, string thirdPage) = await owner.GetAsync("/staff/cashier/invoices/" + third);
        string thirdPath = (await owner.PostAsync("/staff/cashier/invoices/" + third + "/card", thirdPage)).Response.Headers.Location!.OriginalString;
        string thirdSession = "cs_test_" + thirdPath[^36..].Replace("-", string.Empty, StringComparison.Ordinal);
        _host.Cards.Pay(thirdSession);
        await owner.PostAsync(thirdPath + "/cancel", (await owner.GetAsync(thirdPath)).Html);
        Assert.Contains("Paid by card", WebUtility.HtmlDecode((await owner.GetAsync(thirdPath)).Html), StringComparison.Ordinal);

        // Review: disconnecting closes at Stripe what is still open, so nothing is paid on an account no longer read.
        (Guid fourth, decimal _) = await InvoiceAsync(3);
        (HttpResponseMessage _, string fourthPage) = await owner.GetAsync("/staff/cashier/invoices/" + fourth);
        string fourthPath = (await owner.PostAsync("/staff/cashier/invoices/" + fourth + "/card", fourthPage)).Response.Headers.Location!.OriginalString;
        string fourthSession = "cs_test_" + fourthPath[^36..].Replace("-", string.Empty, StringComparison.Ordinal);
        Assert.False(_host.Cards.Payments[fourthSession].Over);

        // Owner, 2026-10-26: payments added one by one, the card last for the rest. The cash waits for the card and needs the cashier's drawer.
        (Guid fifth, decimal fifthOwed) = await InvoiceAsync(4);
        string fifthPath = "/staff/cashier/invoices/" + fifth;
        (HttpResponseMessage _, string fifthPage) = await owner.GetAsync(fifthPath);
        Assert.Contains("data-tenders-card", fifthPage, StringComparison.Ordinal);
        Assert.Contains("Two different cards can't be used on the same invoice.", WebUtility.HtmlDecode(fifthPage), StringComparison.Ordinal);
        (HttpResponseMessage noDrawer, string refusedSplit) = await owner.PostAsync(fifthPath + "/card", fifthPage, ("method_1", "Cash"), ("amount_1", "1.00"), ("given_1", "5.00"));
        Assert.Equal(HttpStatusCode.OK, noDrawer.StatusCode);
        Assert.Contains("Open your cash drawer at this warehouse", WebUtility.HtmlDecode(refusedSplit), StringComparison.Ordinal);
        Assert.Contains("name=\"amount_1\" value=\"1.00\"", refusedSplit, StringComparison.Ordinal);
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", warehouse.ToString()), ("float", "100"));
        Assert.Contains("there is nothing left for the card", (await owner.PostAsync(fifthPath + "/card", fifthPage, ("method_1", "Cash"),
            ("amount_1", fifthOwed.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)))).Html, StringComparison.Ordinal);
        string splitPath = (await owner.PostAsync(fifthPath + "/card", fifthPage, ("method_1", "Cash"), ("amount_1", "1.00"), ("given_1", "5.00"))).Response.Headers.Location!.OriginalString;
        string splitSession = "cs_test_" + splitPath[^36..].Replace("-", string.Empty, StringComparison.Ordinal);
        Assert.Equal(fifthOwed - 1.00m, _host.Cards.Asked[splitSession].Amount);
        Assert.Contains("Plus 1.00 USD in the other payments, recorded when the card is approved.", WebUtility.HtmlDecode((await owner.GetAsync(splitPath)).Html), StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.False(await context.Payments.AnyAsync(item => item.InvoiceId == fifth));
        }

        _host.Cards.Pay(splitSession);
        Assert.Contains("Paid by card", WebUtility.HtmlDecode((await owner.GetAsync(splitPath)).Html), StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsPayment split = await context.Payments.AsNoTracking().SingleAsync(item => item.InvoiceId == fifth);
            Assert.Equal(new[] { Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Cash, Vixly.Operations.Domain.Billing.OperationsPaymentMethod.Card },
                split.Tenders.Select(tender => tender.Method).ToArray());
            Assert.Equal(4.00m, split.Change);
            Assert.NotNull(split.DrawerId);
            Assert.Equal(0m, (await context.Invoices.AsNoTracking().SingleAsync(item => item.Id == fifth)).Owed);
        }

        // Owner, 2026-10-27: the cashier makes a shipment pay at the destination, and back, while nothing is paid; only when the company allows it.
        (Guid sixth, decimal _) = await InvoiceAsync(5);
        string sixthPath = "/staff/cashier/invoices/" + sixth;
        Assert.DoesNotContain("data-collect=", (await owner.GetAsync(sixthPath)).Html, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Settings.OperationsTenantSettings settings = await context.TenantSettings.SingleAsync();
            settings.ChangeWork(settings.WeightUnit, settings.DimensionUnit, true, settings.AllowCredit, settings.DeliveryModes, DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }

        (HttpResponseMessage _, string sixthPage) = await owner.GetAsync(sixthPath);
        Assert.Contains("data-collect=\"off\"", sixthPage, StringComparison.Ordinal);
        Assert.Equal(sixthPath + "?done=collect_on", (await owner.PostAsync(sixthPath + "/collect", sixthPage, ("collect", "true"), ("reason", "Pays in Haiti"))).Response.Headers.Location?.OriginalString);
        string collectPage = WebUtility.HtmlDecode((await owner.GetAsync(sixthPath + "?done=collect_on")).Html);
        Assert.Contains("Reprint the waybill", collectPage, StringComparison.Ordinal);
        Assert.Contains("data-collect=\"on\"", collectPage, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsInvoice collected = await context.Invoices.AsNoTracking().SingleAsync(item => item.Id == sixth);
            Assert.True(collected.PayAtDestination);
            Assert.True((await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == collected.ShipmentId)).FreightCollect);
        }

        Assert.Equal(sixthPath + "?done=collect_off", (await owner.PostAsync(sixthPath + "/collect", collectPage, ("collect", "false"))).Response.Headers.Location?.OriginalString);

        // Cards turned off: not offered at the cashier.
        (HttpResponseMessage _, string again) = await owner.GetAsync("/staff/settings/payments");
        await owner.PostAsync("/staff/settings/payments/card/accept", again, ("accept", "false"));
        Assert.DoesNotContain("Card: payment page", WebUtility.HtmlDecode((await owner.GetAsync("/staff/cashier/invoices/" + second)).Html), StringComparison.Ordinal);

        (HttpResponseMessage _, string beforeDisconnect) = await owner.GetAsync("/staff/settings/payments");
        Assert.Equal("/staff/settings/payments?done=disconnected#cards", (await owner.PostAsync("/staff/settings/payments/card/disconnect", beforeDisconnect)).Response.Headers.Location?.OriginalString);
        Assert.True(_host.Cards.Payments[fourthSession].Over);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.False(await context.CardCharges.AnyAsync(item => item.Status == Vixly.Operations.Domain.Billing.OperationsCardChargeStatus.Started));
            Assert.Equal(0m, (await context.Invoices.AsNoTracking().SingleAsync(item => item.Id == third)).Owed);
        }
    }

    // Slice 5F step 2: the cashier: payment methods, a drawer, cash with change, Zelle verified by finance, a refund after a credit note, the drawer closed with its difference.
    [SqlServerFact]
    public async Task Cashier_TakesPaymentsInFull_ZelleWaitsForFinance_AndDrawersBalance()
    {
        Guid tenant = NewTenant("cashco", "Cash Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("cashco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana.cash@example.com");
        Guid destination;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            context.AddRange(haiti, pickup);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            await context.SaveChangesAsync();
            destination = pickup.Id;
        }

        // Settings → Payments: Zelle needs its details and terms (owner, 2026-12-03: published under Terms and privacy); then cash, Zelle, cheque and MonCash.
        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/payments");
        Assert.Contains("data-zelle-terms=\"none\"", settingsPage, StringComparison.Ordinal);
        Assert.Contains("Zelle needs a Zelle tag", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/payments", settingsPage, ("cash", "true"), ("zelle", "true"))).Html),
            StringComparison.Ordinal);
        await PublishZelleTermsAsync(owner, "Write the shipment number in the memo. Your shipment waits until we see the money.");
        (HttpResponseMessage _, settingsPage) = await owner.GetAsync("/staff/settings/payments");
        Assert.Contains("data-zelle-terms=\"set\"", settingsPage, StringComparison.Ordinal);
        Assert.Equal("/staff/settings/payments?done=1", (await owner.PostFilesAsync("/staff/settings/payments", settingsPage, new[] { ("qr", "zelle.png", Png()) }, ("cash", "true"),
            ("zelle", "true"), ("cheque", "true"), ("other1", "MonCash"), ("zelleTag", "@cashco"), ("zelleName", "Cash Co LLC"))).Response.Headers.Location?.OriginalString);
        Assert.Equal("image/png", (await owner.GetAsync("/staff/settings/payments/zelle-qr")).Response.Content.Headers.ContentType?.MediaType);

        // A final shipment and its invoice.
        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
        (HttpResponseMessage _, string beforeParcel) = await owner.GetAsync(shipmentPath);
        await owner.PostAsync(shipmentPath + "/parcels", beforeParcel, ("key", FormKey(beforeParcel, shipmentPath + "/parcels")),
            ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"), ("contents", "Clothes"), ("value", "40"));
        Guid invoiceId;
        decimal owed;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Invoices.SingleAsync();
            (invoiceId, owed) = (invoice.Id, invoice.Total);
        }

        string Money(decimal amount) => amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        Assert.Contains("Unpaid", WebUtility.HtmlDecode((await owner.GetAsync("/staff/shipments")).Html), StringComparison.Ordinal);

        // Owner, 2026-10-28: no tracking number while the shipment is unpaid.
        Assert.Contains("Given once the shipment is paid", WebUtility.HtmlDecode((await owner.GetAsync(shipmentPath)).Html), StringComparison.Ordinal);

        // The cashier finds the customer by code; cash needs an open drawer.
        string cashier = WebUtility.HtmlDecode((await owner.GetAsync("/staff/cashier?find=" + anaCode)).Html);
        Assert.Contains("/staff/cashier/invoices/" + invoiceId, cashier, StringComparison.Ordinal);
        (HttpResponseMessage _, string payPage) = await owner.GetAsync("/staff/cashier/invoices/" + invoiceId);
        Assert.Contains("@cashco", payPage, StringComparison.Ordinal);
        Assert.Contains("The amounts must add up to exactly what is owed.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/cashier/invoices/" + invoiceId + "/pay", payPage,
            ("key", Key()), ("method_1", "Cheque"), ("amount_1", "1.00"))).Html), StringComparison.Ordinal);
        Assert.Contains("Open your cash drawer", WebUtility.HtmlDecode((await owner.PostAsync("/staff/cashier/invoices/" + invoiceId + "/pay", payPage,
            ("key", Key()), ("method_1", "Cash"), ("amount_1", Money(owed)))).Html), StringComparison.Ordinal);
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        Assert.Equal("/staff/cashier?done=opened", (await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", warehouse.ToString()), ("float", "100"))).Response.Headers.Location?.OriginalString);

        // Paid in cash with 10.00 too much handed over: the change is shown; sent twice, taken once; the desk says paid.
        string payKey = Key();
        (HttpResponseMessage paid, string _) = await owner.PostAsync("/staff/cashier/invoices/" + invoiceId + "/pay", payPage, ("key", payKey), ("method_1", "Cash"), ("amount_1", Money(owed)),
            ("given_1", Money(owed + 10m)));
        string paymentPath = paid.Headers.Location?.OriginalString ?? string.Empty;
        Assert.Matches("^/staff/cashier/payments/[0-9a-f-]{36}$", paymentPath);
        Assert.Equal(paymentPath, (await owner.PostAsync("/staff/cashier/invoices/" + invoiceId + "/pay", payPage, ("key", payKey), ("method_1", "Cash"), ("amount_1", Money(owed)))).Response
            .Headers.Location?.OriginalString);
        Assert.Contains("Change to give: 10.00 USD", WebUtility.HtmlDecode((await owner.GetAsync(paymentPath)).Html), StringComparison.Ordinal);
        Assert.Equal("application/pdf", (await owner.GetAsync(paymentPath + "/receipt")).Response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(">Paid<", WebUtility.HtmlDecode((await owner.GetAsync("/staff/shipments")).Html).Replace(" Paid", "Paid", StringComparison.Ordinal), StringComparison.Ordinal);

        // Paid: the shipment has its tracking number (VX, random, with its check digit), shown at the counter and tracked on the company's website.
        string tracking;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Shipments.OperationsShipment paidShipment = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Shipments
                .SingleAsync(item => item.Id == Guid.Parse(ShipmentId(shipmentPath)));
            tracking = paidShipment.TrackingNumber!;
            Assert.StartsWith("VX", tracking, StringComparison.Ordinal);
            Assert.Equal(tracking, Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Read(tracking));
        }

        string shown = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Format(tracking);
        Assert.Contains(shown, WebUtility.HtmlDecode((await owner.GetAsync(shipmentPath)).Html), StringComparison.Ordinal);
        string tracked = WebUtility.HtmlDecode(await (await _host.Client("cashco.techcrafters.ltd").GetAsync("/en/track?number=" + Uri.EscapeDataString(shown.ToLowerInvariant()))).Content.ReadAsStringAsync());
        Assert.Contains(shown, tracked, StringComparison.Ordinal);
        Assert.Contains("Booked", tracked, StringComparison.Ordinal);
        Assert.DoesNotContain("Jean Baptiste", tracked, StringComparison.Ordinal);
        // A shipment paid before tracking numbers existed gets one from the housekeeping round.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Guid paidId = Guid.Parse(ShipmentId(shipmentPath));
            await context.Shipments.IgnoreQueryFilters().Where(item => item.Id == paidId)
                .ExecuteUpdateAsync(set => set.SetProperty(item => item.TrackingNumber, (string?)null));
            Assert.True(await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsTrackingNumberBackfill>().RunAsync(500, DateTimeOffset.UtcNow, CancellationToken.None) >= 1);
            tracking = (await context.Shipments.IgnoreQueryFilters().AsNoTracking().SingleAsync(item => item.Id == paidId)).TrackingNumber!;
            Assert.Equal(tracking, Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Read(tracking));
        }

        string wrongDigit = tracking[..^1] + (tracking[^1] == '0' ? '1' : '0');
        Assert.Contains("No shipment matches this number", WebUtility.HtmlDecode(await (await _host.Client("cashco.techcrafters.ltd").GetAsync("/en/track?number=" + wrongDigit)).Content.ReadAsStringAsync()),
            StringComparison.Ordinal);

        // A credit note of 2.00 approved by finance is given back in cash from the owner's drawer.
        using CookieClient finance = await PersonAsync(owner, "cashco", "Finance", "fin", "ops.invoices.view", "ops.credits.approve", "ops.payments.confirm");
        string invoicePage = (await owner.GetAsync("/staff/invoices/" + invoiceId)).Html;
        string freightLine = Regex.Match(invoicePage, "name=\"amount_(?<id>[0-9a-f]{32})\"").Groups["id"].Value;
        await owner.PostAsync("/staff/invoices/" + invoiceId + "/credits", invoicePage, ("key", Key()), ("amount_" + freightLine, "2.00"), ("reason", "Goodwill"));
        (HttpResponseMessage _, string toApprove) = await finance.GetAsync("/staff/invoices/credits");
        await finance.PostAsync(Regex.Match(toApprove, "/staff/invoices/credits/[0-9a-f-]{36}/decide").Value, toApprove, ("approve", "true"), ("back", "credits"));
        string refundable = (await owner.GetAsync("/staff/invoices/" + invoiceId)).Html;
        Assert.Contains("/staff/invoices/" + invoiceId + "/refunds", refundable, StringComparison.Ordinal);
        Assert.Equal("/staff/invoices/" + invoiceId + "?done=refunded", (await owner.PostAsync("/staff/invoices/" + invoiceId + "/refunds", refundable, ("key", Key()), ("method", "Cash"),
            ("amount", "2.00"), ("reason", "Goodwill"))).Response.Headers.Location?.OriginalString);

        // An order paid by Zelle waits for finance; not received, it is owed again; then paid by MonCash.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            context.Add(Vixly.Operations.Domain.Supplies.OperationsSupply.Create(tenant, new Vixly.Operations.Domain.Supplies.OperationsSupplyDetails("BOX", "Box", null, null, null,
                Vixly.Operations.Domain.Supplies.OperationsSupplyCategory.Boxes, true), new[] { "0777" }, Vixly.Operations.Domain.Supplies.OperationsSupplyPrice.Create(5m, null, null, now), now));
            await context.SaveChangesAsync();
        }

        (HttpResponseMessage started, string _) = await owner.PostAsync(customerPath + "/orders", customerPage);
        string orderPath = started.Headers.Location?.OriginalString ?? string.Empty;
        (HttpResponseMessage _, string order) = await owner.GetAsync(orderPath);
        await owner.PostAsync(orderPath + "/supplies", order, ("key", Key()), ("scan", "0777"));
        await owner.PostAsync(orderPath + "/confirm", order);
        Guid orderInvoice;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            orderInvoice = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Invoices.SingleAsync(item => item.Kind == Vixly.Operations.Domain.Billing.OperationsInvoiceKind.SupplyOrder)).Id;
        }

        (HttpResponseMessage _, string orderPay) = await owner.GetAsync("/staff/cashier/invoices/" + orderInvoice);
        Assert.Contains("The customer must accept the Zelle terms first.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/cashier/invoices/" + orderInvoice + "/pay", orderPay,
            ("key", Key()), ("method_1", "Zelle"), ("amount_1", "5.00"))).Html), StringComparison.Ordinal);
        Assert.Matches("^/staff/cashier/payments/", (await owner.PostAsync("/staff/cashier/invoices/" + orderInvoice + "/pay", orderPay, ("key", Key()), ("method_1", "Zelle"),
            ("amount_1", "5.00"), ("reference_1", "ZL-55"), ("zelleTerms", "true"))).Response.Headers.Location?.OriginalString);

        // Owner, 2026-12-03 (legal package 7b): the payment keeps the Zelle terms version accepted and the fingerprint of the text shown.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Billing.OperationsPayment zelle = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Payments
                .SingleAsync(payment => payment.ZelleTermsAccepted);
            Assert.Equal("1", zelle.ZelleTermsVersion);
            Assert.Equal(Vixly.Operations.Application.CustomerTerms.OperationsZelleTermsShown.Fingerprint("Write the shipment number in the memo. Your shipment waits until we see the money."),
                zelle.ZelleTermsSha256);
        }
        Assert.Contains("Awaiting confirmation", WebUtility.HtmlDecode((await owner.GetAsync("/staff/invoices/" + orderInvoice)).Html), StringComparison.Ordinal);
        (HttpResponseMessage _, string verify) = await finance.GetAsync("/staff/cashier/verify");
        Assert.Contains("ZL-55", verify, StringComparison.Ordinal);
        // Owner, 2026-11-04: the menu counts the payments waiting for this person to verify.
        Assert.Matches("class=\"vx-badge vx-badge--primary vx-nav-count\"><span aria-hidden=\"true\">[1-9][0-9]*</span>", verify);
        // Owner, 2026-11-08: the counts stay live; an open page asks this address every 30 seconds. Only the person's own counts, never kept by the browser.
        Assert.Contains("data-nav-section=\"verify\"", verify, StringComparison.Ordinal);
        Assert.Contains("/js/ops-nav-counts.js", verify, StringComparison.Ordinal);
        // Owner, 2026-11-10: Help sits outside the scrolling menu, just above the name card.
        Assert.Matches("<div class=\"ops-nav ops-nav--pinned\">\\s*<a href=\"/staff/help\"", verify);
        (HttpResponseMessage counts, string countsJson) = await finance.GetAsync("/staff/nav/counts");
        Assert.Equal(HttpStatusCode.OK, counts.StatusCode);
        Assert.Equal("no-store", counts.Headers.CacheControl?.ToString());
        Assert.Matches("\"verify\":[1-9][0-9]*", countsJson);
        string check = Regex.Match(verify, "/staff/cashier/verify/[0-9a-f-]{36}/[0-9a-f-]{36}").Value;
        // The one who took it never confirms it (P-6).
        (HttpResponseMessage _, string ownVerify) = await owner.GetAsync("/staff/cashier/verify");
        Assert.Contains("never the one who took the payment", WebUtility.HtmlDecode((await owner.PostAsync(check, ownVerify, ("received", "true"), ("note", "Seen"))).Html), StringComparison.Ordinal);
        Assert.Contains("Give a reason.", WebUtility.HtmlDecode((await finance.PostAsync(check, verify, ("received", "false"))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/cashier/verify?done=not_received", (await finance.PostAsync(check, verify, ("received", "false"), ("note", "Nothing in the bank"))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string payAgain) = await owner.GetAsync("/staff/cashier/invoices/" + orderInvoice);
        Assert.Matches("^/staff/cashier/payments/", (await owner.PostAsync("/staff/cashier/invoices/" + orderInvoice + "/pay", payAgain, ("key", Key()), ("method_1", "Other1"),
            ("amount_1", "5.00"))).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsInvoice orderInvoiceRow = await context.Invoices.SingleAsync(item => item.Id == orderInvoice);
            Assert.Equal((Vixly.Operations.Domain.Billing.OperationsPaymentState.Paid, 5m, 0m), (orderInvoiceRow.PaymentState, orderInvoiceRow.PaidTotal, orderInvoiceRow.PendingTotal));
            Assert.Equal(2m, (await context.Invoices.SingleAsync(item => item.Id == invoiceId)).RefundedTotal);
            Assert.Single(await context.OutboxMessages.Where(message => message.Type == Vixly.Operations.Application.Billing.OperationsPaymentNotice.MessageType).ToListAsync());
        }

        // The drawer: 100 float + the cash - 2.00 refunded; counted 1.00 short needs a note, then it is closed with its difference.
        (HttpResponseMessage _, string drawerList) = await owner.GetAsync("/staff/cashier/drawers");
        string drawerPath = Regex.Match(drawerList, "/staff/cashier/drawers/[0-9a-f-]{36}").Value;
        (HttpResponseMessage _, string report) = await owner.GetAsync(drawerPath);
        decimal expected = 100m + owed - 2m;
        Assert.Contains("Count the cash", WebUtility.HtmlDecode(report), StringComparison.Ordinal);
        Assert.Contains("Give a reason.", WebUtility.HtmlDecode((await owner.PostAsync(drawerPath + "/close", report, ("counted", Money(expected - 1m)))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/cashier/drawers?done=closed", (await owner.PostAsync(drawerPath + "/close", report, ("counted", Money(expected - 1m)), ("note", "One dollar short")))
            .Response.Headers.Location?.OriginalString);
        Assert.Contains("One dollar short", (await finance.GetAsync(drawerPath)).Html, StringComparison.Ordinal);
    }

    // A staff member with a role of these permissions for the whole company.
    // Vixly Lite (owner, 2026-10-30): the pages of the modules the plan leaves out answer 404 and leave the menu;
    // without the customer portal staff enter customers, with it they cannot.
    [SqlServerFact]
    public async Task Lite_ModulesLeftOut_AreGone_AndStaffEnterCustomers()
    {
        Guid tenant = NewTenant("liteco", "Lite Co");
        using CookieClient owner = await OwnerAsync("liteco");

        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All with { ModulesOff = Vixly.Operations.Application.Plans.OperationsPlanModules.All.ToHashSet(StringComparer.Ordinal) };

        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/insurance")).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/bills")).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/settings/credit")).Response.StatusCode);
        // Owner, 2026-11-26: the company's terms go with the customer portal.
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/settings/terms")).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/settings/terms/acceptances")).Response.StatusCode);
        Assert.DoesNotContain("href=\"/staff/settings/terms\"", (await owner.GetAsync("/staff")).Html, StringComparison.Ordinal);

        string list = (await owner.GetAsync("/staff/customers")).Html;
        Assert.DoesNotContain("href=\"/staff/insurance\"", list, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/customers/new\"", list, StringComparison.Ordinal);

        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/customers/new");
        (HttpResponseMessage created, string _) = await owner.PostAsync("/staff/customers/new", form, ("firstName", "Rose"), ("lastName", "Pierre"), ("email", "rose.lite@example.com"),
            ("phone", "+13055550142"), ("language", "fr"));
        Assert.StartsWith("/staff/customers/", created.Headers.Location?.OriginalString, StringComparison.Ordinal);

        // The same email twice: refused.
        Assert.DoesNotContain("/staff/customers/", (await owner.PostAsync("/staff/customers/new", form, ("firstName", "Rose"), ("lastName", "Pierre"),
            ("email", "rose.lite@example.com"), ("phone", "+13055550142"), ("language", "fr"))).Response.Headers.Location?.OriginalString ?? string.Empty, StringComparison.Ordinal);

        // With the portal, customers register themselves.
        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All;
        Assert.DoesNotContain("href=\"/staff/customers/new\"", (await owner.GetAsync("/staff/customers")).Html, StringComparison.Ordinal);
        Assert.Null((await owner.PostAsync("/staff/customers/new", form, ("firstName", "Max"), ("lastName", "Paul"), ("email", "max.lite@example.com"),
            ("phone", "+13055550143"), ("language", "en"))).Response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/staff/insurance")).Response.StatusCode);
    }

    private async Task<CookieClient> PersonAsync(CookieClient owner, string slug, string roleName, string mailbox, params string[] permissions)
    {
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", form, new[] { ("name", roleName) }.Concat(permissions.Select(permission => ("permissions", permission))).ToArray());
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">" + Regex.Escape(roleName) + "</option>").Groups["id"].Value;
        await owner.PostAsync("/staff/people/invite", people, ("fullName", roleName + " Person"), ("email", mailbox + "@" + slug + ".example"), ("language", "en"), ("roleId", role),
            ("scope", "tenant"));
        string link = _host.Mailer.Invitations.Last().Link;
        CookieClient person = _host.Browser(slug + ".techcrafters.ltd");
        await person.AcceptInvitationAsync(link, Password);
        await EnrolAsync(person);
        return person;
    }

    private static string ShipmentId(string shipmentPath) => shipmentPath[(shipmentPath.LastIndexOf('/') + 1)..];

    // Slice 5F step 3: a customer screen paired by a one-use code; the clerk sends an invoice (Zelle terms accepted by the customer there count at the
    // cashier; card on Stripe's page) or a declaration to sign; a screen that changed refuses an old choice; removed, it stops at once.
    [SqlServerFact]
    public async Task CustomerScreen_PairedByCode_PaysAndSigns_OnlyWhatTheClerkSent()
    {
        const string host = "screenco.techcrafters.ltd";
        Guid tenant = NewTenant("screenco", "Screen Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("screenco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.screen@example.com");
        Guid destination;
        Guid policy;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
            OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
            OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
                OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
            context.AddRange(haiti, pickup);
            context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
                new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
            // Slice 5F step 3: an insurance product with its policy's own words, read and signed on the screen.
            Vixly.Operations.Domain.Charges.OperationsInsurancePlan insured = Vixly.Operations.Domain.Charges.OperationsInsurancePlan.Create(tenant, Vixly.Operations.Domain.Charges.OperationsTransportMode.Air,
                new Vixly.Operations.Domain.Charges.OperationsInsuranceTerms(Vixly.Operations.Domain.Charges.OperationsInsuranceMethod.Percent, 2m, 5m,
                    Array.Empty<Vixly.Operations.Domain.Charges.OperationsInsuranceBand>(), null,
                    Vixly.Operations.Domain.Charges.OperationsInsuranceCoverage.Defaults with { TermsEn = "Claims are paid within 30 days of proof of loss." }), null, now, "Full value");
            context.Add(insured);
            await context.SaveChangesAsync();
            destination = pickup.Id;
            policy = insured.Id;
        }

        // The company takes Zelle (with its QR picture and terms) and cards.
        await PublishZelleTermsAsync(owner, "Write the shipment number in the memo.");
        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/payments");
        await owner.PostFilesAsync("/staff/settings/payments", settingsPage, new[] { ("qr", "zelle.png", Png()) }, ("cash", "true"), ("zelle", "true"), ("zelleTag", "@screenco"),
            ("zelleName", "Screen Co LLC"));
        (HttpResponseMessage _, string cardPage) = await owner.GetAsync("/staff/settings/payments");
        Assert.Equal("/staff/settings/payments?done=connected#cards", (await owner.PostAsync("/staff/settings/payments/card/connect", cardPage, ("secretKey", "sk_test_good51234567890SCRN"),
            ("publishableKey", "pk_test_0123456789abcdefghij"), ("webhookSecret", "whsec_test_0123456789abcdef0123"))).Response.Headers.Location?.OriginalString);

        async Task<(Guid Shipment, string Path)> ShipmentAsync(int parcels)
        {
            string customerPath = "/staff/counter/customers/" + ana;
            (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
            (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
                ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", parcels.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                ("recipient", "Jean Baptiste"), ("recipientPhone", "+50937000000"));
            string path = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
            (HttpResponseMessage _, string beforeParcel) = await owner.GetAsync(path);
            await owner.PostAsync(path + "/parcels", beforeParcel, ("key", FormKey(beforeParcel, path + "/parcels")),
                ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10"), ("contents", "Clothes"), ("value", "40"));
            return (Guid.Parse(path[^36..]), path);
        }

        async Task<Vixly.Operations.Domain.Billing.OperationsInvoice> InvoiceOfAsync(Guid shipment)
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == shipment);
        }

        // A screen added at the warehouse: its code, shown once; a wrong code refused; the right one pairs the tablet, once.
        (HttpResponseMessage _, string screensPage) = await owner.GetAsync("/staff/screens");
        string added = (await owner.PostAsync("/staff/screens", screensPage, ("warehouse", warehouse.ToString()), ("name", "Front tablet"))).Html;
        string code = Regex.Match(added, "data-code>(?<code>[A-Z0-9-]{11})<").Groups["code"].Value;
        Assert.Matches("^[A-Z0-9]{5}-[A-Z0-9]{5}$", code);
        Guid screenId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Screens.OperationsCustomerScreen kept = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().CustomerScreens.AsNoTracking().SingleAsync();
            Assert.DoesNotContain(code.Replace("-", string.Empty, StringComparison.Ordinal), kept.PairingCodeHash ?? string.Empty, StringComparison.Ordinal);
            screenId = kept.Id;
        }

        using CookieClient tablet = _host.Browser(host);
        (HttpResponseMessage _, string pairPage) = await tablet.GetAsync("/screen");
        Assert.Contains("action=\"/screen/pair\"", pairPage, StringComparison.Ordinal);
        Assert.Equal("/screen?problem=ops.screens.code_invalid", (await tablet.PostAsync("/screen/pair", pairPage, ("code", "AAAAA-AAAAA"))).Response.Headers.Location?.OriginalString);
        Assert.Equal("/screen", (await tablet.PostAsync("/screen/pair", pairPage, ("code", code.ToLowerInvariant()))).Response.Headers.Location?.OriginalString);
        Assert.Contains("data-screen-step=\"idle\"", (await tablet.GetAsync("/screen")).Html, StringComparison.Ordinal);
        using CookieClient another = _host.Browser(host);
        (HttpResponseMessage _, string anotherPage) = await another.GetAsync("/screen");
        Assert.Contains("problem=ops.screens.code_invalid", (await another.PostAsync("/screen/pair", anotherPage, ("code", code))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Unauthorized, (await another.GetAsync("/screen/version")).Response.StatusCode);

        // The clerk sends the invoice; the screen shows it with card and Zelle (never cash).
        (Guid firstShipment, string _) = await ShipmentAsync(1);
        Vixly.Operations.Domain.Billing.OperationsInvoice first = await InvoiceOfAsync(firstShipment);
        string invoicePath = "/staff/cashier/invoices/" + first.Id;
        (HttpResponseMessage _, string payPage) = await owner.GetAsync(invoicePath);
        Assert.Contains("data-screens", payPage, StringComparison.Ordinal);
        Assert.Equal(invoicePath + "?screen=sent#screens", (await owner.PostAsync("/staff/screens/" + screenId + "/send", payPage, ("invoice", first.Id.ToString()),
            ("back", "invoice"))).Response.Headers.Location?.OriginalString);

        async Task<(string Html, string Version)> ScreenAsync()
        {
            string html = WebUtility.HtmlDecode((await tablet.GetAsync("/screen")).Html);
            return (html, Regex.Match(html, "data-screen-version=\"(?<v>[^\"]+)\"").Groups["v"].Value);
        }

        Task<(HttpResponseMessage Response, string Html)> ActAsync(string html, string action, string version, params (string, string)[] more) =>
            tablet.PostAsync("/screen/act", html, new[] { ("action", action), ("version", version) }.Concat(more).ToArray());

        (string summary, string version) = await ScreenAsync();
        Assert.Contains("data-screen-step=\"summary\"", summary, StringComparison.Ordinal);
        Assert.Contains("Pay by card", summary, StringComparison.Ordinal);
        Assert.Contains("Pay with Zelle", summary, StringComparison.Ordinal);
        Assert.DoesNotContain("value=\"Cash\"", summary, StringComparison.Ordinal);
        Assert.Equal(version, (await tablet.GetAsync("/screen/version")).Html);

        // Zelle: the warning and terms first; the QR picture only once they are accepted; an old choice refused.
        Assert.Equal("/screen", (await ActAsync(summary, "Zelle", version)).Response.Headers.Location?.OriginalString);
        (string terms, string termsVersion) = await ScreenAsync();
        Assert.Contains("Write the shipment number in the memo.", terms, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await tablet.GetAsync("/screen/zelle-qr")).Response.StatusCode);
        Assert.Contains("problem=ops.screens.step_invalid", (await ActAsync(terms, "Back", version)).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        await ActAsync(terms, "AcceptZelle", termsVersion);
        (string zelle, string _) = await ScreenAsync();
        Assert.Contains("data-memo>" + first.Reference + "<", zelle, StringComparison.Ordinal);
        Assert.Contains("@screenco", zelle, StringComparison.Ordinal);
        Assert.Equal("image/png", (await tablet.GetAsync("/screen/zelle-qr")).Response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("data-zelle-accepted", (await owner.GetAsync(invoicePath)).Html, StringComparison.Ordinal);

        // The cashier records the Zelle payment: the customer's acceptance on the screen counts (no tick by the clerk); the screen says paid.
        (HttpResponseMessage _, string toPay) = await owner.GetAsync(invoicePath);
        Assert.Matches("^/staff/cashier/payments/", (await owner.PostAsync(invoicePath + "/pay", toPay, ("key", Key()), ("method_1", "Zelle"),
            ("amount_1", first.Owed.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)), ("reference_1", "ZL123"))).Response.Headers.Location?.OriginalString ?? string.Empty);
        Assert.Contains("data-settled", (await ScreenAsync()).Html, StringComparison.Ordinal);

        // A second invoice paid by card on Stripe's page from the screen; Stripe's word moves the screen on.
        (Guid secondShipment, string _) = await ShipmentAsync(1);
        Vixly.Operations.Domain.Billing.OperationsInvoice second = await InvoiceOfAsync(secondShipment);
        (HttpResponseMessage _, string secondPage) = await owner.GetAsync("/staff/cashier/invoices/" + second.Id);
        await owner.PostAsync("/staff/screens/" + screenId + "/send", secondPage, ("invoice", second.Id.ToString()), ("back", "invoice"));
        (string secondSummary, string secondVersion) = await ScreenAsync();
        Assert.Equal("/screen", (await ActAsync(secondSummary, "Card", secondVersion)).Response.Headers.Location?.OriginalString);
        (string card, string _) = await ScreenAsync();
        string session = Regex.Match(card, "https://checkout.stripe.com/c/pay/(?<id>cs_test_[0-9a-f]{32})").Groups["id"].Value;
        Assert.NotEmpty(session);
        Assert.Equal("https://" + host + "/screen?from=stripe", _host.Cards.Asked[session].ReturnUrl);
        Assert.Equal(second.Owed, _host.Cards.Asked[session].Amount);
        _host.Cards.Pay(session);
        Assert.Contains("Paid by card. Thank you!", (await ScreenAsync()).Html, StringComparison.Ordinal);
        Assert.Contains("data-screen-step=\"done\"", (await ScreenAsync()).Html, StringComparison.Ordinal);
        Assert.Contains("data-from-stripe", (await another.GetAsync("/screen?from=stripe")).Html, StringComparison.Ordinal);

        // The declaration of an open shipment, signed on the screen by the customer: the shipment's own signature, with the clerk who sent it.
        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (HttpResponseMessage open, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", warehouse.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "2"),
            ("recipient", "Jean Baptiste"), ("recipientPhone", "+50937000000"), ("insurance", policy.ToString()), ("insuranceAccepted", "true"));
        string openPath = Regex.Match(open.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
        Guid openShipment = Guid.Parse(openPath[^36..]);
        (HttpResponseMessage _, string openPage) = await owner.GetAsync(openPath);
        await owner.PostAsync(openPath + "/parcels", openPage, ("key", FormKey(openPage, openPath + "/parcels")),
            ("weight", "1.5"), ("length", "20"), ("width", "20"), ("height", "10"), ("contents", "Shoes"), ("value", "60"));
        (HttpResponseMessage _, string signPage) = await owner.GetAsync(openPath);
        Assert.Equal(openPath + "?screen=sent#screens", (await owner.PostAsync("/staff/screens/" + screenId + "/send", signPage, ("shipment", openShipment.ToString()),
            ("back", "shipment"))).Response.Headers.Location?.OriginalString);
        (string declaration, string signVersion) = await ScreenAsync();
        Assert.Contains("data-screen-step=\"signature\"", declaration, StringComparison.Ordinal);
        Assert.Contains("Shoes", declaration, StringComparison.Ordinal);
        Assert.Contains("data-insured", declaration, StringComparison.Ordinal);
        Assert.Contains("Claims are paid within 30 days of proof of loss.", declaration, StringComparison.Ordinal);
        Assert.Contains("name=\"accept\"", declaration, StringComparison.Ordinal);
        Assert.Contains("problem=ops.screens.signature_required", (await ActAsync(declaration, "Sign", signVersion, ("accept", "true"))).Response.Headers.Location?.OriginalString,
            StringComparison.Ordinal);
        Assert.Contains("problem=ops.screens.accept_required", (await ActAsync(declaration, "Sign", signVersion,
            ("signature", "data:image/png;base64," + Convert.ToBase64String(Png())))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);

        // Review: the shipment changed after the customer read it (here, signed on the clerk's pad): the old page's signature is refused.
        string drawn = "data:image/png;base64," + Convert.ToBase64String(Png());
        (HttpResponseMessage _, string padPage) = await owner.GetAsync(openPath);
        await owner.PostAsync(openPath + "/signature", padPage, ("signature", drawn));
        Assert.Contains("problem=ops.screens.step_invalid", (await ActAsync(declaration, "Sign", signVersion, ("signature", drawn), ("accept", "true"))).Response.Headers.Location?.OriginalString,
            StringComparison.Ordinal);
        (declaration, signVersion) = await ScreenAsync();
        Assert.Equal("/screen", (await ActAsync(declaration, "Sign", signVersion, ("signature", drawn), ("accept", "true"))).Response.Headers.Location?.OriginalString);
        Assert.Contains("data-screen-step=\"done\"", (await ScreenAsync()).Html, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Shipments.OperationsShipment signed = await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == openShipment);
            Assert.NotNull(signed.CustomerSignatureKey);
            Assert.NotNull(signed.CustomerSignatureRecordedByUserId);
            Assert.True(await context.ScreenRecords.AnyAsync(record => record.InvoiceId == first.Id));
        }

        // Clear · next customer, then removed: the tablet is asked for a code again.
        (HttpResponseMessage _, string clearPage) = await owner.GetAsync(openPath);
        await owner.PostAsync("/staff/screens/" + screenId + "/send", clearPage, ("clear", "true"), ("shipment", openShipment.ToString()), ("back", "shipment"));
        Assert.Contains("data-screen-step=\"idle\"", (await ScreenAsync()).Html, StringComparison.Ordinal);
        (HttpResponseMessage _, string listPage) = await owner.GetAsync("/staff/screens");
        Assert.Equal("/staff/screens", (await owner.PostAsync("/staff/screens/" + screenId + "/remove", listPage)).Response.Headers.Location?.OriginalString);
        Assert.Contains("action=\"/screen/pair\"", (await tablet.GetAsync("/screen")).Html, StringComparison.Ordinal);
    }

    // Slice 9: the company's own Twilio account; notices go by SMS or WhatsApp to customers who chose it, for the notices the company picked, else by email;
    // STOP takes the customer back to email; the plan decides; the token is never shown.
    [SqlServerFact]
    public async Task Texts_TheCompanysTwilio_SendsTheNoticesItPicked_ToCustomersWhoChoseThem()
    {
        Guid tenant = NewTenant("textco", "Text Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("textco");
        using CookieClient _owner = owner;
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.texts@example.com");
        string sid = "AC" + new string('1', 32);
        string token = _host.Texts.AcceptedToken;

        _host.Features.Tenants[tenant] = new OperationsPlanFeatures(true, true) { TextMessages = false };
        Assert.Contains("data-not-in-plan", (await owner.GetAsync("/staff/settings/messages")).Html, StringComparison.Ordinal);
        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All;

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/settings/messages");
        Assert.Contains("Twilio did not accept", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/messages/connect", page, ("accountSid", sid),
            ("authToken", new string('f', 32)), ("smsFrom", "+13055550123"))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/settings/messages?done=1", (await owner.PostAsync("/staff/settings/messages/connect", page, ("accountSid", sid), ("authToken", token),
            ("smsFrom", "+13055550123"), ("whatsAppFrom", "+13055550199"))).Response.Headers.Location?.OriginalString);
        string connected = (await owner.GetAsync("/staff/settings/messages")).Html;
        Assert.Contains("Text Co Twilio", connected, StringComparison.Ordinal);
        Assert.DoesNotContain(token, connected, StringComparison.Ordinal);
        string template = "HX" + new string('2', 32);
        Assert.Equal("/staff/settings/messages?done=1#notices", (await owner.PostAsync("/staff/settings/messages/notices", connected, ("notice", "ReadyForPickup"),
            ("notice", "PickupCode"), ("template_ReadyForPickup", template))).Response.Headers.Location?.OriginalString);

        async Task SendAsync(Vixly.Operations.Domain.Texts.OperationsNoticeChannel channel, OperationsCustomerMailKind kind)
        {
            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Customers.OperationsCustomer customer = await context.Customers.SingleAsync(item => item.Id == ana);

            if (customer.NoticeChannel != channel)
            {
                customer.ChangeNoticeChannel(channel, DateTimeOffset.UtcNow);
                await context.SaveChangesAsync();
            }

            await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Customers.OperationsCustomerAccounts>().SendAsync(customer, kind,
                "https://textco.techcrafters.ltd/customer/shipments", new Dictionary<string, string>(StringComparer.Ordinal) { ["shipment"] = "S-100", ["place"] = "Capois", ["code"] = "4821" },
                new Dictionary<string, string>(StringComparer.Ordinal), CancellationToken.None);
        }

        int mails = _host.CustomerMailer.Sent.Count;
        await SendAsync(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.Sms, OperationsCustomerMailKind.ReadyForPickup);
        (string from, string _, string body) = Assert.Single(_host.Texts.Sms);
        Assert.Equal("+13055550123", from);
        Assert.Equal("Text Co: Shipment S-100 is ready for pickup at Capois. https://textco.techcrafters.ltd/customer/shipments", body);
        Assert.Equal(mails, _host.CustomerMailer.Sent.Count);
        Assert.Equal("https://textco.techcrafters.ltd/hooks/twilio", Assert.Single(_host.Texts.Callbacks));

        // A code goes by email as well: a text Twilio accepts can still fail to arrive.
        await SendAsync(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.Sms, OperationsCustomerMailKind.PickupCode);
        Assert.Equal(2, _host.Texts.Sms.Count);
        Assert.Equal(mails + 1, _host.CustomerMailer.Sent.Count);
        mails++;

        // A notice the company does not send by text: by email.
        await SendAsync(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.Sms, OperationsCustomerMailKind.ParcelReceived);
        Assert.Equal(mails + 1, _host.CustomerMailer.Sent.Count);

        // WhatsApp with the approved template; a notice without one goes by email.
        await SendAsync(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.WhatsApp, OperationsCustomerMailKind.ReadyForPickup);
        (string _, string _, string usedTemplate, IReadOnlyList<string> variables) = Assert.Single(_host.Texts.WhatsApp);
        Assert.Equal((template, "Text Co"), (usedTemplate, variables[0]));
        await SendAsync(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.WhatsApp, OperationsCustomerMailKind.PickupCode);
        Assert.Equal(mails + 2, _host.CustomerMailer.Sent.Count);

        // STOP: the email goes instead, and the customer is back on email for the next ones.
        _host.Texts.RefuseNextWith = "21610";
        await SendAsync(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.Sms, OperationsCustomerMailKind.PickupCode);
        Assert.Equal(mails + 3, _host.CustomerMailer.Sent.Count);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.Email, (await context.Customers.AsNoTracking().SingleAsync(item => item.Id == ana)).NoticeChannel);
            Assert.Equal(new[] { Vixly.Operations.Domain.Texts.OperationsTextStatus.Sent, Vixly.Operations.Domain.Texts.OperationsTextStatus.Sent,
                    Vixly.Operations.Domain.Texts.OperationsTextStatus.Sent, Vixly.Operations.Domain.Texts.OperationsTextStatus.OptedOut },
                (await context.TextMessages.AsNoTracking().OrderBy(item => item.CreatedUtc).Select(item => item.Status).ToListAsync()).ToArray());
        }

        string log = (await owner.GetAsync("/staff/settings/messages")).Html;
        Assert.Contains("data-text-status=\"OptedOut\"", log, StringComparison.Ordinal);
        Assert.Contains("data-text-status=\"Sent\"", log, StringComparison.Ordinal);

        // Twilio's reports, signed with the company's token over its address: delivered; then a number that cannot get texts takes the customer back to email.
        async Task<HttpStatusCode> ReportAsync(string sid, string status, string? error, string? signWith)
        {
            List<KeyValuePair<string, string>> form = new() { new("MessageSid", sid), new("MessageStatus", status), new("AccountSid", sid.Length > 0 ? "AC" + new string('1', 32) : "") };

            if (error is not null)
            {
                form.Add(new("ErrorCode", error));
            }

            string data = "https://textco.techcrafters.ltd/hooks/twilio" + string.Concat(form.OrderBy(item => item.Key, StringComparer.Ordinal).Select(item => item.Key + item.Value));
            using HttpClient twilio = _host.Client("textco.techcrafters.ltd");
            using HttpRequestMessage request = new(HttpMethod.Post, "/hooks/twilio") { Content = new FormUrlEncodedContent(form) };

            if (signWith is not null)
            {
#pragma warning disable CA5350 // Twilio's rule.
                request.Headers.Add("X-Twilio-Signature", Convert.ToBase64String(System.Security.Cryptography.HMACSHA1.HashData(System.Text.Encoding.UTF8.GetBytes(signWith),
                    System.Text.Encoding.UTF8.GetBytes(data))));
#pragma warning restore CA5350
            }

            return (await twilio.SendAsync(request)).StatusCode;
        }

        string first = "SM" + 1.ToString("D32", System.Globalization.CultureInfo.InvariantCulture);
        string second = "SM" + 2.ToString("D32", System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(HttpStatusCode.Forbidden, await ReportAsync(first, "delivered", null, null));
        Assert.Equal(HttpStatusCode.Forbidden, await ReportAsync(first, "delivered", null, new string('f', 32)));
        Assert.Equal(HttpStatusCode.OK, await ReportAsync(first, "delivered", null, token));
        Assert.Equal(HttpStatusCode.OK, await ReportAsync(first, "undelivered", "30003", token));

        await SendAsync(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.Sms, OperationsCustomerMailKind.ParcelReceived);
        Assert.Equal(HttpStatusCode.OK, await ReportAsync(second, "undelivered", "30006", token));

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Dictionary<string, (Vixly.Operations.Domain.Texts.OperationsTextStatus, string?)> lines = await context.TextMessages.AsNoTracking().Where(item => item.ProviderId != null)
                .ToDictionaryAsync(item => item.ProviderId!, item => (item.Status, item.ErrorCode));
            Assert.Equal((Vixly.Operations.Domain.Texts.OperationsTextStatus.Delivered, (string?)null), lines[first]);
            Assert.Equal((Vixly.Operations.Domain.Texts.OperationsTextStatus.Undelivered, "30006"), lines[second]);
            Assert.Equal(Vixly.Operations.Domain.Texts.OperationsNoticeChannel.Email, (await context.Customers.AsNoTracking().SingleAsync(item => item.Id == ana)).NoticeChannel);
        }
    }

    // Slice 10: the company API (read, with keys bound to the company) and signed webhooks, queued from what happened, tried again, tested by hand.
    [SqlServerFact]
    public async Task Api_KeysReadTheCompanysData_AndWebhooksDeliverSignedEvents()
    {
        Guid tenant = NewTenant("apico", "Api Co");
        NewTenant("otherapi", "Other Api");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("apico");
        using CookieClient _owner = owner;

        _host.Features.Tenants[tenant] = new OperationsPlanFeatures(true, true) { TenantApi = false };
        Assert.Contains("data-not-in-plan", (await owner.GetAsync("/staff/settings/api")).Html, StringComparison.Ordinal);
        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All;

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/settings/api");
        string made = (await owner.PostAsync("/staff/settings/api/keys", page, ("name", "ERP"))).Html;
        string token = System.Text.RegularExpressions.Regex.Match(made, "data-secret[^>]*>(ak_[^<]+)<").Groups[1].Value;
        Assert.StartsWith("ak_", token, StringComparison.Ordinal);
        Assert.DoesNotContain(token, (await owner.GetAsync("/staff/settings/api")).Html, StringComparison.Ordinal);

        async Task<(HttpStatusCode Status, System.Text.Json.JsonElement Json)> ApiAsync(string path, string? key, string host = "apico.techcrafters.ltd")
        {
            using HttpClient client = _host.Client(host);
            using HttpRequestMessage request = new(HttpMethod.Get, path);

            if (key is not null)
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", key);
            }

            using HttpResponseMessage response = await client.SendAsync(request);
            string body = await response.Content.ReadAsStringAsync();
            return (response.StatusCode, System.Text.Json.JsonDocument.Parse(body.Length == 0 ? "{}" : body).RootElement.Clone());
        }

        (Guid ana, string _) = await CustomerAsync(tenant, "ana.api@example.com");
        (Guid ben, string _) = await CustomerAsync(tenant, "ben.api@example.com");
        (Guid cy, string _) = await CustomerAsync(tenant, "cy.api@example.com");

        (HttpStatusCode anonymous, System.Text.Json.JsonElement refused) = await ApiAsync("/api/v1/customers", null);
        Assert.Equal((HttpStatusCode.Unauthorized, "unauthorized"), (anonymous, refused.GetProperty("error").GetProperty("code").GetString()));
        Assert.Equal(HttpStatusCode.Unauthorized, (await ApiAsync("/api/v1/customers", token[..^1] + (token[^1] == 'A' ? 'B' : 'A'))).Status);
        Assert.Equal(HttpStatusCode.Unauthorized, (await ApiAsync("/api/v1/customers", token, "otherapi.techcrafters.ltd")).Status);

        // Oldest first, two a page, the cursor to the next: every customer once.
        (HttpStatusCode first, System.Text.Json.JsonElement one) = await ApiAsync("/api/v1/customers?limit=2", token);
        Assert.Equal(HttpStatusCode.OK, first);
        Assert.Equal(2, one.GetProperty("data").GetArrayLength());
        string cursor = one.GetProperty("nextCursor").GetString()!;
        System.Text.Json.JsonElement two = (await ApiAsync("/api/v1/customers?limit=2&cursor=" + Uri.EscapeDataString(cursor), token)).Json;
        Assert.Equal(System.Text.Json.JsonValueKind.Null, two.GetProperty("nextCursor").ValueKind);
        Assert.Equal(new[] { ana, ben, cy }.OrderBy(id => id).ToArray(), one.GetProperty("data").EnumerateArray().Concat(two.GetProperty("data").EnumerateArray())
            .Select(item => item.GetProperty("id").GetGuid()).OrderBy(id => id).ToArray());
        Assert.DoesNotContain("password", one.ToString(), StringComparison.OrdinalIgnoreCase);

        (HttpStatusCode single, System.Text.Json.JsonElement anaJson) = await ApiAsync("/api/v1/customers/" + ana, token);
        Assert.Equal((HttpStatusCode.OK, "ana.api@example.com"), (single, anaJson.GetProperty("data").GetProperty("email").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, (await ApiAsync("/api/v1/customers/" + Guid.NewGuid(), token)).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await ApiAsync("/api/v1/secrets", token)).Status);

        foreach (string resource in new[] { "shipments", "parcels", "tracking", "invoices", "payments" })
        {
            Assert.Equal(HttpStatusCode.OK, (await ApiAsync("/api/v1/" + resource, token)).Status);
        }

        _host.Features.Tenants[tenant] = new OperationsPlanFeatures(true, true) { TenantApi = false };
        Assert.Equal("not_in_plan", (await ApiAsync("/api/v1/customers", token)).Json.GetProperty("error").GetProperty("code").GetString());
        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All;

        // Webhooks: a private address refused; a public one added, its secret shown once.
        string apiPage = (await owner.GetAsync("/staff/settings/api")).Html;
        Assert.Contains("public internet", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/api/webhooks", apiPage, ("url", "https://10.0.0.5/in"),
            ("events", "CustomerCreated"))).Html), StringComparison.Ordinal);
        string added = (await owner.PostAsync("/staff/settings/api/webhooks", apiPage, ("url", "https://hooks.example.com/in"), ("events", "CustomerCreated"),
            ("events", "Tracking"))).Html;
        string secret = System.Text.RegularExpressions.Regex.Match(added, "data-secret[^>]*>(whsec_[^<]+)<").Groups[1].Value;
        Assert.StartsWith("whsec_", secret, StringComparison.Ordinal);

        // The address starts now: the customers before it are not sent; one made after it goes out signed, written with the customer itself.
        DateTimeOffset now = DateTimeOffset.UtcNow;
        (Guid dee, string _) = await CustomerAsync(tenant, "dee.api@example.com");
        Guid deeEvent;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            deeEvent = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().ApiEvents.SingleAsync(item => item.SourceId == dee)).Id;
        }

        async Task RoundAsync() => await Vixly.Operations.Web.Hosting.OperationsWebhookWorker.RunOnceAsync(_host.Services.GetRequiredService<IServiceScopeFactory>(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance, CancellationToken.None);

        _host.Webhooks.NextStatuses.Enqueue(500);
        await RoundAsync();
        Assert.Single(_host.Webhooks.Posts);
        Assert.Contains("data-delivery-status=\"Pending\"", (await owner.GetAsync("/staff/settings/api")).Html, StringComparison.Ordinal);

        // Tried again when due (moved forward here, as the minute passes).
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            await context.WebhookDeliveries.ExecuteUpdateAsync(set => set.SetProperty(item => item.NextAttemptUtc, now.AddSeconds(-1)));
        }

        await RoundAsync();
        Assert.Equal(2, _host.Webhooks.Posts.Count);
        (string url, IReadOnlyDictionary<string, string> headers, string body) = _host.Webhooks.Posts.Last();
        Assert.Equal("https://hooks.example.com/in", url);
        Assert.Equal("evt_" + deeEvent.ToString("N"), headers["webhook-id"]);
        byte[] mac = System.Security.Cryptography.HMACSHA256.HashData(Convert.FromBase64String(secret["whsec_".Length..]),
            System.Text.Encoding.UTF8.GetBytes(headers["webhook-id"] + "." + headers["webhook-timestamp"] + "." + body));
        Assert.Equal("v1," + Convert.ToBase64String(mac), headers["webhook-signature"]);
        System.Text.Json.JsonElement sent = System.Text.Json.JsonDocument.Parse(body).RootElement;
        Assert.Equal(("customer.created", "dee.api@example.com"), (sent.GetProperty("type").GetString(), sent.GetProperty("data").GetProperty("email").GetString()));

        // Nothing new: nothing sent; delivered once (the event id is the receiver's guard against repeats).
        await RoundAsync();
        Assert.Equal(2, _host.Webhooks.Posts.Count);
        string log = (await owner.GetAsync("/staff/settings/api")).Html;
        Assert.Contains("data-delivery-status=\"Delivered\"", log, StringComparison.Ordinal);
        Assert.DoesNotContain(secret, log, StringComparison.Ordinal);

        // A test event at once, from the page.
        Guid endpointId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            endpointId = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().WebhookEndpoints.SingleAsync()).Id;
        }

        string tested = WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/api/webhooks/" + endpointId + "/test", log)).Html);
        Assert.True(tested.Contains("was delivered (status 200)", StringComparison.Ordinal), tested.Length > 3000 ? tested[^3000..] : tested);
        Assert.Equal("webhook.test", System.Text.Json.JsonDocument.Parse(_host.Webhooks.Posts.Last().Body).RootElement.GetProperty("type").GetString());

        // Turned off: no test; revoked key: refused.
        Assert.Equal("/staff/settings/api?done=1#webhooks", (await owner.PostAsync("/staff/settings/api/webhooks/" + endpointId + "/switch?action=off", tested))
            .Response.Headers.Location?.OriginalString);
        Guid keyId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            keyId = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().ApiKeys.SingleAsync()).Id;
        }

        await owner.PostAsync("/staff/settings/api/keys/" + keyId + "/revoke", tested);
        Assert.Equal(HttpStatusCode.Unauthorized, (await ApiAsync("/api/v1/customers", token)).Status);
    }

    // Slice 11: every report runs (operations, finance, customers, carriers and warehouse), counts in the warehouse's day, compares with the period before,
    // downloads as CSV, Excel and PDF; finance needs its right and money stays hidden without it; the on-time rules are company settings.
    [SqlServerFact]
    public async Task Reports_ShowTheCompanysFigures_ToWhoMaySeeThem()
    {
        Guid tenant = NewTenant("reportco", "Report Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("reportco");
        using CookieClient _owner = owner;
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.report@example.com");
        await CustomerAsync(tenant, "ben.report@example.com");
        DateTimeOffset now = DateTimeOffset.UtcNow;

        // Two parcels received three days ago at WH1; one departed an hour ago (and a voided receipt that never counts).
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Dictionary<string, string> at = new(StringComparer.Ordinal) { ["warehouse"] = "WH1" };
            OperationsTrackingEvent Event(Guid parcel, string code, DateTimeOffset when, IReadOnlyDictionary<string, string> arguments, string key) =>
                OperationsTrackingEvent.Record(tenant, new OperationsTrackingDraft(OperationsTrackingSubject.Parcel, parcel, code, arguments, when, "report-test:" + key, OperationsTrackingActor.Staff,
                    OperationsTrackingSource.Scan) { LocationCode = "WH1", TimeZone = "UTC", ActorUserId = Guid.NewGuid() }, now);
            Guid first = Guid.NewGuid();
            Guid second = Guid.NewGuid();
            context.AddRange(Event(first, OperationsTrackingCodes.ReceivedAtOrigin, now.AddDays(-3), at, "r1"), Event(second, OperationsTrackingCodes.ReceivedAtOrigin, now.AddDays(-3), at, "r2"),
                Event(first, OperationsTrackingCodes.DepartedOrigin, now.AddHours(-1), new Dictionary<string, string>(StringComparer.Ordinal) { ["mode"] = "air" }, "d1"));
            await context.SaveChangesAsync();
        }

        (HttpResponseMessage _, string menu) = await owner.GetAsync("/staff/reports");
        foreach (string group in new[] { "Operations", "Finance", "Customers", "Carriers" })
        {
            Assert.Contains("data-report-group=\"" + group + "\"", menu, StringComparison.Ordinal);
        }

        Assert.Contains("href=\"/staff/profit\"", menu, StringComparison.Ordinal);

        // The home page: what waits, by role, each counter opening its list.
        string home = (await owner.GetAsync("/staff")).Html;
        Assert.Contains("data-counter=\"holds\"", home, StringComparison.Ordinal);
        Assert.Contains("data-counter=\"bills_to_approve\"", home, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/inspection/queue\"", home, StringComparison.Ordinal);

        // Every report runs, with its table, totals and files.
        foreach (Vixly.Operations.Application.Reports.OperationsReportDefinition report in Vixly.Operations.Application.Reports.OperationsReportCatalog.All)
        {
            (HttpResponseMessage response, string html) = await owner.GetAsync("/staff/reports/" + report.Key);
            Assert.True(response.StatusCode == HttpStatusCode.OK && html.Contains("data-report=\"" + report.Key + "\"", StringComparison.Ordinal), report.Key + ": " + html[^Math.Min(2000, html.Length)..]);
            Assert.Contains("data-report-total", html, StringComparison.Ordinal);
        }

        DateOnly today = DateOnly.FromDateTime(now.UtcDateTime);
        string iso(DateOnly day) => day.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        string activity = (await owner.GetAsync("/staff/reports/activity?from=" + iso(today.AddDays(-6)) + "&to=" + iso(today) + "&grain=week")).Html;
        System.Text.RegularExpressions.Match total = System.Text.RegularExpressions.Regex.Match(activity, "data-report-total><th scope=\"row\">[^<]*</th><td[^>]*>(?<received>[^<]*)</td><td[^>]*>[^<]*</td><td[^>]*>[^<]*</td><td[^>]*>(?<departed>[^<]*)</td>");
        Assert.Equal(("2", "1"), (total.Groups["received"].Value.Trim(), total.Groups["departed"].Value.Trim()));
        Assert.Contains("data-report-previous", activity, StringComparison.Ordinal);
        Assert.Contains("data-chart=\"line\"", activity, StringComparison.Ordinal);

        string dwell = (await owner.GetAsync("/staff/reports/dwell")).Html;
        Assert.Contains("Doral", dwell, StringComparison.Ordinal);

        string signups = (await owner.GetAsync("/staff/reports/signups")).Html;
        Assert.Matches("data-report-total><th scope=\"row\">[^<]*</th><td[^>]*>2</td>", signups);

        // Files.
        (HttpResponseMessage csv, string csvText) = await owner.GetAsync("/staff/reports/activity/export?format=csv&from=" + iso(today.AddDays(-6)) + "&to=" + iso(today));
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Contains("\"Received\"", csvText, StringComparison.Ordinal);
        (HttpResponseMessage xlsx, string _) = await owner.GetAsync("/staff/reports/sales/export?format=xlsx");
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", xlsx.Content.Headers.ContentType?.MediaType);
        (HttpResponseMessage pdf, string _) = await owner.GetAsync("/staff/reports/receivables/export?format=pdf");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);

        // Wrong periods are refused; 13 months at most.
        Assert.Contains("13 months", WebUtility.HtmlDecode((await owner.GetAsync("/staff/reports/sales?from=" + iso(today.AddMonths(-14)) + "&to=" + iso(today))).Html), StringComparison.Ordinal);

        // The rules are company settings.
        (HttpResponseMessage _, string rules) = await owner.GetAsync("/staff/settings/reports");
        Assert.Equal("/staff/settings/reports?done=1", (await owner.PostAsync("/staff/settings/reports", rules, ("graceHours", "6"))).Response.Headers.Location?.OriginalString);
        Assert.Contains("value=\"6\"", (await owner.GetAsync("/staff/settings/reports")).Html, StringComparison.Ordinal);
        Assert.Contains("72 hours", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/reports", rules, ("graceHours", "99"))).Html), StringComparison.Ordinal);

        // Operations right only: no finance reports, no money in the others.
        CookieClient planner = await PersonAsync(owner, "reportco", "Planner", "planner", Vixly.Operations.Domain.Access.OperationsPermissions.ReportsOperations);
        using CookieClient _planner = planner;
        string plannerMenu = (await planner.GetAsync("/staff/reports")).Html;
        Assert.DoesNotContain("data-report-group=\"Finance\"", plannerMenu, StringComparison.Ordinal);
        Assert.DoesNotContain("data-report=\"sales\"", (await planner.GetAsync("/staff/reports/sales")).Html, StringComparison.Ordinal);
        string top = (await planner.GetAsync("/staff/reports/top_customers")).Html;
        Assert.Contains("data-report=\"top_customers\"", top, StringComparison.Ordinal);
        Assert.DoesNotContain(">Revenue<", top, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, (await planner.GetAsync("/staff/reports/sales/export?format=csv")).Response.StatusCode);
        Assert.DoesNotContain("data-counters", (await planner.GetAsync("/staff")).Html, StringComparison.Ordinal);

        // Scheduled: emailed to staff, each as their own rights allow (the planner has no finance right: no sales for them).
        string salesPage = (await owner.GetAsync("/staff/reports/sales")).Html;
        System.Text.RegularExpressions.MatchCollection people = System.Text.RegularExpressions.Regex.Matches(salesPage, "name=\"recipients\" value=\"(?<id>[0-9a-f-]{36})\"");
        Assert.Equal(2, people.Count);
        Assert.Contains("Tick 1 to 10", WebUtility.HtmlDecode((await owner.PostAsync("/staff/reports/sales/schedule", salesPage, ("frequency", "Weekly"), ("format", "Xlsx"))).Html),
            StringComparison.Ordinal);
        Assert.Equal("/staff/reports/sales?done=1", (await owner.PostAsync("/staff/reports/sales/schedule", salesPage, ("frequency", "Weekly"), ("format", "Xlsx"),
            ("recipients", people[0].Groups["id"].Value), ("recipients", people[1].Groups["id"].Value))).Response.Headers.Location?.OriginalString);
        Assert.Contains("data-schedule=\"sales\"", (await owner.GetAsync("/staff/reports")).Html, StringComparison.Ordinal);
        Assert.Equal(0, await Vixly.Operations.Web.Hosting.OperationsReportScheduleWorker.RunOnceAsync(_host.Services.GetRequiredService<IServiceScopeFactory>(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance, now, CancellationToken.None));
        Assert.Equal(1, await Vixly.Operations.Web.Hosting.OperationsReportScheduleWorker.RunOnceAsync(_host.Services.GetRequiredService<IServiceScopeFactory>(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance, now.AddDays(8), CancellationToken.None));
        Vixly.Operations.Application.Ports.OperationsReportMail mail = Assert.Single(_host.Reports.Sent);
        Assert.Equal(("Report Co", "Sales"), (mail.CompanyName, mail.ReportTitle));
        Assert.EndsWith(".xlsx", mail.FileName, StringComparison.Ordinal);
        Assert.Equal((byte)'P', mail.Content[0]);

        // Sent: not again until the next week.
        Assert.Equal(0, await Vixly.Operations.Web.Hosting.OperationsReportScheduleWorker.RunOnceAsync(_host.Services.GetRequiredService<IServiceScopeFactory>(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance, now.AddDays(8), CancellationToken.None));
        string scheduled = (await owner.GetAsync("/staff/reports")).Html;
        Guid scheduleId = Guid.Parse(System.Text.RegularExpressions.Regex.Match(scheduled, "/staff/reports/schedules/(?<id>[0-9a-f-]{36})/remove").Groups["id"].Value);
        Assert.Equal("/staff/reports?done=1", (await owner.PostAsync("/staff/reports/schedules/" + scheduleId + "/remove", scheduled)).Response.Headers.Location?.OriginalString);
        Assert.DoesNotContain("data-schedule=", (await owner.GetAsync("/staff/reports")).Html, StringComparison.Ordinal);
        _ = ana;
        _ = warehouse;
    }

    private static string Key() => Guid.NewGuid().ToString("N");

    private static string BillVersion(string page) => Regex.Match(page, "name=\"version\" value=\"(?<v>[0-9]+)\"").Groups["v"].Value;

    // A front-desk clerk: serves at the counter, approves no discount.
    private async Task<CookieClient> ClerkAsync(CookieClient owner, string slug)
    {
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", form, ("name", "Front desk clerk"), ("permissions", "ops.counter.serve"));
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Front desk clerk</option>").Groups["id"].Value;
        await owner.PostAsync("/staff/people/invite", people, ("fullName", "Joe Clerk"), ("email", "joe@" + slug + ".example"), ("language", "en"), ("roleId", role), ("scope", "tenant"));
        string link = _host.Mailer.Invitations.Last().Link;
        CookieClient joe = _host.Browser(slug + ".techcrafters.ltd");
        await joe.AcceptInvitationAsync(link, Password);
        await EnrolAsync(joe);
        return joe;
    }

    // Owner, 2026-10-20: the counter is for the people given it; a website editor does not see customers there.
    [SqlServerFact]
    public async Task Counter_IsOnlyForThoseServingAtTheCounter()
    {
        Guid tenant = NewTenant("counterno", "Counter No");
        using CookieClient owner = await OwnerAsync("counterno");
        await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.no@example.com");
        using CookieClient ada = await StaffAsync(owner, "counterno");

        (HttpResponseMessage search, string page) = await ada.GetAsync("/staff/counter?find=37123456");
        Assert.Null(search.Headers.Location);
        Assert.DoesNotContain("ana.no@example.com", page, StringComparison.Ordinal);
        (HttpResponseMessage _, string customer) = await ada.GetAsync("/staff/counter/customers/" + ana);
        Assert.DoesNotContain("ana.no@example.com", customer, StringComparison.Ordinal);
        (HttpResponseMessage _, string home) = await ada.GetAsync("/staff");
        Assert.DoesNotContain("href=\"/staff/counter\"", home, StringComparison.Ordinal);
    }

    private static string FormKey(string html, string action) =>
        Regex.Match(html, "action=\"" + Regex.Escape(action) + "\"[\\s\\S]*?name=\"key\" value=\"(?<key>[^\"]+)\"").Groups["key"].Value;

    private async Task AgeAsync(Guid tenant, Guid parcel, int days)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        DateTimeOffset received = DateTimeOffset.UtcNow.AddDays(-days).AddMinutes(-5);
        await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Parcels.Where(item => item.Id == parcel)
            .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.CreatedUtc, received));
    }

    private static Task<(HttpResponseMessage Response, string Html)> StationCheckAsync(CookieClient clerk, Guid parcel, string form, Guid shippingPrinter) =>
        clerk.PostFilesAsync("/staff/inspection/" + parcel, form, new[] { ("photo_package", "photo_package.png", Png()) },
            ("key", Regex.Match(form, "name=\"key\" value=\"(?<key>[0-9a-f]{32})\"").Groups["key"].Value), ("condition", "intact"),
            ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10.5"), ("shippingPrinter", shippingPrinter.ToString()));

    [SqlServerFact]
    public async Task Clerk_PutsAway_PrintsTheLabel_AndSeesThePhotos()
    {
        Guid tenant = NewTenant("shelfco", "Shelf Co");
        using CookieClient owner = await OwnerAsync("shelfco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid lee, string _) = await CustomerAsync(tenant, "lee@example.com");
        await PreAlertAsync(tenant, lee, "1Z999AA10123456785", "Books");

        (HttpResponseMessage _, string shelves) = await owner.GetAsync("/staff/locations/warehouse/" + warehouse + "/storage");
        (HttpResponseMessage added, string _) = await owner.PostAsync("/staff/locations/warehouse/" + warehouse + "/storage", shelves, ("code", "a-03-2"), ("zone", "storage"));
        Assert.Equal("/staff/locations/warehouse/" + warehouse + "/storage?done=saved", added.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string again) = await owner.PostAsync("/staff/locations/warehouse/" + warehouse + "/storage", shelves, ("code", "A-03-2"), ("zone", "storage"));
        Assert.Contains("already has a shelf with this code", again, StringComparison.Ordinal);

        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        Guid parcel = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456785")).GetProperty("parcelId").GetGuid();
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/inspection/" + parcel);
        await CheckAsync(owner, "/staff/inspection/" + parcel, form, "intact", new[] { "photo_package" });

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/parcels/" + parcel);
        string shelf = Regex.Match(page, "<option value=\"(?<id>[0-9a-f-]{36})\">A-03-2").Groups["id"].Value;
        (HttpResponseMessage putAway, string _) = await owner.PostAsync("/staff/parcels/" + parcel + "/put-away", page, ("location", shelf), ("key", NewKey()));
        Assert.Equal("/staff/parcels/" + parcel + "?done=put_away", putAway.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string after) = await owner.GetAsync("/staff/parcels/" + parcel);
        Assert.Contains("Put away at A-03-2", after, StringComparison.Ordinal);

        HttpResponseMessage label = (await owner.GetAsync("/staff/parcels/" + parcel + "/label")).Response;
        Assert.Equal("application/pdf", label.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString(await label.Content.ReadAsByteArrayAsync())[..4], StringComparison.Ordinal);

        string photoPath = Regex.Match(after, "/staff/parcels/" + parcel + "/photos/[0-9a-f-]{36}").Value;
        HttpResponseMessage photo = (await owner.GetAsync(photoPath)).Response;
        Assert.Equal("image/png", photo.Content.Headers.ContentType?.MediaType);
        Assert.Equal("nosniff", photo.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal(Png(), await photo.Content.ReadAsByteArrayAsync());
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/parcels/" + Guid.NewGuid() + "/photos/" + photoPath[^36..])).Response.StatusCode);
    }

    [SqlServerFact]
    public async Task DockPrinter_GetsALabelPerScan_ThroughTheCompanysPrintProgramOnly()
    {
        Guid tenant = NewTenant("printco", "Print Co");
        Guid otherTenant = NewTenant("otherprint", "Other Print");
        using CookieClient owner = await OwnerAsync("printco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana@example.com");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456784", "Shoes");
        string printers = "/staff/locations/warehouse/" + warehouse + "/printers";

        (HttpResponseMessage _, string empty) = await owner.GetAsync(printers);
        (HttpResponseMessage _, string badAddress) = await owner.PostAsync(printers + "/", empty, ("name", "Dock 1"), ("connection", "network"), ("address", "10.0.0.50:22"), ("dpi", "203"));
        Assert.Contains("role=\"alert\"", badAddress, StringComparison.Ordinal);
        (HttpResponseMessage saved, string _) = await owner.PostAsync(printers + "/", empty, ("name", "Dock 1"), ("connection", "network"), ("address", "10.0.0.50:9100"), ("dpi", "203"));
        Assert.Equal(printers + "?done=saved", saved.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string listed) = await owner.GetAsync(printers);
        Guid printer = Guid.Parse(Regex.Match(listed, "name=\"printer\" value=\"(?<id>[0-9a-f-]{36})\"").Groups["id"].Value);

        // The print program's key is shown once.
        (HttpResponseMessage _, string registered) = await owner.PostAsync(printers + "/agents", listed, ("name", "Dock PC 1"));
        string key = Regex.Match(registered, "<code[^>]*>(?<key>vxpa\\.[^<]+)</code>").Groups["key"].Value;
        Assert.NotEmpty(key);
        (HttpResponseMessage _, string later) = await owner.GetAsync(printers);
        Assert.DoesNotContain(key, later, StringComparison.Ordinal);
        Assert.Contains("Dock PC 1", later, StringComparison.Ordinal);
        using HttpClient program = Agent("printco", key);
        Assert.Empty(await JobsAsync(program));

        // A test label, then a label per scan with the customer's code.
        (HttpResponseMessage tested, string _) = await owner.PostAsync(printers + "/" + printer + "/test", listed);
        Assert.Equal(printers + "?done=tested", tested.Headers.Location?.OriginalString);
        PrintJobDto test = Assert.Single(await JobsAsync(program));
        Assert.Equal("network", test.Connection);
        Assert.Equal("10.0.0.50:9100", test.Address);
        Assert.StartsWith("^XA", test.Payload, StringComparison.Ordinal);
        Assert.InRange(test.ExpiresInSeconds, 60, 120);
        Assert.Equal(HttpStatusCode.NoContent, (await program.PostAsJsonAsync("/agent/v1/print-jobs/" + test.JobId, new { printed = true })).StatusCode);
        Assert.Empty(await JobsAsync(program));

        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        JsonElement scanned = await ScanOkAsync(owner, station, delivery, "1Z999AA10123456784", printer: printer);
        Assert.True(scanned.GetProperty("queued").GetBoolean());
        string number = scanned.GetProperty("number").GetString()!;
        PrintJobDto label = Assert.Single(await JobsAsync(program));
        Assert.Contains(number, label.Payload, StringComparison.Ordinal);
        Assert.Contains(anaCode, label.Payload, StringComparison.Ordinal);

        // A label is printed at most once: a job taken or failed is never handed out again, since it would come out on the wrong package.
        Assert.Empty(await JobsAsync(program));
        Assert.Equal(HttpStatusCode.NoContent, (await program.PostAsJsonAsync("/agent/v1/print-jobs/" + label.JobId, new { printed = false, errorCode = "paper_out" })).StatusCode);
        Assert.Empty(await JobsAsync(program));

        // A reprint from the parcel page goes to the chosen printer.
        Guid parcel = scanned.GetProperty("parcelId").GetGuid();
        (HttpResponseMessage _, string parcelPage) = await owner.GetAsync("/staff/parcels/" + parcel);
        (HttpResponseMessage printed, string _) = await owner.PostAsync("/staff/parcels/" + parcel + "/print", parcelPage, ("printer", printer.ToString()));
        Assert.Equal("/staff/parcels/" + parcel + "?done=printed", printed.Headers.Location?.OriginalString);
        Assert.Contains(number, Assert.Single(await JobsAsync(program)).Payload, StringComparison.Ordinal);

        // The key works only for its own company, and not once the program is stopped.
        using HttpClient elsewhere = Agent("otherprint", key);
        Assert.Equal(HttpStatusCode.Unauthorized, (await elsewhere.GetAsync("/agent/v1/print-jobs")).StatusCode);
        using HttpClient forged = Agent("printco", key[..^4] + "AAAA");
        Assert.Equal(HttpStatusCode.Unauthorized, (await forged.GetAsync("/agent/v1/print-jobs")).StatusCode);
        using HttpClient anonymous = _host.Client("printco.techcrafters.ltd");
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/agent/v1/print-jobs")).StatusCode);

        string agentId = Regex.Match(later, "/printers/agents/(?<id>[0-9a-f-]{36})/stop").Groups["id"].Value;
        (HttpResponseMessage stopped, string _) = await owner.PostAsync(printers + "/agents/" + agentId + "/stop", later);
        Assert.Equal(printers + "?done=stopped", stopped.Headers.Location?.OriginalString);
        Assert.Equal(HttpStatusCode.Unauthorized, (await program.GetAsync("/agent/v1/print-jobs")).StatusCode);
        Assert.NotEqual(Guid.Empty, otherTenant);
    }

    [SqlServerFact]
    public async Task StaffWithoutTheseRoles_CannotScanCheckOrSeeParcels()
    {
        Guid tenant = NewTenant("quietco", "Quiet Co");
        using CookieClient owner = await OwnerAsync("quietco");
        Guid warehouse = await WarehouseAsync(tenant);
        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        Guid parcel = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456786")).GetProperty("parcelId").GetGuid();

        using CookieClient ada = await StaffAsync(owner, "quietco");

        // What a role does not allow is not shown at all: not in the menu, not on the home page, not as a button (owner, 2026-10-18).
        (HttpResponseMessage _, string ownerHome) = await owner.GetAsync("/staff");
        Assert.Contains("href=\"/staff/settings\"", ownerHome, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/receiving\"", ownerHome, StringComparison.Ordinal);
        (HttpResponseMessage _, string adaHome) = await ada.GetAsync("/staff");
        Assert.Contains("href=\"/staff/site\"", adaHome, StringComparison.Ordinal);
        foreach (string hidden in new[] { "/staff/receiving", "/staff/inspection", "/staff/parcels", "/staff/shipments", "/staff/insurance", "/staff/customers", "/staff/locations", "/staff/settings", "/staff/people", "/staff/roles", "/staff/devices", "/staff/company", "/staff/audit" })
        {
            Assert.DoesNotContain("href=\"" + hidden + "\"", adaHome, StringComparison.Ordinal);
        }

        (HttpResponseMessage _, string adaSite) = await ada.GetAsync("/staff/site");
        Assert.DoesNotContain("action=\"/staff/site/publish\"", adaSite, StringComparison.Ordinal);
        Assert.Contains("type=\"submit\"", adaSite, StringComparison.Ordinal);
        (HttpResponseMessage _, string ownerSite) = await owner.GetAsync("/staff/site");
        Assert.Contains("action=\"/staff/site/publish\"", ownerSite, StringComparison.Ordinal);
        (HttpResponseMessage _, string adaStation) = await ada.GetAsync("/staff/scan");
        Assert.Contains("Your role does not allow this.", adaStation, StringComparison.Ordinal);
        Assert.DoesNotContain("data-step=\"deliveries\"", adaStation, StringComparison.Ordinal);
        (HttpResponseMessage open, JsonElement _) = await ada.PostJsonAsync("/staff/scan/api/deliveries", adaStation, new { warehouseId = warehouse, carrier = "UPS", key = NewKey() });
        Assert.Equal(HttpStatusCode.BadRequest, open.StatusCode);
        (HttpResponseMessage scan, JsonElement _) = await ScanAsync(ada, adaStation, delivery, "1Z999AA10123456787");
        Assert.Equal(HttpStatusCode.BadRequest, scan.StatusCode);
        (HttpResponseMessage close, JsonElement _) = await ada.PostJsonAsync("/staff/scan/api/deliveries/" + delivery + "/close", adaStation, new { });
        Assert.Equal(HttpStatusCode.BadRequest, close.StatusCode);

        (HttpResponseMessage _, string refusedList) = await ada.GetAsync("/staff/parcels");
        Assert.DoesNotContain("1Z999AA10123456786", refusedList, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await ada.GetAsync("/staff/parcels/" + parcel)).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ada.GetAsync("/staff/parcels/" + parcel + "/label")).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ada.GetAsync("/staff/inspection/" + parcel)).Response.StatusCode);
        (HttpResponseMessage _, string insurance) = await ada.GetAsync("/staff/insurance");
        Assert.Contains("Your role does not allow this.", insurance, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await ada.GetAsync("/staff/insurance/policies/new")).Response.StatusCode);
        (HttpResponseMessage _, string shipments) = await ada.GetAsync("/staff/shipments?view=all");
        Assert.Contains("Your role does not allow this.", shipments, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, (await ada.GetAsync("/staff/shipments/export?view=all")).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ada.GetAsync("/staff/locations/warehouse/" + warehouse + "/printers")).Response.StatusCode);

        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        Assert.Equal(1, await context.Parcels.CountAsync());
        Assert.Equal(1, await context.InboundDeliveries.CountAsync());
    }

    // A double click that gets past the browser guard (two tabs, a slow page, no script): the same form twice at the same moment never fails (ADR-0019).
    [SqlServerFact]
    public async Task EveryForm_SentTwiceAtOnce_NeverFails()
    {
        Guid tenant = NewTenant("twiceco", "Twice Co");
        Guid platformTenant = _host.Platform.Portals["twiceco"].TenantId!.Value;
        await _host.InviteOwnerAsync(platformTenant);
        using CookieClient owner = _host.Browser("twiceco.techcrafters.ltd");
        string link = _host.Mailer.Invitations.Last(invitation => invitation.Link.Contains("twiceco", StringComparison.Ordinal)).Link;
        (HttpResponseMessage _, string invitation) = await owner.GetAsync(new Uri(link).PathAndQuery);
        string token = Uri.UnescapeDataString(link.Split("token=")[1]);
        List<string> failures = new();
        (HttpResponseMessage accepted, string _) = await TwiceAsync(failures, "invitation", () => owner.PostAsync("/invitation", invitation, ("token", token), ("password", Password)));
        (HttpResponseMessage _, string enrol) = await owner.GetAsync(accepted.Headers.Location?.OriginalString ?? "/staff/sign-in/enrol");
        string manualKey = ManualKey().Match(enrol).Groups["key"].Value;
        await TwiceAsync(failures, "enrol", () => owner.PostAsync("/staff/sign-in/enrol", enrol, ("code", Code(manualKey, DateTime.UtcNow))));
        (HttpResponseMessage _, string devicePage) = await owner.GetAsync("/devices/enrol");
        await TwiceAsync(failures, "device enrol", () => owner.PostAsync("/devices/enrol", devicePage, ("name", "Laptop"), ("kind", "pc")));

        // Sign out, then sign in again with two clicks on each step.
        (HttpResponseMessage _, string home) = await owner.GetAsync("/staff");
        await owner.PostAsync("/staff/sign-out", home);
        (HttpResponseMessage _, string signIn) = await owner.GetAsync("/staff");
        (HttpResponseMessage password, string _) = await TwiceAsync(failures, "sign-in", () => owner.PostAsync("/staff/sign-in", signIn, ("email", "grace@twiceco.example"), ("password", Password)));
        (HttpResponseMessage _, string verify) = await owner.GetAsync(password.Headers.Location?.OriginalString ?? "/staff/sign-in/verify");
        await TwiceAsync(failures, "verify", () => owner.PostAsync("/staff/sign-in/verify", verify, ("code", Code(manualKey, DateTime.UtcNow.AddSeconds(30)))));

        Guid warehouse = await WarehouseAsync(tenant);
        (HttpResponseMessage _, string roleForm) = await owner.GetAsync("/staff/roles/new");
        await TwiceAsync(failures, "role", () => owner.PostAsync("/staff/roles/save", roleForm, ("name", "Dock clerk"), ("permissions", "ops.receiving.receive")));
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Dock clerk</option>").Groups["id"].Value;
        await TwiceAsync(failures, "invite", () => owner.PostAsync("/staff/people/invite", people, ("fullName", "Ada Lovelace"), ("email", "ada@twiceco.example"), ("language", "en"), ("roleId", role), ("scope", "tenant")));
        (HttpResponseMessage _, string branchForm) = await owner.GetAsync("/staff/locations/branch");
        await TwiceAsync(failures, "branch", () => owner.PostAsync("/staff/locations/branch", branchForm, ("code", "PAP"), ("name", "Port-au-Prince office"), ("line1", "12 Rue Capois"),
            ("city", "Port-au-Prince"), ("countryCode", "HT"), ("phone", "+50922223333"), ("side", "Destination"), ("status", "Active"), ("showOnSite", "true")));
        (HttpResponseMessage _, string contactForm) = await owner.GetAsync("/staff/locations/contact");
        await TwiceAsync(failures, "contact", () => owner.PostAsync("/staff/locations/contact", contactForm, ("countryCode", "HT"), ("phones", "+50948605107"), ("sortOrder", "1")));
        (HttpResponseMessage _, string shelves) = await owner.GetAsync("/staff/locations/warehouse/" + warehouse + "/storage");
        await TwiceAsync(failures, "shelf", () => owner.PostAsync("/staff/locations/warehouse/" + warehouse + "/storage", shelves, ("code", "B-01"), ("zone", "storage")));
        (HttpResponseMessage _, string printers) = await owner.GetAsync("/staff/locations/warehouse/" + warehouse + "/printers");
        await TwiceAsync(failures, "printer", () => owner.PostAsync("/staff/locations/warehouse/" + warehouse + "/printers/", printers, ("name", "Dock 1"), ("connection", "network"), ("address", "10.0.0.5:9100"), ("dpi", "203")));
        await TwiceAsync(failures, "print program", () => owner.PostAsync("/staff/locations/warehouse/" + warehouse + "/printers/agents", printers, ("name", "Dock PC")));
        (HttpResponseMessage _, string settings) = await owner.GetAsync("/staff/settings");
        await TwiceAsync(failures, "settings", () => owner.PostAsync("/staff/settings", settings, ("currencyCode", "USD"), ("weightUnit", "Pound"), ("dimensionUnit", "Inch"), ("shipmentPrefix", "SH"),
            ("receivingPrefix", "WR"), ("invoicePrefix", "INV"), ("paymentPrefix", "PAY"), ("parcelPrefix", "PK")));
        (HttpResponseMessage _, string site) = await owner.GetAsync("/staff/site");
        await TwiceAsync(failures, "site", () => owner.PostAsync("/staff/site?language=en", site, ("displayName", "Twice Co")));
        await TwiceAsync(failures, "publish", () => owner.PostAsync("/staff/site/publish", site));
        (HttpResponseMessage _, string account) = await owner.GetAsync("/staff/account");
        await TwiceAsync(failures, "language", () => owner.PostAsync("/staff/account/language", account, ("language", "fr")));
        await owner.PostAsync("/staff/account/language", account, ("language", "en"));

        // Receiving: the scan app's calls, then the parcel page and the inspection station.
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana@example.com");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456784", "Shoes");
        (HttpResponseMessage _, string station) = await owner.GetAsync("/staff/scan?warehouse=" + warehouse);
        string openKey = NewKey();
        (HttpResponseMessage opened, JsonElement delivery) = await TwiceJsonAsync(failures, "open delivery", () => owner.PostJsonAsync("/staff/scan/api/deliveries", station, new { warehouseId = warehouse, carrier = "UPS", key = openKey }));
        Assert.True(opened.IsSuccessStatusCode, string.Join("\n", failures));
        Assert.True(opened.IsSuccessStatusCode, string.Join("\n", failures));
        Guid deliveryId = delivery.GetProperty("deliveryId").GetGuid();
        string scanKey = NewKey();
        (HttpResponseMessage _, JsonElement scanned) = await TwiceJsonAsync(failures, "scan, same key", () => ScanAsync(owner, station, deliveryId, "1Z999AA10123456784", scanKey));
        await TwiceJsonAsync(failures, "scan, two keys", () => ScanAsync(owner, station, deliveryId, "TBA123456789000"));
        Guid parcel = scanned.GetProperty("parcelId").GetGuid();
        (HttpResponseMessage _, string check) = await owner.GetAsync("/staff/inspection/" + parcel);
        await TwiceAsync(failures, "inspection", () => CheckAsync(owner, "/staff/inspection/" + parcel, check, "intact", new[] { "photo_package" }));
        (HttpResponseMessage _, string parcelPage) = await owner.GetAsync("/staff/parcels/" + parcel);
        string shelf = Regex.Match(parcelPage, "<option value=\"(?<id>[0-9a-f-]{36})\">B-01").Groups["id"].Value;
        string putKey = NewKey();
        await TwiceAsync(failures, "put away", () => owner.PostAsync("/staff/parcels/" + parcel + "/put-away", parcelPage, ("location", shelf), ("key", putKey)));
        await TwiceJsonAsync(failures, "close", () => owner.PostJsonAsync("/staff/scan/api/deliveries/" + deliveryId + "/close", station, new { }));
        (HttpResponseMessage _, string customer) = await owner.GetAsync("/staff/customers/" + ana);
        Assert.Contains(anaCode, customer, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);

        Assert.True(failures.Count == 0, string.Join("\n", failures));
    }

    // A request that fails comes back to the error page with its own method; a failed form post used to meet a GET-only page and show a blank 404 or 405.
    [SqlServerFact]
    public async Task ErrorPage_AnswersEveryMethod_WithAWayBack()
    {
        NewTenant("errco", "Error Co");
        using HttpClient client = _host.Client("errco.techcrafters.ltd");

        foreach (HttpMethod method in new[] { HttpMethod.Get, HttpMethod.Post })
        {
            using HttpRequestMessage request = new(method, "/error");
            HttpResponseMessage response = await client.SendAsync(request);
            string html = await response.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Contains("Something went wrong", html, StringComparison.Ordinal);
            Assert.Contains("href=\"/\"", html, StringComparison.Ordinal);
            Assert.DoesNotContain("Vixly", Regex.Replace(html, "<[^>]+>", string.Empty), StringComparison.Ordinal);
        }
    }

    // Sends the same request twice at the same moment; anything but a page, a redirect or a refusal the page shows is a failure.
    private static async Task<(HttpResponseMessage Response, string Html)> TwiceAsync(List<string> failures, string name, Func<Task<(HttpResponseMessage Response, string Html)>> send)
    {
        (HttpResponseMessage Response, string Html)[] both = await Task.WhenAll(send(), send());

        foreach ((HttpResponseMessage response, string html) in both)
        {
            if ((int)response.StatusCode >= 400)
            {
                failures.Add(name + ": " + (int)response.StatusCode + " " + Regex.Match(html, "role=\"alert\"[^>]*>(?<m>[^<]*)").Groups["m"].Value + " " + (html.Length > 300 ? html[..300] : html));
            }
        }

        return both.FirstOrDefault(item => (int)item.Response.StatusCode < 400, both[0]);
    }

    private static async Task<(HttpResponseMessage Response, JsonElement Json)> TwiceJsonAsync(List<string> failures, string name, Func<Task<(HttpResponseMessage Response, JsonElement Json)>> send)
    {
        (HttpResponseMessage Response, JsonElement Json)[] both = await Task.WhenAll(send(), send());

        foreach ((HttpResponseMessage response, JsonElement json) in both.Where(item => !item.Response.IsSuccessStatusCode))
        {
            failures.Add(name + ": " + (int)response.StatusCode + " " + (json.ValueKind == JsonValueKind.Object ? json.ToString() : string.Empty));
        }

        return both.FirstOrDefault(item => item.Response.IsSuccessStatusCode, both[0]);
    }

    private static string NewKey() => Guid.NewGuid().ToString("N");

    private static async Task<(string Station, Guid Delivery)> OpenAsync(CookieClient clerk, Guid warehouse, string carrier)
    {
        (HttpResponseMessage _, string station) = await clerk.GetAsync("/staff/scan?warehouse=" + warehouse);
        (HttpResponseMessage opened, JsonElement json) = await clerk.PostJsonAsync("/staff/scan/api/deliveries", station, new { warehouseId = warehouse, carrier, key = NewKey() });
        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);
        return (station, json.GetProperty("deliveryId").GetGuid());
    }

    private static Task<(HttpResponseMessage Response, JsonElement Json)> ScanAsync(CookieClient clerk, string station, Guid delivery, string barcode, string? key = null,
        bool damaged = false, Guid? printer = null) =>
        clerk.PostJsonAsync("/staff/scan/api/deliveries/" + delivery + "/scans", station, new { barcode, key = key ?? NewKey(), damaged, printerId = printer });

    private static async Task<JsonElement> ScanOkAsync(CookieClient clerk, string station, Guid delivery, string barcode, string? key = null, bool damaged = false, Guid? printer = null)
    {
        (HttpResponseMessage response, JsonElement json) = await ScanAsync(clerk, station, delivery, barcode, key, damaged, printer);
        Assert.True(response.StatusCode == HttpStatusCode.OK, json.ValueKind == JsonValueKind.Object && json.TryGetProperty("message", out JsonElement message) ? message.GetString() : response.StatusCode.ToString());
        return json;
    }

    // The inspection form as the station sends it: condition, weight and size in the company's units, and the photos taken.
    private static Task<(HttpResponseMessage Response, string Html)> CheckAsync(CookieClient clerk, string path, string form, string condition, string[] photos) =>
        clerk.PostFilesAsync(path, form, photos.Select(field => (field, field + ".png", Png())).ToArray(),
            ("key", Regex.Match(form, "name=\"key\" value=\"(?<key>[0-9a-f]{32})\"").Groups["key"].Value), ("condition", condition),
            ("weight", "2.5"), ("length", "30"), ("width", "20"), ("height", "10.5"));

    private HttpClient Agent(string slug, string key)
    {
        HttpClient client = _host.Client(slug + ".techcrafters.ltd");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        return client;
    }

    private static async Task<List<PrintJobDto>> JobsAsync(HttpClient program)
    {
        HttpResponseMessage response = await program.GetAsync("/agent/v1/print-jobs");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<PrintJobDto>>())!;
    }

    // What the outbox worker does for the parcel's email.
    private async Task DispatchAsync(Guid parcel)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        OperationsOutboxMessage message = await context.OutboxMessages.SingleAsync(item => item.StreamId == parcel && item.Type == OperationsReceivingMessages.ParcelNotice);
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(message.TenantId!.Value);
        IOperationsOutboxHandler handler = scope.ServiceProvider.GetServices<IOperationsOutboxHandler>().Single(item => item.MessageType == OperationsReceivingMessages.ParcelNotice);
        await handler.HandleAsync(message, CancellationToken.None);
    }

    private async Task<Guid> WarehouseAsync(Guid tenant)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        DateTimeOffset now = DateTimeOffset.UtcNow;
        OperationsBranch branch = OperationsBranch.Create(tenant, Details("MIA", "Miami"), "US", OperationsBranchLegal.None, now);
        OperationsWarehouse warehouse = OperationsWarehouse.Create(tenant, branch.Id, Details("WH1", "Doral"), OperationsWarehouseRoles.Receiving, true, now);
        context.AddRange(branch, warehouse);
        await context.SaveChangesAsync();
        return warehouse.Id;
    }

    private static OperationsLocationDetails Details(string code, string name) =>
        new(code, name, OperationsPostalAddress.Create("8400 NW 25th St", null, "Doral", "FL", "33122", "US"), null, null, null, true);

    private async Task<(Guid Id, string Code)> CustomerAsync(Guid tenant, string email)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        string code = "C" + Random.Shared.Next(10000, 99999).ToString(System.Globalization.CultureInfo.InvariantCulture);
        OperationsCustomer customer = OperationsCustomer.SignUp(tenant, "Ana", "Pierre", null, EmailAddress.Create(email), "+50937123456", LanguageCode.En, "$2a$12$hash", DateTimeOffset.UtcNow);
        customer.ConfirmEmail(code, DateTimeOffset.UtcNow);
        scope.ServiceProvider.GetRequiredService<IOperationsCustomerRepository>().Add(customer);
        await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None);
        return (customer.Id, code);
    }

    private async Task PreAlertAsync(Guid tenant, Guid customer, string tracking, string contents)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        // Announced the way the customer does it: inside a shipment that says where it goes (owner, 2026-10-18).
        Guid warehouse = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Warehouses.FirstAsync()).Id;
        IOperationsReceivingRepository receiving = scope.ServiceProvider.GetRequiredService<IOperationsReceivingRepository>();
        // The customer's open shipment with instructions, or a new one: several packages are announced in one shipment.
        Vixly.Operations.Domain.Shipments.OperationsShipment? shipment = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Shipments
            .FirstOrDefaultAsync(item => item.CustomerId == customer && item.DestinationCountryCode != null && item.Status == Vixly.Operations.Domain.Shipments.OperationsShipmentStatus.Open);

        if (shipment is null)
        {
            shipment = Vixly.Operations.Domain.Shipments.OperationsShipment.Request(tenant, customer, warehouse,
                Vixly.Operations.Domain.Shipments.OperationsShipmentInstructions.HomeDelivery(OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"),
                    "Ana Pierre", "+50937123456", Vixly.Operations.Domain.Shipments.OperationsShipmentOptions.None), DateTimeOffset.UtcNow);
            receiving.Add(shipment);
        }

        receiving.Add(OperationsPreAlert.Create(shipment, "UPS", tracking, "Shoe store", contents, 120m, "USD", null, DateTimeOffset.UtcNow));
        await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }

    // A PNG header: signature, then the IHDR chunk with the size.
    private static byte[] Png()
    {
        byte[] data = new byte[64];
        new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, (byte)'I', (byte)'H', (byte)'D', (byte)'R' }.CopyTo(data, 0);
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(data.AsSpan(16), 640);
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(data.AsSpan(20), 480);
        return data;
    }

    private static string Code(string manualKey, DateTime at) => new Totp(Base32Encoding.ToBytes(manualKey)).ComputeTotp(at);

    [GeneratedRegex("<code>(?<key>[A-Z2-7]{16,})</code>", RegexOptions.CultureInvariant)]
    private static partial Regex ManualKey();

    private Guid NewTenant(string slug, string company)
    {
        Guid tenant = Guid.NewGuid();
        _host.Platform.Tenant(slug, tenant, "active");
        _host.Platform.Accounts[tenant] = new OperationsTenantAccount(tenant, slug, company + " LLC", company, "en", "Grace Hopper", "grace@" + slug + ".example");
        return tenant;
    }

    private static async Task EnrolAsync(CookieClient browser)
    {
        (HttpResponseMessage _, string page) = await browser.GetAsync("/devices/enrol");
        await browser.PostAsync("/devices/enrol", page, ("name", "Laptop"), ("kind", "pc"));
        Assert.NotNull(browser.Cookie(OperationsCookies.Device));
    }

    // Ada, invited by the Owner with a role that edits the website only.
    // Owner, 2026-12-03 (legal package 7b): the Zelle terms are a versioned document under Terms and privacy, version "1", in effect when published.
    private static async Task PublishZelleTermsAsync(CookieClient owner, string text)
    {
        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/settings/terms");
        string draft = (await owner.PostAsync("/staff/settings/terms/new", list, ("kind", "ZelleTerms"), ("version", "1"), ("from", "Blank"))).Response.Headers.Location!.OriginalString;
        draft = draft[..draft.IndexOf('?', StringComparison.Ordinal)];
        (HttpResponseMessage _, string page) = await owner.GetAsync(draft);
        await owner.PostAsync(draft + "/save", page, ("language", "en"), ("version", "1"), ("acceptance", "false"), ("body", text));
        (HttpResponseMessage _, page) = await owner.GetAsync(draft);
        Assert.Equal("/staff/settings/terms?done=published", (await owner.PostAsync(draft + "/publish", page)).Response.Headers.Location?.OriginalString);
    }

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

    // Owner, 2026-10-20: the idle timer ends the session for real and lands on the plain sign-in page with the reason; a dead session says so too.
    [SqlServerFact]
    public async Task IdleSignOut_EndsTheSession_AndTheSignInPageSaysWhy()
    {
        NewTenant("idleco", "Idle Co");
        using CookieClient owner = await OwnerAsync("idleco");
        string token = owner.Cookie(OperationsCookies.Session)!;

        (HttpResponseMessage _, string home) = await owner.GetAsync("/staff");
        Assert.Contains("data-sign-out", home, StringComparison.Ordinal);
        (HttpResponseMessage idle, string _) = await owner.PostAsync("/staff/sign-out", home, ("reason", "idle"));
        Assert.Equal("/staff?idle=1", idle.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string signIn) = await owner.GetAsync("/staff?idle=1");
        Assert.Contains("You were signed out after 15 minutes without activity.", System.Net.WebUtility.HtmlDecode(signIn), StringComparison.Ordinal);
        Assert.Contains("name=\"password\"", signIn, StringComparison.Ordinal);
        Assert.DoesNotContain("ops-nav", signIn, StringComparison.Ordinal);

        // The old cookie sent again: the session is over, and the page says so.
        owner.Cookies.Add(new Uri("https://idleco.techcrafters.ltd"), new Cookie(OperationsCookies.Session, token, "/") { Secure = true, HttpOnly = true });
        (HttpResponseMessage ended, string _) = await owner.GetAsync("/staff/customers");
        Assert.Equal("/staff?ended=1", ended.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string again) = await owner.GetAsync("/staff?ended=1");
        Assert.Contains("Your session has ended.", System.Net.WebUtility.HtmlDecode(again), StringComparison.Ordinal);
    }

    private async Task<CookieClient> OwnerAsync(string slug) => (await OwnerWithKeyAsync(slug)).Browser;

    // Slice 5F step 2b: a person who enrols an authenticator app at the first sign-in, for the actions that ask for the second check.
    private async Task<CookieClient> PersonWithSecondFactorAsync(CookieClient owner, string slug, string roleName, string mailbox, params string[] permissions)
    {
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", form, new[] { ("name", roleName) }.Concat(permissions.Select(permission => ("permissions", permission))).ToArray());
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">" + Regex.Escape(roleName) + "</option>").Groups["id"].Value;
        await owner.PostAsync("/staff/people/invite", people, ("fullName", roleName + " Person"), ("email", mailbox + "@" + slug + ".example"), ("language", "en"), ("roleId", role),
            ("scope", "tenant"));
        string link = _host.Mailer.Invitations.Last().Link;
        CookieClient person = _host.Browser(slug + ".techcrafters.ltd");
        (HttpResponseMessage _, string invitation) = await person.GetAsync(new Uri(link).PathAndQuery);
        (HttpResponseMessage accepted, string _) = await person.PostAsync("/invitation", invitation, ("token", Uri.UnescapeDataString(link.Split("token=")[1])), ("password", Password));
        (HttpResponseMessage _, string enrol) = await person.GetAsync(accepted.Headers.Location!.OriginalString);
        await person.PostAsync("/staff/sign-in/enrol", enrol, ("code", Code(ManualKey().Match(enrol).Groups["key"].Value, DateTime.UtcNow)));
        await EnrolAsync(person);
        return person;
    }

    // Slice 5E: the owner with their authenticator secret, to approve a discount at the counter as the app would.
    private async Task<(CookieClient Browser, string ManualKey)> OwnerWithKeyAsync(string slug)
    {
        Guid tenant = _host.Platform.Portals[slug].TenantId!.Value;
        await _host.InviteOwnerAsync(tenant);
        CookieClient browser = _host.Browser(slug + ".techcrafters.ltd");
        string link = _host.Mailer.Invitations.Last(invitation => invitation.Link.Contains(slug, StringComparison.Ordinal)).Link;
        (HttpResponseMessage _, string invitation) = await browser.GetAsync(new Uri(link).PathAndQuery);
        (HttpResponseMessage accepted, string _) = await browser.PostAsync("/invitation", invitation, ("token", Uri.UnescapeDataString(link.Split("token=")[1])), ("password", Password));
        (HttpResponseMessage _, string enrol) = await browser.GetAsync(accepted.Headers.Location!.OriginalString);
        string manualKey = ManualKey().Match(enrol).Groups["key"].Value;
        await browser.PostAsync("/staff/sign-in/enrol", enrol, ("code", Code(manualKey, DateTime.UtcNow)));
        Assert.NotNull(browser.Cookie(OperationsCookies.Session));
        await EnrolAsync(browser);
        return (browser, manualKey);
    }

    // Slice 7: a dispatch to a warehouse that clears customs: the bundle, then its parcels; customs held then cleared; one parcel missing, lost, then found late;
    // ready for pickup once cleared, and one email when the whole shipment is ready.
    [SqlServerFact]
    public async Task Arrivals_ReceiveBundlesThenParcels_ClearCustoms_AndListWhatIsMissing()
    {
        Guid tenant = NewTenant("arriveco", "Arrive Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("arriveco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.arrive@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: true, withHub: false);
        (Guid shipment, List<OperationsParcel> parcels, string bundleNumber) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 2);
        string dispatchPath = await SentAsync(owner, origin, destination, bundleNumber);
        Guid dispatchId = Guid.Parse(dispatchPath[^36..]);
        string arrival = "/staff/arrivals/" + dispatchId;
        string here = "?warehouse=" + destination;

        // Coming: the dispatch is listed at its destination, and not at the origin.
        Assert.Contains(dispatchId.ToString(), (await owner.GetAsync("/staff/arrivals?warehouse=" + destination)).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(arrival + "?warehouse=" + origin)).Response.StatusCode);
        (HttpResponseMessage _, string page) = await owner.GetAsync(arrival + here);

        // Customs before anything was scanned in: nothing here yet (review).
        Assert.Contains("Not here", WebUtility.HtmlDecode((await owner.PostAsync(arrival + "/customs", page, ("warehouse", destination.ToString()), ("key", Key()), ("step", "in_customs"))).Html),
            StringComparison.Ordinal);

        // An unknown number is refused; the bundle arrives (the leg under way with it), twice is once; it cannot be finished before the bundle is opened.
        Assert.Contains("No bundle, box or parcel has that number.", WebUtility.HtmlDecode((await owner.PostAsync(arrival + "/scan", page, ("warehouse", destination.ToString()),
            ("code", "NOPE-1"))).Html), StringComparison.Ordinal);
        Assert.StartsWith(arrival + here + "&done=bundle&", (await owner.PostAsync(arrival + "/scan", page, ("warehouse", destination.ToString()), ("code", bundleNumber.ToLowerInvariant())))
            .Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.StartsWith(arrival + here + "&done=bundle_again&", (await owner.PostAsync(arrival + "/scan", page, ("warehouse", destination.ToString()), ("code", bundleNumber))).Response.Headers
            .Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal(Vixly.Operations.Domain.Dispatch.OperationsDispatchStatus.Arrived, (await DispatchRowAsync(tenant, dispatchId)).Status);
        Assert.Equal(OperationsMilestone.ArrivedDestinationCountry, (await ParcelRowAsync(tenant, parcels[0].Id)).Milestone);
        Assert.Contains("Open each bundle that ends here", WebUtility.HtmlDecode((await owner.PostAsync(arrival + "/finish", page, ("warehouse", destination.ToString()))).Html),
            StringComparison.Ordinal);

        // Opened, the first parcel is scanned: it arrived, but waits for customs here.
        Guid bundleId = (await ParcelRowAsync(tenant, parcels[0].Id)).BundleId!.Value;
        Assert.Equal(arrival + here + "&done=opened", (await owner.PostAsync(arrival + "/bundles/" + bundleId + "/open", page, ("warehouse", destination.ToString()))).Response.Headers.Location
            ?.OriginalString);
        Assert.StartsWith(arrival + here + "&done=parcel&", (await owner.PostAsync(arrival + "/scan", page, ("warehouse", destination.ToString()), ("code", parcels[0].Number!))).Response
            .Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal(OperationsMilestone.ArrivedDestinationWarehouse, (await ParcelRowAsync(tenant, parcels[0].Id)).Milestone);

        // Customs: held with a line for the customer (the parcels may not be collected), then cleared: the parcel here is ready for pickup.
        string heldKey = Key();
        Assert.Equal(arrival + here + "&done=customs", (await owner.PostAsync(arrival + "/customs", page, ("warehouse", destination.ToString()), ("key", heldKey), ("step", "held"),
            ("bundle", ""), ("message", "Invoice needed"))).Response.Headers.Location?.OriginalString);
        await owner.PostAsync(arrival + "/customs", page, ("warehouse", destination.ToString()), ("key", heldKey), ("step", "held"), ("bundle", ""), ("message", "Invoice needed"));
        // The bundle is open: only the parcel scanned in here is held, not the one missing from it (review).
        Assert.True((await ParcelRowAsync(tenant, parcels[0].Id)).Flags.HasFlag(OperationsParcelFlags.CustomsHeld));
        Assert.False((await ParcelRowAsync(tenant, parcels[1].Id)).Flags.HasFlag(OperationsParcelFlags.CustomsHeld));
        Assert.Contains("Choose a customs step.", WebUtility.HtmlDecode((await owner.PostAsync(arrival + "/customs", page, ("warehouse", destination.ToString()), ("key", Key()),
            ("step", "lost"))).Html), StringComparison.Ordinal);
        await owner.PostAsync(arrival + "/customs", page, ("warehouse", destination.ToString()), ("key", Key()), ("step", "cleared"), ("bundle", bundleId.ToString()));
        Assert.Equal(OperationsMilestone.ReadyForPickup, (await ParcelRowAsync(tenant, parcels[0].Id)).Milestone);
        Assert.False((await ParcelRowAsync(tenant, parcels[0].Id)).Flags.HasFlag(OperationsParcelFlags.CustomsHeld));
        // A notice is written; its handler sends nothing until the whole shipment is ready.
        Assert.Equal(1, await OutboxCountAsync(tenant, Vixly.Operations.Application.Arrivals.OperationsPickupNotice.MessageType));

        // Finished with the second parcel not scanned: it is missing; resolved as lost with a note, the customer has an exception and one email.
        Assert.Equal(arrival + here + "&done=finished_missing", (await owner.PostAsync(arrival + "/finish", page, ("warehouse", destination.ToString()))).Response.Headers.Location
            ?.OriginalString);
        Assert.Contains("This dispatch was received already.", WebUtility.HtmlDecode((await owner.PostAsync(arrival + "/finish", page, ("warehouse", destination.ToString()))).Html),
            StringComparison.Ordinal);
        OperationsArrivalDiscrepancy missing = Assert.Single(await DiscrepanciesAsync(tenant));
        Assert.Equal((OperationsDiscrepancyKind.MissingParcel, parcels[1].Id), (missing.Kind, missing.ParcelId!.Value));
        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/arrivals/discrepancies");
        Assert.Contains(parcels[1].Number!, list, StringComparison.Ordinal);
        Assert.Contains("Choose lost or settled and write a note.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/arrivals/discrepancies/" + missing.Id, list, ("outcome", "Lost"),
            ("note", " "))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/arrivals/discrepancies?done=1", (await owner.PostAsync("/staff/arrivals/discrepancies/" + missing.Id, list, ("outcome", "Lost"), ("note", "Not on the truck")))
            .Response.Headers.Location?.OriginalString);
        Assert.Contains("This discrepancy is closed already.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/arrivals/discrepancies/" + missing.Id, list, ("outcome", "Resolved"),
            ("note", "Again"))).Html), StringComparison.Ordinal);
        Assert.Equal(1, await OutboxCountAsync(tenant, "ops.events.update.v1"));

        // Found late: scanned after the dispatch was received, it arrives; cleared by customs, it is ready; the whole shipment is ready: one email.
        Assert.StartsWith(arrival + here + "&done=parcel&", (await owner.PostAsync(arrival + "/scan", page, ("warehouse", destination.ToString()), ("code", parcels[1].Number!))).Response
            .Headers.Location?.OriginalString, StringComparison.Ordinal);
        await owner.PostAsync(arrival + "/customs", page, ("warehouse", destination.ToString()), ("key", Key()), ("step", "cleared"), ("bundle", bundleId.ToString()));
        Assert.StartsWith(arrival + here + "&done=parcel_again&", (await owner.PostAsync(arrival + "/scan", page, ("warehouse", destination.ToString()), ("code", parcels[1].Number!))).Response
            .Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal(OperationsMilestone.ReadyForPickup, (await ParcelRowAsync(tenant, parcels[1].Id)).Milestone);

        // Each request that made a parcel ready writes a notice; the email goes once, when the whole shipment is ready.
        Assert.Equal(2, await OutboxCountAsync(tenant, Vixly.Operations.Application.Arrivals.OperationsPickupNotice.MessageType));

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();

            foreach (OperationsOutboxMessage message in await context.OutboxMessages.Where(item => item.Type == Vixly.Operations.Application.Arrivals.OperationsPickupNotice.MessageType && item.TenantId == tenant).ToListAsync())
            {
                Assert.Equal(shipment, message.StreamId);
                await scope.ServiceProvider.GetServices<IOperationsOutboxHandler>().Single(item => item.MessageType == message.Type).HandleAsync(message, CancellationToken.None);
                await context.SaveChangesAsync();
            }

            Assert.NotNull((await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == shipment)).PickupNotifiedUtc);
            List<OperationsTrackingEvent> events = await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectId == parcels[1].Id).ToListAsync();
            Assert.Equal("missing_in_transit", events.Single(item => item.Code == OperationsTrackingCodes.ExceptionRaised).Arguments()["cause"]);
            Assert.DoesNotContain(events, item => item.Code == OperationsTrackingCodes.CustomsHeld);
            Assert.Equal("Invoice needed", (await context.TrackingEvents.AsNoTracking().SingleAsync(item => item.SubjectId == parcels[0].Id
                && item.Code == OperationsTrackingCodes.CustomsHeld)).Arguments()["message"]);
            Assert.Single(events, item => item.Code == OperationsTrackingCodes.ArrivedDestinationWarehouse);
            Assert.Single(events, item => item.Code == OperationsTrackingCodes.ReadyForPickup);
            Assert.Equal(OperationsDiscrepancyStatus.Lost, (await context.ArrivalDiscrepancies.AsNoTracking().SingleAsync()).Status);
        }

        Vixly.Operations.Application.Ports.OperationsCustomerMail mail = Assert.Single(_host.CustomerMailer.Sent, item => item.Kind == OperationsCustomerMailKind.ReadyForPickup);
        Assert.Equal("Capois", mail.Extra["place"]);

        // Someone who only fills bundles sees no arrivals.
        using CookieClient worker = await PersonAsync(owner, "arriveco", "Bundler", "bundler.arrive", "ops.bundles.fill");
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await worker.GetAsync("/staff/arrivals")).Html).ToLowerInvariant(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await worker.GetAsync(arrival + here)).Response.StatusCode);
    }

    // Slice 7 (R-11): a dispatch for a warehouse served by a hub is received at the hub; the bundle goes on unopened on an onward dispatch;
    // its parcel is in transit, never manifested twice, and is ready for pickup at its warehouse (no customs there).
    [SqlServerFact]
    public async Task Arrivals_AHubReceivesForTheWarehouseItServes_AndSendsTheBundleOn()
    {
        Guid tenant = NewTenant("hubco", "Hub Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("hubco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.hub@example.com");
        (Guid destination, Guid hub) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: true);
        (Guid _, List<OperationsParcel> parcels, string bundleNumber) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1);
        string first = await SentAsync(owner, origin, destination, bundleNumber);
        Guid firstId = Guid.Parse(first[^36..]);

        // Bound for the hub, not for the warehouse it serves.
        Assert.DoesNotContain(firstId.ToString(), (await owner.GetAsync("/staff/arrivals?warehouse=" + destination)).Html, StringComparison.Ordinal);
        string atHub = "/staff/arrivals/" + firstId;
        (HttpResponseMessage _, string hubPage) = await owner.GetAsync(atHub + "?warehouse=" + hub);
        Assert.StartsWith(atHub + "?warehouse=" + hub + "&done=bundle&", (await owner.PostAsync(atHub + "/scan", hubPage, ("warehouse", hub.ToString()), ("code", bundleNumber))).Response.Headers
            .Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal(atHub + "?warehouse=" + hub + "&done=finished", (await owner.PostAsync(atHub + "/finish", hubPage, ("warehouse", hub.ToString()))).Response.Headers.Location?.OriginalString);
        OperationsParcel passing = await ParcelRowAsync(tenant, parcels[0].Id);
        Assert.Equal((hub, OperationsMilestone.ArrivedDestinationCountry), (passing.WarehouseId!.Value, passing.Milestone!.Value));

        // Onward from the hub: the bundle goes on; the parcel is in transit, not departed from its origin again.
        string onward = await SentAsync(owner, hub, destination, bundleNumber);
        Guid onwardId = Guid.Parse(onward[^36..]);
        Assert.True((await DispatchRowAsync(tenant, onwardId)).Onward);
        Assert.Contains(onwardId.ToString(), (await owner.GetAsync("/staff/arrivals?warehouse=" + destination)).Html, StringComparison.Ordinal);

        // At its warehouse, the parcel scanned straight away arrives with its bundle, which opens; no customs here: ready for pickup.
        string atEnd = "/staff/arrivals/" + onwardId;
        (HttpResponseMessage _, string endPage) = await owner.GetAsync(atEnd + "?warehouse=" + destination);
        Assert.StartsWith(atEnd + "?warehouse=" + destination + "&done=parcel_ready&", (await owner.PostAsync(atEnd + "/scan", endPage, ("warehouse", destination.ToString()),
            ("code", parcels[0].Number!))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal(atEnd + "?warehouse=" + destination + "&done=finished", (await owner.PostAsync(atEnd + "/finish", endPage, ("warehouse", destination.ToString()))).Response.Headers.Location
            ?.OriginalString);

        // Scanned again at the hub on the first dispatch: nothing moves back (review).
        Assert.StartsWith(atHub + "?warehouse=" + hub + "&done=bundle_again&", (await owner.PostAsync(atHub + "/scan", hubPage, ("warehouse", hub.ToString()), ("code", bundleNumber))).Response
            .Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal(destination, (await ParcelRowAsync(tenant, parcels[0].Id)).WarehouseId);
        Assert.Contains("Customs is not cleared at this warehouse.", WebUtility.HtmlDecode((await owner.PostAsync(atEnd + "/customs", endPage, ("warehouse", destination.ToString()),
            ("key", Key()), ("step", "held"))).Html), StringComparison.Ordinal);

        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        List<string> codes = await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectId == parcels[0].Id).Select(item => item.Code).ToListAsync();
        Assert.Single(codes, code => code == OperationsTrackingCodes.Manifested);
        Assert.Single(codes, code => code == OperationsTrackingCodes.DepartedOrigin);
        Assert.Single(codes, code => code == OperationsTrackingCodes.ArrivedDestinationCountry);
        Assert.Equal(2, codes.Count(code => code == OperationsTrackingCodes.InTransit));
        Assert.Single(codes, code => code == OperationsTrackingCodes.ReadyForPickup);
        Assert.Equal(OperationsMilestone.ReadyForPickup, (await context.Parcels.AsNoTracking().SingleAsync(item => item.Id == parcels[0].Id)).Milestone);
        Assert.Equal(2, await context.DispatchBundles.AsNoTracking().CountAsync());
        Assert.Empty(await context.ArrivalDiscrepancies.AsNoTracking().ToListAsync());
    }


    // Slice 7 step 2: the pickup counter: the company's proof and charges; storage billed with the destination charges; pay at the cashier, then release with ID, signature and code;
    // the person the customer named; a double click releases once; the customer sees it collected; someone without the right sees nothing.
    [SqlServerFact]
    public async Task Pickup_BillsChargesAndStorage_PaysFirst_ThenReleasesWithProof()
    {
        Guid tenant = NewTenant("pickupco", "Pickup Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("pickupco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.pickup@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false);
        (Guid shipment, List<OperationsParcel> parcels, string bundleNumber) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1);

        // Settings → Pickup: storage needs a fee; then an ID, a signature and a code, destination charges, storage after 2 free days at 1.50.
        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/pickup");
        Assert.Contains("a fee above zero when storage is charged", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/pickup", settingsPage, ("proofs", "Id"), ("storage", "true"),
            ("freeDays", "2"), ("fee", ""))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/settings/pickup?done=1", (await owner.PostAsync("/staff/settings/pickup", settingsPage, ("proofs", "Id"), ("proofs", "Signature"), ("proofs", "Code"),
            ("charges", "true"), ("storage", "true"), ("freeDays", "2"), ("fee", "1.50"))).Response.Headers.Location?.OriginalString);

        // Owner, 2026-12-03: the reminder days are the company's; four increasing days or nothing is saved.
        Assert.Contains("value=\"7, 14, 21, 25\"", (await owner.GetAsync("/staff/settings/pickup")).Html, StringComparison.Ordinal);
        Assert.Contains("Enter four days, each later than the one before", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/pickup", settingsPage, ("proofs", "Id"),
            ("storage", "true"), ("freeDays", "2"), ("fee", "1.50"), ("reminderDays", "10, 5, 20, 30"))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/settings/pickup?done=1", (await owner.PostAsync("/staff/settings/pickup", settingsPage, ("proofs", "Id"), ("proofs", "Signature"), ("proofs", "Code"),
            ("charges", "true"), ("storage", "true"), ("freeDays", "2"), ("fee", "1.50"), ("reminderDays", "7, 14, 21, 25"))).Response.Headers.Location?.OriginalString);

        // Received and ready at the destination; the customer named a cousin; ready for five days.
        string dispatchPath = await SentAsync(owner, origin, destination, bundleNumber);
        string arrival = "/staff/arrivals/" + dispatchPath[^36..];
        (HttpResponseMessage _, string arrivalPage) = await owner.GetAsync(arrival + "?warehouse=" + destination);
        Assert.Contains("done=parcel_ready", (await owner.PostAsync(arrival + "/scan", arrivalPage, ("warehouse", destination.ToString()), ("code", parcels[0].Number!))).Response.Headers.Location
            ?.OriginalString, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsShipment named = await context.Shipments.SingleAsync(item => item.Id == shipment);
            Assert.Equal(Vixly.Operations.Domain.Shipments.OperationsShipmentErrors.RecipientPhoneInvalid,
                Assert.Throws<Vixly.Shared.Kernel.Domain.DomainException>(() => named.ChangeCollector("Marie Joseph", "37000000", DateTimeOffset.UtcNow)).Error);
            named.ChangeCollector("Marie Joseph", "+50937111111", DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
            await context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [ops].[Parcels] SET [ReadyUtc] = DATEADD(day, -5, [ReadyUtc]) WHERE [Id] = {parcels[0].Id}");
        }

        // Owner, 2026-11-05: the counter lists nothing until the clerk searches; then only by a full phone (the cousin named, the sender) or
        // the shipment's number. Never by name or part of a phone.
        string counter = "/staff/pickup?warehouse=" + destination;
        (HttpResponseMessage _, string empty) = await owner.GetAsync(counter);
        Assert.DoesNotContain(shipment.ToString(), empty, StringComparison.Ordinal);

        // Owner, 2026-11-07: Clear · next customer only once a customer is being served.
        Assert.DoesNotContain("Clear · next customer", WebUtility.HtmlDecode(empty), StringComparison.Ordinal);
        Assert.Contains("Clear · next customer", WebUtility.HtmlDecode((await owner.GetAsync(counter + "&query=Pierre")).Html), StringComparison.Ordinal);
        Assert.Contains(shipment.ToString(), (await owner.GetAsync(counter + "&query=" + Uri.EscapeDataString("+509 3711 1111"))).Html, StringComparison.Ordinal);
        Assert.Contains(shipment.ToString(), (await owner.GetAsync(counter + "&query=37123456")).Html, StringComparison.Ordinal);
        string shipmentNumber = (await ShipmentRowAsync(tenant, shipment)).Number!;
        Assert.Contains(shipment.ToString(), (await owner.GetAsync(counter + "&query=" + shipmentNumber)).Html, StringComparison.Ordinal);
        Assert.DoesNotContain(shipment.ToString(), (await owner.GetAsync(counter + "&query=37999999")).Html, StringComparison.Ordinal);

        foreach (string refused in new[] { "7111111", "Marie Joseph", "Pierre" })
        {
            (HttpResponseMessage _, string partial) = await owner.GetAsync(counter + "&query=" + Uri.EscapeDataString(refused));
            Assert.DoesNotContain(shipment.ToString(), partial, StringComparison.Ordinal);
            Assert.Contains("Enter the full phone number", WebUtility.HtmlDecode(partial), StringComparison.Ordinal);
        }

        // A clerk without the company's customer list: each phone search recorded (only its last 4 digits), and stopped after the hour's limit;
        // the shipment's own number still opens it.
        using (CookieClient clerk = await PersonAsync(owner, "pickupco", "Pickup clerk", "clerk.pickup", "ops.pickup.release"))
        {
            for (int search = 0; search < Vixly.Operations.Domain.Access.OperationsAccessLimits.CustomerLookupsPerHour; search++)
            {
                await clerk.GetAsync(counter + "&query=37999999");
            }

            (HttpResponseMessage _, string limited) = await clerk.GetAsync(counter + "&query=37111111");
            Assert.DoesNotContain(shipment.ToString(), limited, StringComparison.Ordinal);
            Assert.Contains("in the last hour", WebUtility.HtmlDecode(limited), StringComparison.Ordinal);
            Assert.Contains(shipment.ToString(), (await clerk.GetAsync(counter + "&query=" + shipmentNumber)).Html, StringComparison.Ordinal);

            await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            List<string?> recorded = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().AuditEntries.AsNoTracking()
                .Where(entry => entry.ActionCode == "ops.lookups.pickup").Select(entry => entry.AfterJson).ToListAsync();
            Assert.Contains(recorded, after => after!.Contains("1111", StringComparison.Ordinal));
            Assert.DoesNotContain(recorded, after => after!.Contains("37111111", StringComparison.Ordinal) || after.Contains("37999999", StringComparison.Ordinal));
        }

        string path = "/staff/pickup/" + shipment;
        string here = "?warehouse=" + destination;
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(path + "?warehouse=" + origin)).Response.StatusCode);
        (HttpResponseMessage _, string page) = await owner.GetAsync(path + here);
        Assert.Contains("Marie Joseph", page, StringComparison.Ordinal);
        Assert.Contains("Clear · next customer", WebUtility.HtmlDecode(page), StringComparison.Ordinal);
        Assert.DoesNotContain("Back to the counter", WebUtility.HtmlDecode(page), StringComparison.Ordinal);
        Assert.Contains("Storage not billed yet: 4.50", WebUtility.HtmlDecode(page), StringComparison.Ordinal);
        (string, string)[] proof = { ("warehouse", destination.ToString()), ("collector", "Named"), ("idKind", "Passport"), ("idLast", "a123"),
            ("signature", "data:image/png;base64," + Convert.ToBase64String(Png())) };

        // Storage is billed first, with the duties typed; a bad amount is refused; twice is one invoice.
        Assert.Contains("Storage is owed: bill it first", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, proof.Append(("key", Key())).ToArray())).Html),
            StringComparison.Ordinal);
        Assert.Contains("Check the amounts", WebUtility.HtmlDecode((await owner.PostAsync(path + "/bill", page, ("warehouse", destination.ToString()), ("duties", "-1"))).Html),
            StringComparison.Ordinal);
        string billKey = Key();
        Assert.Equal(path + here + "&done=billed", (await owner.PostAsync(path + "/bill", page, ("warehouse", destination.ToString()), ("duties", "10"), ("localFee", "2.25"),
            ("key", billKey))).Response.Headers.Location?.OriginalString);
        await owner.PostAsync(path + "/bill", page, ("warehouse", destination.ToString()), ("duties", "10"), ("localFee", "2.25"), ("key", billKey));

        // Billed: no storage left to bill, so nothing new to bill without charges typed.
        Assert.Contains("There is nothing to bill.", WebUtility.HtmlDecode((await owner.PostAsync(path + "/bill", page, ("warehouse", destination.ToString()), ("key", Key()))).Html),
            StringComparison.Ordinal);
        Vixly.Operations.Domain.Billing.OperationsInvoice billed;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            billed = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Invoices.AsNoTracking()
                .SingleAsync(item => item.ShipmentId == shipment && item.Kind == Vixly.Operations.Domain.Billing.OperationsInvoiceKind.Destination);
            Assert.Equal(new[] { Vixly.Operations.Domain.Charges.OperationsChargeLineKind.Duties, Vixly.Operations.Domain.Charges.OperationsChargeLineKind.LocalFee,
                Vixly.Operations.Domain.Charges.OperationsChargeLineKind.Storage }, billed.Lines.Select(line => line.ChargeKind!.Value).ToArray());
            Assert.Equal(4.50m, billed.Lines.Single(line => line.ChargeKind == Vixly.Operations.Domain.Charges.OperationsChargeLineKind.Storage).Gross);
            Assert.Equal(destination, billed.WarehouseId);
        }

        // Pay first: refused until the cashier at the destination takes the payment.
        (HttpResponseMessage _, string billedPage) = await owner.GetAsync(path + here);
        Assert.Contains("Everything is paid at the cashier first", WebUtility.HtmlDecode(billedPage), StringComparison.Ordinal);
        Assert.Contains("Every invoice of the shipment is paid first", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, proof.Append(("key", Key())).ToArray())).Html),
            StringComparison.Ordinal);
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", destination.ToString()), ("float", "50"));
        (HttpResponseMessage _, string payPage) = await owner.GetAsync("/staff/cashier/invoices/" + billed.Id);
        await owner.PostAsync("/staff/cashier/invoices/" + billed.Id + "/pay", payPage, ("key", Key()), ("method_1", "Cash"),
            ("amount_1", billed.Total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));

        // The code: none sent yet, then one by email (its hash only is kept).
        Assert.Contains("No code was sent: send one to the customer first.", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, proof.Append(("key", Key())).ToArray())).Html),
            StringComparison.Ordinal);
        Assert.Equal(path + here + "&done=code", (await owner.PostAsync(path + "/code", page, ("warehouse", destination.ToString()))).Response.Headers.Location?.OriginalString);
        Vixly.Operations.Application.Ports.OperationsCustomerMail codeMail = _host.CustomerMailer.Sent.Last(item => item.Kind == OperationsCustomerMailKind.PickupCode);
        string code = codeMail.Extra["code"];
        Assert.Matches("^[0-9]{6}$", code);
        string wrong = code == "000000" ? "111111" : "000000";

        // The proof: the ID's last four characters, the signature and the code; each is checked.
        Assert.Contains("Choose the ID shown", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, ("warehouse", destination.ToString()), ("collector", "Named"),
            ("code", code), ("key", Key()))).Html), StringComparison.Ordinal);
        Assert.Contains("signs on the screen", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, ("warehouse", destination.ToString()), ("collector", "Named"),
            ("idKind", "Passport"), ("idLast", "A123"), ("code", code), ("key", Key()))).Html), StringComparison.Ordinal);
        Assert.Contains("does not match", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, proof.Append(("code", wrong)).Append(("key", Key())).ToArray())).Html),
            StringComparison.Ordinal);

        // Five wrong tries stop the code (review); a new one may be sent, not twice within two minutes.
        for (int tries = 2; tries < 5; tries++)
        {
            await owner.PostAsync(path + "/release", page, proof.Append(("code", wrong)).Append(("key", Key())).ToArray());
        }

        Assert.Contains("too many wrong tries", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, proof.Append(("code", wrong)).Append(("key", Key())).ToArray())).Html),
            StringComparison.Ordinal);
        Assert.Contains("too many wrong tries", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, proof.Append(("code", code)).Append(("key", Key())).ToArray())).Html),
            StringComparison.Ordinal);
        Assert.Contains("Wait two minutes", WebUtility.HtmlDecode((await owner.PostAsync(path + "/code", page, ("warehouse", destination.ToString()))).Html), StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Database
                .ExecuteSqlInterpolatedAsync($"UPDATE [ops].[Shipments] SET [PickupCodeUtc] = DATEADD(minute, -3, [PickupCodeUtc]) WHERE [Id] = {shipment}");
        }

        Assert.Equal(path + here + "&done=code", (await owner.PostAsync(path + "/code", page, ("warehouse", destination.ToString()))).Response.Headers.Location?.OriginalString);
        code = _host.CustomerMailer.Sent.Last(item => item.Kind == OperationsCustomerMailKind.PickupCode).Extra["code"];
        string releaseKey = Key();
        (string, string)[] good = proof.Append(("code", code)).Append(("key", releaseKey)).ToArray();
        Assert.Equal(path + here + "&done=released", (await owner.PostAsync(path + "/release", page, good)).Response.Headers.Location?.OriginalString);
        Assert.Equal(path + here + "&done=released", (await owner.PostAsync(path + "/release", page, good)).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Pickup.OperationsPickupRelease release = await context.PickupReleases.AsNoTracking().SingleAsync();
            Assert.Equal(("Marie Joseph", Vixly.Operations.Domain.Pickup.OperationsPickupCollector.Named, "A123", true, 1),
                (release.CollectorName, release.Collector, release.IdLast, release.CodeChecked, release.ParcelCount));
            Assert.NotNull(release.SignatureKey);
            Assert.Equal(OperationsMilestone.Delivered, (await context.Parcels.AsNoTracking().SingleAsync(item => item.Id == parcels[0].Id)).Milestone);
            OperationsShipment collected = await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == shipment);
            Assert.NotNull(collected.PickedUpUtc);
            Assert.DoesNotContain(code, collected.PickupCodeProtected ?? string.Empty, StringComparison.Ordinal);
            Assert.Single(await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectId == parcels[0].Id && item.Code == OperationsTrackingCodes.PickedUp).ToListAsync());
            Assert.Equal(Vixly.Operations.Domain.Shipments.OperationsShipmentErrors.CollectorLocked,
                Assert.Throws<Vixly.Shared.Kernel.Domain.DomainException>(() => collected.ChangeCollector("Paul", "+50937222222", DateTimeOffset.UtcNow)).Error);
        }

        (HttpResponseMessage _, string done) = await owner.GetAsync(path + here);
        Assert.Contains("<strong>Marie Joseph</strong>", WebUtility.HtmlDecode(done), StringComparison.Ordinal);
        Assert.DoesNotContain("/release", done, StringComparison.Ordinal);
        Assert.DoesNotContain(shipment.ToString(), (await owner.GetAsync("/staff/pickup?warehouse=" + destination + "&query=37111111")).Html, StringComparison.Ordinal);

        // Owner, 2026-11-20: collected and paid, so completed; it leaves To send for Completed.
        Assert.Contains("data-status=\"Completed\"", (await owner.GetAsync("/staff/shipments/" + shipment)).Html, StringComparison.Ordinal);
        Assert.DoesNotContain("/staff/shipments/" + shipment, (await owner.GetAsync("/staff/shipments?view=to_send")).Html, StringComparison.Ordinal);
        Assert.Contains("/staff/shipments/" + shipment, (await owner.GetAsync("/staff/shipments?view=completed")).Html, StringComparison.Ordinal);

        // Someone who only fills bundles sees no counter.
        using CookieClient worker = await PersonAsync(owner, "pickupco", "Bundler", "bundler.pickup", "ops.bundles.fill");
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await worker.GetAsync("/staff/pickup")).Html).ToLowerInvariant(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await worker.GetAsync(path + here)).Response.StatusCode);

        // Owner, 2026-11-07 (manager reports R-1, R-2): the arrival, the pickup and its release, for whoever covers the destination only.
        string dispatchNumber = await DispatchNumberAsync(tenant, Guid.Parse(dispatchPath[^36..]));
        string arrivals = (await owner.GetAsync("/staff/reports/arrivals/export?format=csv")).Html;
        Assert.Contains(" · PAP1 · " + dispatchNumber + "\",1,1,0,0,0,", arrivals, StringComparison.Ordinal);
        string pickups = (await owner.GetAsync("/staff/reports/pickups/export?format=csv&by=warehouse")).Html;
        Assert.StartsWith("\"Item\",", pickups.TrimStart('\uFEFF'), StringComparison.Ordinal);
        Assert.Contains("\"PAP1 · Capois\",1,1,", pickups, StringComparison.Ordinal);
        string releases = (await owner.GetAsync("/staff/reports/pickup_releases/export?format=csv")).Html;
        Assert.Contains(" · PAP1 · " + shipmentNumber + " · Marie Joseph · ", releases, StringComparison.Ordinal);
        Assert.Contains(" · Marie Joseph · ", releases, StringComparison.Ordinal);
        Assert.Contains("\",1,1", releases, StringComparison.Ordinal);

        using (CookieClient atOrigin = await PersonAtAsync(owner, "pickupco", "Origin reports", "origin.reports", origin, "ops.reports.operations"))
        {
            Assert.DoesNotContain(shipmentNumber, (await atOrigin.GetAsync("/staff/reports/pickup_releases/export?format=csv")).Html, StringComparison.Ordinal);
            Assert.DoesNotContain(dispatchNumber, (await atOrigin.GetAsync("/staff/reports/arrivals/export?format=csv")).Html, StringComparison.Ordinal);
            Assert.DoesNotContain("PAP1", (await atOrigin.GetAsync("/staff/reports/pickups/export?format=csv&by=warehouse")).Html, StringComparison.Ordinal);
        }

        // Owner, 2026-11-07: every step names its warehouse, so the activity counts the destination's arrival, ready and pickup, and the origin's departure.
        string activity = (await owner.GetAsync("/staff/reports/activity/export?format=csv&by=warehouse")).Html;
        Assert.Contains("\"PAP1 · Capois\",0,0,0,0,1,1,1,0,0", activity, StringComparison.Ordinal);
        Assert.Matches("\"WH1 · Doral\",[0-9]+,[0-9]+,[0-9]+,1,", activity);
        Assert.Contains("\"Doral\",1,", (await owner.GetAsync("/staff/reports/dwell/export?format=csv")).Html, StringComparison.Ordinal);

        using CookieClient atDestination = await PersonAtAsync(owner, "pickupco", "Destination reports", "destination.reports", destination, "ops.reports.operations");
        Assert.Contains(shipmentNumber, (await atDestination.GetAsync("/staff/reports/pickup_releases/export?format=csv")).Html, StringComparison.Ordinal);
    }

    // Slice 7 step 4 (R-8): a partner agent, only while the plan includes partner agents; at the partner's warehouse only: receives, releases; no prices, invoices,
    // customers or other warehouses; no role can be added; no money where the partner does not handle it; refused at sign-in once the plan no longer has it.
    [SqlServerFact]
    public async Task PartnerAgent_WorksOnlyAtThePartnersWarehouse_SeesNoMoney_AndOnlyWhileThePlanHasIt()
    {
        Guid tenant = NewTenant("partnerco", "Partner Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("partnerco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.partner@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false, partner: true);
        (Guid shipment, List<OperationsParcel> parcels, string bundleNumber) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1);

        // Not in the plan: refused. A warehouse the company runs itself: refused.
        _host.Features.Tenants[tenant] = new OperationsPlanFeatures(true, true) { PartnerAgents = false };
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        Assert.Contains("action=\"/staff/people/invite-partner\"", people, StringComparison.Ordinal);
        (string, string)[] invite = { ("fullName", "Paul Partner"), ("email", "paul@capois.example"), ("language", "en"), ("warehouseId", destination.ToString()) };
        Assert.Contains("Partner agents are not part of the company’s plan.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/people/invite-partner", people, invite)).Html),
            StringComparison.Ordinal);
        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All;
        Assert.Contains("Choose a warehouse run by a partner.", WebUtility.HtmlDecode((await owner.PostAsync("/staff/people/invite-partner", people,
            invite.Take(3).Append(("warehouseId", origin.ToString())).ToArray())).Html), StringComparison.Ordinal);

        // Invited for the partner's warehouse; listed as its partner agent; no role can be added.
        string member = (await owner.PostAsync("/staff/people/invite-partner", people, invite)).Response.Headers.Location!.OriginalString;
        Assert.Contains("Partner agent · Capois", WebUtility.HtmlDecode((await owner.GetAsync("/staff/people")).Html), StringComparison.Ordinal);
        (HttpResponseMessage _, string memberPage) = await owner.GetAsync(member);
        Assert.DoesNotContain("/grant\"", memberPage, StringComparison.Ordinal);
        (HttpResponseMessage _, string roleForm) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", roleForm, ("name", "Clerk"), ("permissions", "ops.customers.view"));
        string clerk = Regex.Match((await owner.GetAsync("/staff/people")).Html, "<option value=\"(?<id>[0-9a-f-]{36})\">Clerk</option>").Groups["id"].Value;
        Assert.Contains("no other role", (await owner.PostAsync(member.Split('?')[0] + "/grant", memberPage, ("roleId", clerk), ("scope", "tenant"))).Html,
            StringComparison.Ordinal);

        string link = _host.Mailer.Invitations.Last().Link;
        using CookieClient paul = _host.Browser("partnerco.techcrafters.ltd");
        await paul.AcceptInvitationAsync(link, Password);
        await EnrolAsync(paul);

        // The menu: arrivals, the counter and deliveries; nothing about customers, shipments, invoices or the cashier.
        (HttpResponseMessage _, string home) = await paul.GetAsync("/staff");
        Assert.Contains("href=\"/staff/pickup\"", home, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/staff/customers\"", home, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/staff/cashier\"", home, StringComparison.Ordinal);
        foreach (string refused in new[] { "/staff/customers", "/staff/shipments", "/staff/cashier", "/staff/people" })
        {
            Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await paul.GetAsync(refused)).Html).ToLowerInvariant(), StringComparison.Ordinal);
        }

        // Receives at the partner's warehouse, never at the origin.
        string dispatchPath = await SentAsync(owner, origin, destination, bundleNumber);
        string arrival = "/staff/arrivals/" + dispatchPath[^36..];
        (HttpResponseMessage _, string arrivalPage) = await paul.GetAsync(arrival + "?warehouse=" + destination);
        Assert.Contains("done=parcel_ready", (await paul.PostAsync(arrival + "/scan", arrivalPage, ("warehouse", destination.ToString()), ("code", parcels[0].Number!))).Response.Headers.Location
            ?.OriginalString, StringComparison.Ordinal);

        // The counter: no invoices or amounts; billing refused; the origin's counter not found.
        string path = "/staff/pickup/" + shipment;
        (HttpResponseMessage _, string page) = await paul.GetAsync(path + "?warehouse=" + destination);
        Assert.Contains("Nothing to pay here.", WebUtility.HtmlDecode(page), StringComparison.Ordinal);
        Assert.DoesNotContain("/staff/cashier/invoices/", page, StringComparison.Ordinal);
        Assert.DoesNotContain("/bill\"", page, StringComparison.Ordinal);
        Assert.Contains("Payments are not taken here", WebUtility.HtmlDecode((await paul.PostAsync(path + "/bill", page, ("warehouse", destination.ToString()), ("duties", "10"),
            ("key", Key()))).Html), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await paul.GetAsync(path + "?warehouse=" + origin)).Response.StatusCode);

        // Once the plan no longer has it: nothing is allowed, and the next sign-in is refused.
        _host.Features.Tenants[tenant] = new OperationsPlanFeatures(true, true) { PartnerAgents = false };
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await paul.GetAsync("/staff/pickup")).Html).ToLowerInvariant(), StringComparison.Ordinal);
        using CookieClient again = _host.Browser("partnerco.techcrafters.ltd");
        (HttpResponseMessage _, string signIn) = await again.GetAsync("/staff");
        Assert.Contains("Partner access is not available for this company right now.", WebUtility.HtmlDecode((await again.PostAsync("/staff/sign-in", signIn,
            ("email", "paul@capois.example"), ("password", Password))).Html), StringComparison.Ordinal);
        Assert.Null(again.Cookie(OperationsCookies.Session));
    }

    // Slice 7 step 3: home delivery: the company's settings; a route planned for a driver who signs in; started, the customers told; the driver records at the door with
    // the proof asked; a failure counts a try and the last one leaves the parcel waiting for pickup; the run sheet; the cash settled; no one else sees the route.
    [SqlServerFact]
    public async Task Delivery_PlansARoute_TheDriverRecordsAtTheDoor_TheLastFailureWaitsForPickup()
    {
        Guid tenant = NewTenant("deliveryco", "Delivery Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("deliveryco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.delivery@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false, deliversHome: true);
        (Guid first, List<OperationsParcel> firstParcels, string firstBundle) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, home: true);
        (Guid second, List<OperationsParcel> secondParcels, string secondBundle) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, home: true);

        foreach ((string bundle, OperationsParcel parcel) in new[] { (firstBundle, firstParcels[0]), (secondBundle, secondParcels[0]) })
        {
            string dispatchPath = await SentAsync(owner, origin, destination, bundle);
            string arrival = "/staff/arrivals/" + dispatchPath[^36..];
            (HttpResponseMessage _, string arrivalPage) = await owner.GetAsync(arrival + "?warehouse=" + destination);
            await owner.PostAsync(arrival + "/scan", arrivalPage, ("warehouse", destination.ToString()), ("code", parcel.Number!));
            Assert.Equal(OperationsMilestone.ArrivedDestinationWarehouse, (await ParcelRowAsync(tenant, parcel.Id)).Milestone);
        }

        // Settings → Delivery: two tries, then it waits for pickup; a signature and the ID at the door.
        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/delivery");
        Assert.Contains("tries from 1 to 10", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/delivery", settingsPage, ("recording", "Phone"), ("tries", "0"),
            ("afterFailed", "WaitForPickup"))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/settings/delivery?done=1", (await owner.PostAsync("/staff/settings/delivery", settingsPage, ("recording", "Phone"), ("tries", "2"),
            ("afterFailed", "WaitForPickup"), ("proofs", "Signature"), ("proofs", "Id"), ("emails", "true"))).Response.Headers.Location?.OriginalString);

        // A driver who signs in; the desk lists both shipments and offers the driver.
        using CookieClient driver = await PersonAsync(owner, "deliveryco", "Driver", "driver.delivery", "ops.delivery.drive");
        string desk = "/staff/delivery?warehouse=" + destination;
        (HttpResponseMessage _, string deskPage) = await owner.GetAsync(desk);
        Assert.Contains(first.ToString(), deskPage, StringComparison.Ordinal);
        Assert.Contains(second.ToString(), deskPage, StringComparison.Ordinal);
        string driverId = Regex.Match(deskPage, "<option value=\"(?<id>[0-9a-f-]{36})\">Driver Person</option>").Groups["id"].Value;
        Assert.NotEmpty(driverId);
        string today = Regex.Match(deskPage, "name=\"date\"[^>]*value=\"(?<day>[0-9-]{10})\"").Groups["day"].Value;
        Assert.Contains("Choose a driver who may drive", WebUtility.HtmlDecode((await owner.PostAsync("/staff/delivery", deskPage, ("warehouse", destination.ToString()), ("key", Key()),
            ("date", today), ("shipments", first.ToString()))).Html), StringComparison.Ordinal);
        string planKey = Key();
        (string, string)[] plan = { ("warehouse", destination.ToString()), ("key", planKey), ("date", today), ("driver", driverId), ("shipments", first.ToString()), ("shipments", second.ToString()) };
        string route = Regex.Match((await owner.PostAsync("/staff/delivery", deskPage, plan)).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/delivery/routes/[0-9a-f-]{36}").Value;
        Assert.NotEmpty(route);
        Assert.StartsWith(route, (await owner.PostAsync("/staff/delivery", deskPage, plan)).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.DoesNotContain(first.ToString(), (await owner.GetAsync(desk)).Html, StringComparison.Ordinal);

        // The driver sees their route; someone without the right does not; the run sheet prints.
        Assert.Contains(route, (await driver.GetAsync("/staff/drive")).Html, StringComparison.Ordinal);
        using CookieClient worker = await PersonAsync(owner, "deliveryco", "Bundler", "bundler.delivery", "ops.bundles.fill");
        Assert.Equal(HttpStatusCode.NotFound, (await worker.GetAsync(route)).Response.StatusCode);
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await worker.GetAsync("/staff/delivery")).Html).ToLowerInvariant(), StringComparison.Ordinal);
        (HttpResponseMessage sheet, string _) = await owner.GetAsync(route + "/sheet");
        Assert.Equal("application/pdf", sheet.Content.Headers.ContentType?.MediaType);

        // The driver starts it: out for delivery, the customer told.
        (HttpResponseMessage _, string routePage) = await driver.GetAsync(route);
        Assert.Equal(route + "?done=started", (await driver.PostAsync(route + "/start", routePage)).Response.Headers.Location?.OriginalString);
        Assert.Equal(OperationsMilestone.OutForDelivery, (await ParcelRowAsync(tenant, firstParcels[0].Id)).Milestone);
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            IOperationsOutboxHandler handler = scope.ServiceProvider.GetServices<IOperationsOutboxHandler>()
                .Single(item => item.MessageType == Vixly.Operations.Application.Delivery.OperationsOutForDeliveryNotice.MessageType);

            foreach (OperationsOutboxMessage message in await context.OutboxMessages.AsNoTracking()
                .Where(item => item.TenantId == tenant && item.Type == Vixly.Operations.Application.Delivery.OperationsOutForDeliveryNotice.MessageType).ToListAsync())
            {
                await handler.HandleAsync(message, CancellationToken.None);
            }
        }

        Assert.Equal(2, _host.CustomerMailer.Sent.Count(item => item.Kind == OperationsCustomerMailKind.OutForDelivery && item.Extra["shipment"].Length > 0));

        // At the door: the proof asked is checked; delivered, then the other one failed.
        (HttpResponseMessage _, string outPage) = await driver.GetAsync(route);
        List<string> stops = Regex.Matches(outPage, route + "/stops/(?<id>[0-9a-f-]{36})\"").Select(match => match.Groups["id"].Value).Distinct().ToList();
        Assert.Equal(2, stops.Count);
        Assert.Contains("signs on the screen", WebUtility.HtmlDecode((await driver.PostAsync(route + "/stops/" + stops[0], outPage, ("outcome", "delivered"), ("receiver", "Jean Baptiste"),
            ("idKind", "Passport"), ("idLast", "a123"))).Html), StringComparison.Ordinal);
        Assert.Contains("name of the person who received it", WebUtility.HtmlDecode((await driver.PostAsync(route + "/stops/" + stops[0], outPage, ("outcome", "delivered"), ("receiver", " "),
            ("idKind", "Passport"), ("idLast", "a123"), ("signature", "data:image/png;base64," + Convert.ToBase64String(Png())))).Html), StringComparison.Ordinal);
        (string, string)[] delivered = { ("outcome", "delivered"), ("receiver", "Jean Baptiste"), ("idKind", "Passport"), ("idLast", "a123"),
            ("signature", "data:image/png;base64," + Convert.ToBase64String(Png())) };
        Assert.StartsWith(route + "?done=recorded", (await driver.PostAsync(route + "/stops/" + stops[0], outPage, delivered)).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.StartsWith(route + "?done=recorded", (await driver.PostAsync(route + "/stops/" + stops[0], outPage, delivered)).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.StartsWith(route + "?done=recorded", (await driver.PostAsync(route + "/stops/" + stops[1], outPage, ("outcome", "failed"), ("failure", "not_home"))).Response.Headers.Location
            ?.OriginalString, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(OperationsMilestone.Delivered, (await context.Parcels.AsNoTracking().SingleAsync(item => item.Id == firstParcels[0].Id)).Milestone);
            Assert.NotNull((await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == first)).DeliveredUtc);
            OperationsParcel failed = await context.Parcels.AsNoTracking().SingleAsync(item => item.Id == secondParcels[0].Id);
            Assert.Equal((OperationsMilestone.ArrivedDestinationWarehouse, 1, (Guid?)null), (failed.Milestone, failed.DeliveryTries, failed.RouteId));
            Vixly.Operations.Domain.Delivery.OperationsDeliveryStop stop = await context.DeliveryStops.AsNoTracking().SingleAsync(item => item.ShipmentId == first);
            Assert.Equal(("Jean Baptiste", "A123", false), (stop.ReceiverName, stop.IdLast, stop.FromSheet));
            Assert.NotNull(stop.SignatureKey);
            Assert.Equal(Vixly.Operations.Domain.Delivery.OperationsRouteStatus.Returned, (await context.DeliveryRoutes.AsNoTracking().SingleAsync()).Status);
            Assert.Single(await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectId == firstParcels[0].Id && item.Code == OperationsTrackingCodes.Delivered).ToListAsync());
        }

        // Back: the driver cannot settle; the planner does, with nothing collected.
        (HttpResponseMessage _, string backPage) = await owner.GetAsync(route);
        (HttpResponseMessage _, string driverBack) = await driver.GetAsync(route);
        Assert.DoesNotContain("/settle", driverBack, StringComparison.Ordinal);
        Assert.Contains("your role does not allow this", WebUtility.HtmlDecode((await driver.PostAsync(route + "/settle", driverBack, ("handedIn", "0"))).Html).ToLowerInvariant(),
            StringComparison.Ordinal);
        Assert.Equal(route + "?done=settled", (await owner.PostAsync(route + "/settle", backPage, ("handedIn", "0"))).Response.Headers.Location?.OriginalString);

        // A second try fails too: the last one; it now waits for pickup at the counter.
        (HttpResponseMessage _, string againPage) = await owner.GetAsync(desk);
        Assert.Contains(second.ToString(), againPage, StringComparison.Ordinal);
        string again = Regex.Match((await owner.PostAsync("/staff/delivery", againPage, ("warehouse", destination.ToString()), ("key", Key()), ("date", today), ("driver", driverId),
            ("shipments", second.ToString()))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/delivery/routes/[0-9a-f-]{36}").Value;
        (HttpResponseMessage _, string againRoute) = await owner.GetAsync(again);
        Assert.Equal(again + "?done=started", (await owner.PostAsync(again + "/start", againRoute)).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string againOut) = await driver.GetAsync(again);
        string lastStop = Regex.Match(againOut, again + "/stops/(?<id>[0-9a-f-]{36})\"").Groups["id"].Value;
        Assert.StartsWith(again + "?done=recorded", (await driver.PostAsync(again + "/stops/" + lastStop, againOut, ("outcome", "failed"), ("failure", "other"), ("note", "Gate locked")))
            .Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        OperationsParcel waiting = await ParcelRowAsync(tenant, secondParcels[0].Id);
        Assert.Equal((OperationsMilestone.ReadyForPickup, 2), (waiting.Milestone, waiting.DeliveryTries));
        Assert.Contains(second.ToString(), (await owner.GetAsync("/staff/pickup?warehouse=" + destination + "&query=" + (await ShipmentRowAsync(tenant, second)).Number)).Html,
            StringComparison.Ordinal);
        Assert.DoesNotContain(second.ToString(), (await owner.GetAsync(desk)).Html, StringComparison.Ordinal);

        // Owner, 2026-11-07 (manager reports R-3): two routes, three stops, one delivered on the first try, two failed; the failures by reason; activity by warehouse.
        string deliveries = (await owner.GetAsync("/staff/reports/deliveries/export?format=csv")).Html;
        Assert.Contains("\"Driver Person\",2,3,1,2,100,", deliveries, StringComparison.Ordinal);
        string failures = (await owner.GetAsync("/staff/reports/delivery_failures/export?format=csv")).Html;
        Assert.Contains("\"No one at home\",1", failures, StringComparison.Ordinal);
        Assert.Contains("\"Other\",1", failures, StringComparison.Ordinal);
        // The delivery and the failure (one parcel, twice) are counted at the route's warehouse.
        Assert.Matches("\"PAP1 · Capois\",[0-9,]*,1,1\\r?\\n", (await owner.GetAsync("/staff/reports/activity/export?format=csv&by=warehouse")).Html);
    }

    // Slice 7 step 3: the run sheet and cash on delivery: duties billed before the round; a driver named only; staff enter the sheet (the signature on paper); exactly what is owed
    // is collected; the last failure sends the parcel back; the route settles once the cash is paid in, a difference with a note; the parcel leaves for its sender.
    [SqlServerFact]
    public async Task Delivery_FromTheRunSheet_CollectsCash_SettlesOncePaidIn_AndReturnsTheLastFailure()
    {
        Guid tenant = NewTenant("routeco", "Route Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("routeco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.route@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false, deliversHome: true);
        (Guid paid, List<OperationsParcel> paidParcels, string paidBundle) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, home: true);
        (Guid refused, List<OperationsParcel> refusedParcels, string refusedBundle) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, home: true);

        foreach ((string bundle, OperationsParcel parcel) in new[] { (paidBundle, paidParcels[0]), (refusedBundle, refusedParcels[0]) })
        {
            string dispatchPath = await SentAsync(owner, origin, destination, bundle);
            string arrival = "/staff/arrivals/" + dispatchPath[^36..];
            (HttpResponseMessage _, string arrivalPage) = await owner.GetAsync(arrival + "?warehouse=" + destination);
            await owner.PostAsync(arrival + "/scan", arrivalPage, ("warehouse", destination.ToString()), ("code", parcel.Number!));
        }

        (HttpResponseMessage _, string pickupSettings) = await owner.GetAsync("/staff/settings/pickup");
        await owner.PostAsync("/staff/settings/pickup", pickupSettings, ("proofs", "Id"), ("charges", "true"), ("freeDays", "7"));
        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/delivery");
        Assert.Equal("/staff/settings/delivery?done=1", (await owner.PostAsync("/staff/settings/delivery", settingsPage, ("recording", "Sheet"), ("cash", "true"), ("tries", "1"),
            ("afterFailed", "ReturnToOrigin"), ("proofs", "Signature"), ("proofs", "Id"))).Response.Headers.Location?.OriginalString);

        // Duties billed at the delivery desk: collected at the door.
        string desk = "/staff/delivery?warehouse=" + destination;
        (HttpResponseMessage _, string deskPage) = await owner.GetAsync(desk);
        Assert.Equal(desk + "&done=billed", (await owner.PostAsync("/staff/delivery/bill", deskPage, ("warehouse", destination.ToString()), ("shipment", paid.ToString()), ("duties", "10"),
            ("key", Key()))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string billedDesk) = await owner.GetAsync(desk);
        Assert.Contains("Collect 10.00", WebUtility.HtmlDecode(billedDesk), StringComparison.Ordinal);
        string today = Regex.Match(billedDesk, "name=\"date\"[^>]*value=\"(?<day>[0-9-]{10})\"").Groups["day"].Value;
        string route = Regex.Match((await owner.PostAsync("/staff/delivery", billedDesk, ("warehouse", destination.ToString()), ("key", Key()), ("date", today), ("driverName", "Paul Hired"),
            ("shipments", paid.ToString()), ("shipments", refused.ToString()))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/delivery/routes/[0-9a-f-]{36}").Value;
        Assert.NotEmpty(route);
        (HttpResponseMessage _, string planned) = await owner.GetAsync(route);
        Assert.Equal(route + "?done=started", (await owner.PostAsync(route + "/start", planned)).Response.Headers.Location?.OriginalString);

        // From the sheet: no signature asked; exactly what is owed.
        (HttpResponseMessage _, string outPage) = await owner.GetAsync(route);
        Assert.DoesNotContain("data-signature-pad=\"on\"", outPage, StringComparison.Ordinal);
        List<string> stops = Regex.Matches(outPage, route + "/stops/(?<id>[0-9a-f-]{36})\"").Select(match => match.Groups["id"].Value).Distinct().ToList();
        (string, string)[] door = { ("outcome", "delivered"), ("receiver", "Jean Baptiste"), ("idKind", "NationalId"), ("idLast", "9z9z") };
        Assert.Contains("exactly what is owed", WebUtility.HtmlDecode((await owner.PostAsync(route + "/stops/" + stops[0], outPage, door.Append(("cash", "5")).ToArray())).Html),
            StringComparison.Ordinal);
        Assert.StartsWith(route + "?done=recorded", (await owner.PostAsync(route + "/stops/" + stops[0], outPage, door.Append(("cash", "10.00")).ToArray())).Response.Headers.Location
            ?.OriginalString, StringComparison.Ordinal);
        Assert.StartsWith(route + "?done=recorded", (await owner.PostAsync(route + "/stops/" + stops[1], outPage, ("outcome", "failed"), ("failure", "refused"))).Response.Headers.Location
            ?.OriginalString, StringComparison.Ordinal);

        // The last try: it goes back; listed to return.
        OperationsParcel back = await ParcelRowAsync(tenant, refusedParcels[0].Id);
        Assert.True(back.Flags.HasFlag(OperationsParcelFlags.ReturnPending));
        (HttpResponseMessage _, string returnsPage) = await owner.GetAsync(desk);
        Assert.Contains("/staff/delivery/returns/" + refusedParcels[0].Id, returnsPage, StringComparison.Ordinal);

        // Settled once the cash is paid in at the cashier; a difference needs a note.
        (HttpResponseMessage _, string backPage) = await owner.GetAsync(route);
        Assert.Contains("still unpaid", WebUtility.HtmlDecode((await owner.PostAsync(route + "/settle", backPage, ("handedIn", "10.00"))).Html), StringComparison.Ordinal);
        Vixly.Operations.Domain.Billing.OperationsInvoice duties;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            duties = await context.Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == paid && item.Kind == Vixly.Operations.Domain.Billing.OperationsInvoiceKind.Destination);
            Vixly.Operations.Domain.Delivery.OperationsDeliveryStop stop = await context.DeliveryStops.AsNoTracking().SingleAsync(item => item.ShipmentId == paid);
            Assert.Equal((10m, true, (string?)null, "9Z9Z"), (stop.CashCollected, stop.FromSheet, stop.SignatureKey, stop.IdLast));
        }

        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", destination.ToString()), ("float", "20"));
        (HttpResponseMessage _, string payPage) = await owner.GetAsync("/staff/cashier/invoices/" + duties.Id);
        await owner.PostAsync("/staff/cashier/invoices/" + duties.Id + "/pay", payPage, ("key", Key()), ("method_1", "Cash"), ("amount_1", "10.00"));
        (HttpResponseMessage _, string paidIn) = await owner.GetAsync(route);
        Assert.Contains("exactly what is owed", WebUtility.HtmlDecode((await owner.PostAsync(route + "/settle", paidIn, ("handedIn", "9.00"))).Html), StringComparison.Ordinal);
        Assert.Equal(route + "?done=settled", (await owner.PostAsync(route + "/settle", paidIn, ("handedIn", "9.00"), ("note", "1.00 short"))).Response.Headers.Location?.OriginalString);

        // The parcel leaves for its sender.
        Assert.Equal(desk + "&done=returned", (await owner.PostAsync("/staff/delivery/returns/" + refusedParcels[0].Id, returnsPage, ("warehouse", destination.ToString()),
            ("note", "Back on the next truck"))).Response.Headers.Location?.OriginalString);
        OperationsParcel returned = await ParcelRowAsync(tenant, refusedParcels[0].Id);
        Assert.Equal(OperationsMilestone.ReturnedToSender, returned.Milestone);
        Assert.False(returned.Flags.HasFlag(OperationsParcelFlags.ReturnPending));
        Assert.Equal(OperationsMilestone.Delivered, (await ParcelRowAsync(tenant, paidParcels[0].Id)).Milestone);
    }

    // Freight collect (owner, 2026-10-21): offered only when the company allows it; the shipment moves unpaid, its invoice says so; the counter at the destination hands it over
    // only once paid there. A prepaid shipment still waits at the origin until paid.
    [SqlServerFact]
    public async Task FreightCollect_MovesUnpaid_AndIsHandedOverOncePaidAtTheDestination()
    {
        Guid tenant = NewTenant("collectco", "Collect Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("collectco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.collect@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false);

        // Not offered: refused.
        string customerPath = "/staff/counter/customers/" + ana;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        Assert.DoesNotContain("name=\"collect\"", customerPage, StringComparison.Ordinal);
        Assert.Contains("Paying at the destination is not offered", WebUtility.HtmlDecode((await owner.PostAsync(customerPath + "/shipments", customerPage,
            ("key", FormKey(customerPage, customerPath + "/shipments")), ("origin", origin.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("collect", "true"),
            ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"), ("recipientPhone", "+50937000000"))).Html), StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Settings.OperationsTenantSettings settings = await context.TenantSettings.SingleOrDefaultAsync()
                ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(tenant, DateTimeOffset.UtcNow);
            settings.ChangeWork(settings.WeightUnit, settings.DimensionUnit, true, settings.AllowCredit, settings.DeliveryModes, DateTimeOffset.UtcNow);

            if (context.Entry(settings).State == EntityState.Detached)
            {
                context.Add(settings);
            }

            await context.SaveChangesAsync();
        }

        Assert.Contains("name=\"collect\"", (await owner.GetAsync(customerPath)).Html, StringComparison.Ordinal);
        (Guid shipment, List<OperationsParcel> parcels, string bundle) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, collect: true);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await context.Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == shipment);
            Assert.True(invoice.PayAtDestination);
            Assert.Equal(Vixly.Operations.Domain.Billing.OperationsPaymentState.Unpaid, invoice.PaymentState);
            Vixly.Operations.Domain.Shipments.OperationsShipment collected = await context.Shipments.AsNoTracking().SingleAsync(item => item.Id == shipment);
            Assert.True(collected.FreightCollect);

            // Owner, 2026-10-28: collect counts as settled here: the shipment has its tracking number although nothing is paid yet.
            Assert.NotNull(Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Read(collected.TrackingNumber));
        }

        // A prepaid shipment not paid stays at the origin.
        (Guid _, List<OperationsParcel> prepaidParcels, string _) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, pay: false);
        Assert.Null((await ParcelRowAsync(tenant, prepaidParcels[0].Id)).BundleId);
        Assert.NotNull((await ParcelRowAsync(tenant, parcels[0].Id)).BundleId);

        // Sent and ready at the destination: the counter hands it over only once paid there.
        string dispatchPath = await SentAsync(owner, origin, destination, bundle);
        string arrival = "/staff/arrivals/" + dispatchPath[^36..];
        (HttpResponseMessage _, string arrivalPage) = await owner.GetAsync(arrival + "?warehouse=" + destination);
        await owner.PostAsync(arrival + "/scan", arrivalPage, ("warehouse", destination.ToString()), ("code", parcels[0].Number!));
        Assert.Equal(OperationsMilestone.ReadyForPickup, (await ParcelRowAsync(tenant, parcels[0].Id)).Milestone);
        string path = "/staff/pickup/" + shipment;
        (HttpResponseMessage _, string page) = await owner.GetAsync(path + "?warehouse=" + destination);
        Assert.Contains("Every invoice of the shipment is paid first", WebUtility.HtmlDecode((await owner.PostAsync(path + "/release", page, ("warehouse", destination.ToString()),
            ("collector", "Recipient"), ("idKind", "Passport"), ("idLast", "A123"), ("signature", "data:image/png;base64," + Convert.ToBase64String(Png())), ("key", Key()))).Html),
            StringComparison.Ordinal);

        // Owner, 2026-11-05: paid at the destination, by its cashier, into a drawer there. A drawer at the origin does not take it.
        Vixly.Operations.Domain.Billing.OperationsInvoice owed;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            owed = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == shipment);
        }

        string amount = owed.Owed.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        string invoicePath = "/staff/cashier/invoices/" + owed.Id;
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", origin.ToString()), ("float", "100"));
        (HttpResponseMessage _, string atOrigin) = await owner.GetAsync(invoicePath);
        Assert.Contains("Open your cash drawer at this warehouse", WebUtility.HtmlDecode((await owner.PostAsync(invoicePath + "/pay", atOrigin, ("key", Key()), ("method_1", "Cash"),
            ("amount_1", amount))).Html), StringComparison.Ordinal);

        // A cashier who works only at the destination finds it by its number, opens it, and takes the cash into a drawer there.
        (HttpResponseMessage _, string roleForm) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", roleForm, ("name", "Destination cashier"), ("permissions", "ops.payments.take"), ("permissions", "ops.shipments.view"));
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string cashierRole = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Destination cashier</option>").Groups["id"].Value;
        await owner.PostAsync("/staff/people/invite", people, ("fullName", "Marie Caissiere"), ("email", "marie@collectco.example"), ("language", "fr"), ("roleId", cashierRole),
            ("scope", "warehouse:" + destination));
        string link = _host.Mailer.Invitations.Last().Link;
        using CookieClient cashier = _host.Browser("collectco.techcrafters.ltd");
        await cashier.AcceptInvitationAsync(link, Password);
        await EnrolAsync(cashier);

        (HttpResponseMessage _, string found) = await cashier.GetAsync("/staff/cashier?find=" + owed.Number);
        Assert.Contains(invoicePath, found, StringComparison.Ordinal);
        (HttpResponseMessage _, string cashierDrawers) = await cashier.GetAsync("/staff/cashier/drawers");
        await cashier.PostAsync("/staff/cashier/drawers/open", cashierDrawers, ("warehouse", destination.ToString()), ("float", "50"));
        (HttpResponseMessage opened, string atDestination) = await cashier.GetAsync(invoicePath);
        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);
        (HttpResponseMessage paid, string _) = await cashier.PostAsync(invoicePath + "/pay", atDestination, ("key", Key()), ("method_1", "Cash"), ("amount_1", amount));
        Assert.Equal(HttpStatusCode.Redirect, paid.StatusCode);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsPayment payment = await context.Payments.AsNoTracking().SingleAsync(item => item.InvoiceId == owed.Id);
            Assert.Equal(destination, payment.WarehouseId);
            Assert.Equal(destination, (await context.CashDrawers.AsNoTracking().SingleAsync(item => item.Id == payment.DrawerId)).WarehouseId);
            Vixly.Operations.Domain.Billing.OperationsInvoice settled = await context.Invoices.AsNoTracking().SingleAsync(item => item.Id == owed.Id);
            Assert.Equal(Vixly.Operations.Domain.Billing.OperationsPaymentState.Paid, settled.PaymentState);
            Assert.Equal(origin, settled.WarehouseId);
        }

        // The shipment opens for the destination's staff too (owner, 2026-11-05: a 404 from the customer page).
        Assert.Equal(HttpStatusCode.OK, (await cashier.GetAsync("/staff/shipments/" + shipment)).Response.StatusCode);
    }

    // Owner, 2026-11-01: items classified on the parcel page from the catalogue (loaded once with the starter list); the worklist; switched on, the rule stops
    // bundling a new parcel until its items have a customs code and an origin, while a parcel received before the rule goes in.
    [SqlServerFact]
    public async Task Items_ClassifiedFromTheCatalogue_AndRequiredBeforeBundling_ForNewParcelsOnly()
    {
        Guid tenant = NewTenant("itemco", "Item Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("itemco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.items@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false);
        (Guid _, List<OperationsParcel> old, string _) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, bundle: false);

        // The catalogue: the starter list the first time, never again once the company removed an item.
        (HttpResponseMessage _, string catalogue) = await owner.GetAsync("/staff/settings/items");
        Assert.Contains("Shoes, leather upper", catalogue, StringComparison.Ordinal);
        List<Vixly.Operations.Domain.Items.OperationsItemCatalogueEntry> entries = await CatalogueAsync(tenant);
        Assert.True(entries.Count >= 100);
        Vixly.Operations.Domain.Items.OperationsItemCatalogueEntry sandals = entries.Single(entry => entry.Description == "Sandals, rubber or plastic");
        Assert.Equal("/staff/settings/items?done=1", (await owner.PostAsync("/staff/settings/items/" + sandals.Id + "/remove", catalogue)).Response.Headers.Location?.OriginalString);
        await owner.GetAsync("/staff/settings/items");
        Assert.Equal(entries.Count - 1, (await CatalogueAsync(tenant)).Count);

        // Switched on: from now, items need a customs code and an origin before bundling.
        Assert.Equal("/staff/settings/items?done=1", (await owner.PostAsync("/staff/settings/items/rule", catalogue, ("required", "true"))).Response.Headers.Location?.OriginalString);
        Assert.Contains("Required since", (await owner.GetAsync("/staff/settings/items")).Html, StringComparison.Ordinal);
        (Guid _, List<OperationsParcel> fresh, string _) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, bundle: false);

        // "Shoes" at the counter: matched to the catalogue (code suggested), the origin still to read on the item.
        (HttpResponseMessage _, string review) = await owner.GetAsync("/staff/items");
        Assert.Contains(fresh[0].Number!, review, StringComparison.Ordinal);
        (HttpResponseMessage _, string parcelPage) = await owner.GetAsync("/staff/parcels/" + fresh[0].Id);
        Assert.Contains("6404.19", parcelPage, StringComparison.Ordinal);
        string itemId = Regex.Match(parcelPage, "name=\"item_id\" value=\"(?<id>[0-9a-f-]{36})\"").Groups["id"].Value;
        Assert.NotEmpty(itemId);

        // Bundling: the new parcel stops, naming its item; the parcel received before the rule goes in.
        (HttpResponseMessage _, string deskPage) = await owner.GetAsync("/staff/bundles");
        string bundlePath = Regex.Match((await owner.PostAsync("/staff/bundles", deskPage, ("key", Key()), ("warehouse", origin.ToString()), ("destination", "w:" + destination.ToString("N")),
            ("service", "air_standard"), ("basis", "Free"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/bundles/[0-9a-f-]{36}").Value;
        (HttpResponseMessage _, string fill) = await owner.GetAsync(bundlePath + "/fill");
        Assert.Contains("needs its customs code and country of origin", WebUtility.HtmlDecode((await owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()),
            ("code", fresh[0].Number!))).Html), StringComparison.Ordinal);
        Assert.Null((await ParcelRowAsync(tenant, fresh[0].Id)).BundleId);
        await owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()), ("code", old[0].Number!));
        Assert.NotNull((await ParcelRowAsync(tenant, old[0].Id)).BundleId);

        // Classified on the parcel page: a wrong code is refused, then the origin read on the item completes it.
        Assert.Contains("6 to 10 digits", WebUtility.HtmlDecode((await owner.PostAsync("/staff/parcels/" + fresh[0].Id + "/items", parcelPage, ("item_id", itemId),
            ("description", "Shoes, textile upper"), ("code", "64"), ("origin", "cn"), ("unit", "Pairs"))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/parcels/" + fresh[0].Id + "?done=items#items", (await owner.PostAsync("/staff/parcels/" + fresh[0].Id + "/items", parcelPage, ("item_id", itemId),
            ("description", "Shoes, textile upper"), ("code", ""), ("origin", "cn"), ("unit", "Pairs"))).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Items.OperationsParcelItem item = await context.ParcelItems.AsNoTracking().SingleAsync(row => row.ParcelId == fresh[0].Id);
            Assert.Equal("Shoes", item.Words);
            Assert.Equal("640419", item.HsCode);
            Assert.Equal("CN", item.OriginCountryCode);
            Assert.Equal(Vixly.Operations.Domain.Items.OperationsItemUnit.Pairs, item.Unit);
        }

        Assert.DoesNotContain(fresh[0].Number!, (await owner.GetAsync("/staff/items")).Html, StringComparison.Ordinal);
        await owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()), ("code", fresh[0].Number!));
        Assert.NotNull((await ParcelRowAsync(tenant, fresh[0].Id)).BundleId);
    }

    private async Task<List<Vixly.Operations.Domain.Items.OperationsItemCatalogueEntry>> CatalogueAsync(Guid tenant)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().ItemCatalogue.AsNoTracking().ToListAsync();
    }

    // The bundle's list (owner, 2026-10-21): built from the computer, confirmed by scans; entered, scanned and missing; a parcel off the list refused; no closing while
    // something is missing; what is on a list is not ready for another bundle; scan-only bundles keep working.
    [SqlServerFact]
    public async Task BundleList_BuiltAtTheDesk_ConfirmedByScans_ClosesOnlyWhenNothingIsMissing()
    {
        Guid tenant = NewTenant("listco", "List Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("listco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.list@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false);
        (Guid _, List<OperationsParcel> listed, string _) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 2, bundle: false);
        (Guid _, List<OperationsParcel> other, string _) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, bundle: false);

        (HttpResponseMessage _, string deskPage) = await owner.GetAsync("/staff/bundles");
        string bundlePath = Regex.Match((await owner.PostAsync("/staff/bundles", deskPage, ("key", Key()), ("warehouse", origin.ToString()), ("destination", "w:" + destination.ToString("N")),
            ("service", "air_standard"), ("basis", "Free"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/bundles/[0-9a-f-]{36}").Value;
        (HttpResponseMessage _, string page) = await owner.GetAsync(bundlePath);
        Assert.Contains(listed[0].Id.ToString(), page, StringComparison.Ordinal);
        Assert.Contains("Choose at least one", WebUtility.HtmlDecode((await owner.PostAsync(bundlePath + "/list", page)).Html), StringComparison.Ordinal);
        Assert.Equal(bundlePath + "?done=listed", (await owner.PostAsync(bundlePath + "/list", page, ("items", listed[0].Id.ToString()), ("items", listed[1].Id.ToString())))
            .Response.Headers.Location?.OriginalString);
        string html = WebUtility.HtmlDecode((await owner.GetAsync(bundlePath)).Html);
        Assert.Contains("Entered: 2", html, StringComparison.Ordinal);
        Assert.Contains("Missing: 2", html, StringComparison.Ordinal);

        // At the station: off the list refused; on it confirmed; closing waits for the last one.
        (HttpResponseMessage _, string fill) = await owner.GetAsync(bundlePath + "/fill");
        Assert.Contains("not on it", WebUtility.HtmlDecode((await owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()), ("code", other[0].Number!))).Html), StringComparison.Ordinal);
        await owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()), ("code", listed[0].Number!));
        (HttpResponseMessage _, string half) = await owner.GetAsync(bundlePath);
        Assert.Contains("Scanned: 1", WebUtility.HtmlDecode(half), StringComparison.Ordinal);
        Assert.Contains("scan it, or take it off the list", WebUtility.HtmlDecode((await owner.PostAsync(bundlePath + "/close", half, ("weight", "9"), ("length", "40"), ("width", "30"),
            ("height", "20"))).Html), StringComparison.Ordinal);

        // Another bundle: a listed parcel is not ready for it and goes nowhere else; an unlisted one still goes in by scan alone.
        (HttpResponseMessage _, string desk2) = await owner.GetAsync("/staff/bundles");
        string second = Regex.Match((await owner.PostAsync("/staff/bundles", desk2, ("key", Key()), ("warehouse", origin.ToString()), ("destination", "w:" + destination.ToString("N")),
            ("service", "air_standard"), ("basis", "Free"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/bundles/[0-9a-f-]{36}").Value;
        (HttpResponseMessage _, string secondPage) = await owner.GetAsync(second);
        Assert.DoesNotContain(listed[1].Id.ToString(), secondPage, StringComparison.Ordinal);
        (HttpResponseMessage _, string fill2) = await owner.GetAsync(second + "/fill");
        Assert.Contains("another bundle", WebUtility.HtmlDecode((await owner.PostAsync(second + "/scan", fill2, ("key", Key()), ("code", listed[1].Number!))).Html), StringComparison.Ordinal);
        await owner.PostAsync(second + "/scan", fill2, ("key", Key()), ("code", other[0].Number!));
        Assert.NotNull((await ParcelRowAsync(tenant, other[0].Id)).BundleId);

        // The last one scanned: closed.
        await owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()), ("code", listed[1].Number!));
        (HttpResponseMessage _, string full) = await owner.GetAsync(bundlePath);
        Assert.Contains("Missing: 0", WebUtility.HtmlDecode(full), StringComparison.Ordinal);
        Assert.Equal(bundlePath + "?done=closed", (await owner.PostAsync(bundlePath + "/close", full, ("weight", "9"), ("length", "40"), ("width", "30"), ("height", "20")))
            .Response.Headers.Location?.OriginalString);
    }

    // A destination in Haiti that clears customs or not, and with a hub that serves it when asked.
    private async Task<(Guid Destination, Guid Hub)> DestinationsAsync(Guid tenant, bool clearsCustoms, bool withHub, bool deliversHome = false, bool partner = false)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
        OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("PAP", "Port-au-Prince",
            OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), "HT", OperationsBranchLegal.None, now);
        OperationsWarehouse pickup = OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("PAP1", "Capois",
            OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.PickupPoint, false, now);
        OperationsWarehouse? hub = withHub
            ? OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails("HUB", "Airport hub",
                OperationsPostalAddress.Create("1 Route de l'Aeroport", null, "Port-au-Prince", null, null, "HT"), null, null, null, true), OperationsWarehouseRoles.DispatchHub, false, now)
            : null;
        pickup.ChangeDestination(partner
            ? new OperationsDestinationTerms(deliversHome, hub?.Id, OperationsDestinationOperator.Partner, "Capois Partners", null, null, null) { ClearsCustoms = clearsCustoms }
            : new OperationsDestinationTerms(deliversHome, hub?.Id, OperationsDestinationOperator.Company, null, null, null, null) { ClearsCustoms = clearsCustoms }, now);

        // Slice 7 step 3: the company delivers to homes too.
        if (deliversHome)
        {
            Vixly.Operations.Domain.Settings.OperationsTenantSettings settings = await context.TenantSettings.SingleOrDefaultAsync()
                ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(tenant, now);
            settings.ChangeWork(settings.WeightUnit, settings.DimensionUnit, settings.AllowCollect, settings.AllowCredit,
                Vixly.Operations.Domain.Settings.OperationsDeliveryModes.Pickup | Vixly.Operations.Domain.Settings.OperationsDeliveryModes.HomeDelivery, now);

            if (context.Entry(settings).State == EntityState.Detached)
            {
                context.Add(settings);
            }
        }
        Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup air = Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup.Create(tenant, "air_standard", now);
        air.Change(true, null, 1, 5, 5000m, true, now);
        context.AddRange(haiti, pickup, air);

        if (hub is not null)
        {
            context.Add(hub);
        }

        context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
            new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
        await context.SaveChangesAsync();
        return (pickup.Id, hub?.Id ?? Guid.Empty);
    }

    // A paid pickup shipment with its parcels in one closed bundle for the destination.
    private async Task<(Guid Shipment, List<OperationsParcel> Parcels, string BundleNumber)> BundledShipmentAsync(Guid tenant, CookieClient owner, Guid customer, Guid origin, Guid destination,
        int count, bool home = false, bool collect = false, bool pay = true, bool bundle = true)
    {
        string customerPath = "/staff/counter/customers/" + customer;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (string, string)[] where = home
            ? new[] { ("delivery", "home"), ("line1", "5 Rue Pavée"), ("city", "Port-au-Prince"), ("country", "HT") }
            : new[] { ("delivery", "pickup") };
        where = collect ? where.Append(("collect", "true")).ToArray() : where;
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, new[] { ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", origin.ToString()), ("destination", destination.ToString()) }.Concat(where).Concat(new[] { ("service", "air_standard"),
            ("parcelCount", count.ToString(System.Globalization.CultureInfo.InvariantCulture)), ("recipient", "Jean Baptiste"), ("recipientPhone", "+50937000000") }).ToArray());
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;

        for (int index = 0; index < count; index++)
        {
            (HttpResponseMessage _, string shipmentPage) = await owner.GetAsync(shipmentPath);
            await owner.PostAsync(shipmentPath + "/parcels", shipmentPage, ("key", FormKey(shipmentPage, shipmentPath + "/parcels")), ("weight", "4"), ("length", "30"), ("width", "20"),
                ("height", "10"), ("contents", "Shoes"), ("value", "60"));
        }

        Guid shipment = Guid.Parse(shipmentPath[^36..]);
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", origin.ToString()), ("float", "100"));
        List<OperationsParcel> parcels;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await context.Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == shipment);

            // Freight collect travels unpaid (owner, 2026-10-21); an unpaid prepaid one waits at the origin.
            if (pay && !collect)
            {
                (HttpResponseMessage _, string payPage) = await owner.GetAsync("/staff/cashier/invoices/" + invoice.Id);
                await owner.PostAsync("/staff/cashier/invoices/" + invoice.Id + "/pay", payPage, ("key", Key()), ("method_1", "Cash"),
                    ("amount_1", invoice.Total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));
            }

            parcels = await context.Parcels.AsNoTracking().Where(item => item.ShipmentId == shipment).OrderBy(item => item.Number).ToListAsync();
        }

        Assert.Equal(count, parcels.Count);

        if (!bundle)
        {
            return (shipment, parcels, string.Empty);
        }

        (HttpResponseMessage _, string deskPage) = await owner.GetAsync("/staff/bundles");
        string bundlePath = Regex.Match((await owner.PostAsync("/staff/bundles", deskPage, ("key", Key()), ("warehouse", origin.ToString()), ("destination", "w:" + destination.ToString("N")),
            ("service", "air_standard"), ("basis", "Free"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/bundles/[0-9a-f-]{36}").Value;
        string bundleNumber = Regex.Match((await owner.GetAsync(bundlePath)).Html, "Bundle (?<number>BD[0-9]+)").Groups["number"].Value;
        (HttpResponseMessage _, string fill) = await owner.GetAsync(bundlePath + "/fill");

        foreach (OperationsParcel parcel in parcels)
        {
            await owner.PostAsync(bundlePath + "/scan", fill, ("key", Key()), ("code", parcel.Number!));
        }

        (HttpResponseMessage _, string closePage) = await owner.GetAsync(bundlePath);
        await owner.PostAsync(bundlePath + "/close", closePage, ("weight", "9"), ("length", "40"), ("width", "30"), ("height", "20"));
        return (shipment, parcels, bundleNumber);
    }

    // Owner, 2026-11-05 (H-1 to H-15): a hub bundle for the Les Cayes area refuses a Gonaïves parcel naming its hub, takes a closed Miragoâne bundle and loose parcels;
    // at Les Cayes it opens, its Les Cayes parcel becomes ready, the Jérémie parcel and the Miragoâne bundle wait on To forward; both go on and arrive, each event once.
    [SqlServerFact]
    public async Task HubBundles_RefuseAnotherHubsTown_CarrySmallBundles_AndForwardFromTheHub()
    {
        Guid tenant = NewTenant("hubarea", "Hub Area Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("hubarea");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.area@example.com");
        (Guid cayes, Guid miragoane, Guid jeremie, Guid gonaives) = await HubAreasAsync(tenant);
        (Guid _, List<OperationsParcel> forCayes, string _) = await BundledShipmentAsync(tenant, owner, ana, origin, cayes, 1, bundle: false);
        (Guid _, List<OperationsParcel> forJeremie, string _) = await BundledShipmentAsync(tenant, owner, ana, origin, jeremie, 1, bundle: false);
        (Guid _, List<OperationsParcel> forGonaives, string _) = await BundledShipmentAsync(tenant, owner, ana, origin, gonaives, 1, bundle: false);
        (Guid _, List<OperationsParcel> forMiragoane, string smallNumber) = await BundledShipmentAsync(tenant, owner, ana, origin, miragoane, 1);

        // The hub's area is offered next to the warehouses; the hub bundle names it.
        (HttpResponseMessage _, string deskPage) = await owner.GetAsync("/staff/bundles");
        Assert.Contains("h:" + cayes.ToString("N"), deskPage, StringComparison.Ordinal);
        string hubPath = Regex.Match((await owner.PostAsync("/staff/bundles", deskPage, ("key", Key()), ("warehouse", origin.ToString()), ("destination", "h:" + cayes.ToString("N")),
            ("service", "air_standard"), ("basis", "Free"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/bundles/[0-9a-f-]{36}").Value;
        Assert.NotEmpty(hubPath);
        string hubHtml = WebUtility.HtmlDecode((await owner.GetAsync(hubPath)).Html);
        string hubNumber = Regex.Match(hubHtml, "Bundle (?<number>BD[0-9]+)").Groups["number"].Value;
        Assert.Contains("CAY · Les Cayes area", hubHtml, StringComparison.Ordinal);
        Assert.Contains("Its area: CAY · Les Cayes, JER · Jérémie, MIR · Miragoâne.", hubHtml, StringComparison.Ordinal);

        // Gonaïves is served through Cap-Haïtien: refused, naming both; the area's parcels and the closed Miragoâne bundle go in.
        (HttpResponseMessage _, string fill) = await owner.GetAsync(hubPath + "/fill");
        Assert.Contains("Refused: this goes to Gonaïves, served through Cap-Haïtien. It does not belong in this bundle.",
            WebUtility.HtmlDecode((await owner.PostAsync(hubPath + "/scan", fill, ("key", Key()), ("code", forGonaives[0].Number!))).Html), StringComparison.Ordinal);
        Assert.StartsWith(hubPath + "/fill?note=added", (await owner.PostAsync(hubPath + "/scan", fill, ("key", Key()), ("code", forJeremie[0].Number!))).Response.Headers.Location?.OriginalString,
            StringComparison.Ordinal);
        Assert.StartsWith(hubPath + "/fill?note=added", (await owner.PostAsync(hubPath + "/scan", fill, ("key", Key()), ("code", forCayes[0].Number!))).Response.Headers.Location?.OriginalString,
            StringComparison.Ordinal);
        Assert.Equal(hubPath + "/fill?note=added", (await owner.PostAsync(hubPath + "/scan", fill, ("key", Key()), ("code", smallNumber))).Response.Headers.Location?.OriginalString);
        Assert.Equal(hubPath + "/fill?note=repeat", (await owner.PostAsync(hubPath + "/scan", fill, ("key", Key()), ("code", smallNumber))).Response.Headers.Location?.OriginalString);
        Assert.Contains(smallNumber, (await owner.GetAsync(hubPath + "/fill")).Html, StringComparison.Ordinal);

        // A small bundle rides inside: never on a dispatch of its own.
        (HttpResponseMessage _, string dispatchDesk) = await owner.GetAsync("/staff/dispatches");
        string straight = Regex.Match((await owner.PostAsync("/staff/dispatches", dispatchDesk, ("key", Key()), ("warehouse", origin.ToString()), ("destination", "w:" + miragoane.ToString("N")),
            ("service", "air_standard"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/dispatches/[0-9a-f-]{36}").Value;
        (HttpResponseMessage _, string straightPage) = await owner.GetAsync(straight);
        Assert.Contains("This bundle travels inside a hub bundle: take it out of the hub bundle first.",
            WebUtility.HtmlDecode((await owner.PostAsync(straight + "/bundles", straightPage, ("number", smallNumber))).Html), StringComparison.Ordinal);

        (HttpResponseMessage _, string closePage) = await owner.GetAsync(hubPath);
        await owner.PostAsync(hubPath + "/close", closePage, ("weight", "20"), ("length", "60"), ("width", "40"), ("height", "40"));
        string first = await SentAsync(owner, origin, cayes, hubNumber);
        Guid firstId = Guid.Parse(first[^36..]);

        // At the hub: the hub bundle opens as it is scanned; what is inside is sorted.
        string atHub = "/staff/arrivals/" + firstId;
        (HttpResponseMessage _, string hubArrival) = await owner.GetAsync(atHub + "?warehouse=" + cayes);
        Assert.Contains(smallNumber, hubArrival, StringComparison.Ordinal);
        async Task<string?> ScanAsync(string path, string page, Guid at, string code) =>
            (await owner.PostAsync(path + "/scan", page, ("warehouse", at.ToString()), ("code", code))).Response.Headers.Location?.OriginalString;
        Assert.StartsWith(atHub + "?warehouse=" + cayes + "&done=bundle&", await ScanAsync(atHub, hubArrival, cayes, hubNumber), StringComparison.Ordinal);
        Assert.StartsWith(atHub + "?warehouse=" + cayes + "&done=parcel_forward&", await ScanAsync(atHub, hubArrival, cayes, forJeremie[0].Number!), StringComparison.Ordinal);
        Assert.StartsWith(atHub + "?warehouse=" + cayes + "&done=parcel_ready&", await ScanAsync(atHub, hubArrival, cayes, forCayes[0].Number!), StringComparison.Ordinal);
        Assert.StartsWith(atHub + "?warehouse=" + cayes + "&done=small_bundle&", await ScanAsync(atHub, hubArrival, cayes, smallNumber), StringComparison.Ordinal);
        Assert.StartsWith(atHub + "?warehouse=" + cayes + "&done=parcel_again&", await ScanAsync(atHub, hubArrival, cayes, forJeremie[0].Number!), StringComparison.Ordinal);
        Assert.Equal(atHub + "?warehouse=" + cayes + "&done=finished", (await owner.PostAsync(atHub + "/finish", hubArrival, ("warehouse", cayes.ToString()))).Response.Headers.Location
            ?.OriginalString);
        OperationsParcel waiting = await ParcelRowAsync(tenant, forJeremie[0].Id);
        Assert.Equal((cayes, (Guid?)null, OperationsMilestone.ArrivedDestinationCountry, true), (waiting.WarehouseId!.Value, waiting.BundleId, waiting.Milestone!.Value,
            waiting.ForwardUtc is not null));
        Assert.Equal(OperationsMilestone.ReadyForPickup, (await ParcelRowAsync(tenant, forCayes[0].Id)).Milestone);
        Assert.Equal(cayes, (await ParcelRowAsync(tenant, forMiragoane[0].Id)).WarehouseId);

        // To forward: the Jérémie parcel to bundle, the Miragoâne bundle to dispatch.
        string forward = WebUtility.HtmlDecode((await owner.GetAsync("/staff/forward?warehouse=" + cayes)).Html);
        Assert.Contains(forJeremie[0].Number!, forward, StringComparison.Ordinal);
        Assert.Contains(smallNumber, forward, StringComparison.Ordinal);
        Assert.Contains("Plan a dispatch to Miragoâne", forward, StringComparison.Ordinal);
        Assert.Contains("Start a bundle for Jérémie, then scan its parcels into it.", forward, StringComparison.Ordinal);

        // At the hub the Jérémie parcel goes into a bundle for Jérémie (answer 2), then both go on and arrive.
        (HttpResponseMessage _, string hubDesk) = await owner.GetAsync("/staff/bundles");
        string onwardPath = Regex.Match((await owner.PostAsync("/staff/bundles", hubDesk, ("key", Key()), ("warehouse", cayes.ToString()), ("destination", "w:" + jeremie.ToString("N")),
            ("service", "air_standard"), ("basis", "Free"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/bundles/[0-9a-f-]{36}").Value;
        string onwardNumber = Regex.Match((await owner.GetAsync(onwardPath)).Html, "Bundle (?<number>BD[0-9]+)").Groups["number"].Value;
        (HttpResponseMessage _, string onwardFill) = await owner.GetAsync(onwardPath + "/fill");
        Assert.StartsWith(onwardPath + "/fill?note=added", (await owner.PostAsync(onwardPath + "/scan", onwardFill, ("key", Key()), ("code", forJeremie[0].Number!))).Response.Headers.Location
            ?.OriginalString, StringComparison.Ordinal);
        (HttpResponseMessage _, string onwardClose) = await owner.GetAsync(onwardPath);
        await owner.PostAsync(onwardPath + "/close", onwardClose, ("weight", "5"), ("length", "30"), ("width", "20"), ("height", "10"));
        Assert.DoesNotContain(forJeremie[0].Number!, (await owner.GetAsync("/staff/forward?warehouse=" + cayes)).Html, StringComparison.Ordinal);

        foreach ((Guid town, string number, OperationsParcel parcel) in new[] { (jeremie, onwardNumber, forJeremie[0]), (miragoane, smallNumber, forMiragoane[0]) })
        {
            string leg = await SentAsync(owner, cayes, town, number);
            Assert.True((await DispatchRowAsync(tenant, Guid.Parse(leg[^36..]))).Onward);
            string atTown = "/staff/arrivals/" + leg[^36..];
            (HttpResponseMessage _, string townPage) = await owner.GetAsync(atTown + "?warehouse=" + town);
            Assert.StartsWith(atTown + "?warehouse=" + town + "&done=parcel_ready&", await ScanAsync(atTown, townPage, town, parcel.Number!), StringComparison.Ordinal);
            Assert.Equal(atTown + "?warehouse=" + town + "&done=finished", (await owner.PostAsync(atTown + "/finish", townPage, ("warehouse", town.ToString()))).Response.Headers.Location
                ?.OriginalString);
        }

        // Each event once: in transit at the hub, never "arrived at the destination" there; arrived and ready at the town.
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();

        foreach (OperationsParcel parcel in new[] { forJeremie[0], forMiragoane[0] })
        {
            List<string> codes = await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectId == parcel.Id).Select(item => item.Code).ToListAsync();
            Assert.Single(codes, code => code == OperationsTrackingCodes.DepartedOrigin);
            Assert.Single(codes, code => code == OperationsTrackingCodes.ArrivedDestinationCountry);
            Assert.Contains(codes, code => code == OperationsTrackingCodes.InTransit);
            Assert.Single(codes, code => code == OperationsTrackingCodes.ArrivedDestinationWarehouse);
            Assert.Single(codes, code => code == OperationsTrackingCodes.ReadyForPickup);
            Assert.Equal(OperationsMilestone.ReadyForPickup, (await context.Parcels.AsNoTracking().SingleAsync(item => item.Id == parcel.Id)).Milestone);
        }

        Assert.Empty(await context.ArrivalDiscrepancies.AsNoTracking().ToListAsync());
        Assert.Equal(forJeremie[0].Id, (await context.Parcels.AsNoTracking().SingleAsync(item => item.HubBundleId != null)).Id);
    }

    // Owner, 2026-11-05 (C-1 to C-9): a company shipment leaves from the company's own account, made once; it is priced, asked for as company use, approved by
    // someone else company-wide, then moves like a paid one. The account never shows where customers do, and someone without the right never starts one.
    // Owner, 2026-11-08: no button; the company phone typed at the counter opens the account, for those with the right only.
    [SqlServerFact]
    public async Task CompanyShipments_ArePriced_ClearedBySomeoneElse_AndNeverShowAsCustomers()
    {
        Guid tenant = NewTenant("companyco", "Company Co");
        _host.Platform.Accounts[tenant] = _host.Platform.Accounts[tenant] with { CompanyPhone = "+50937009999" };
        (CookieClient owner, string _) = await OwnerWithKeyAsync("companyco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false);
        using CookieClient approver = await PersonAsync(owner, "companyco", "Approver", "approver", "ops.company_shipments.approve");
        using CookieClient clerk = await PersonAsync(owner, "companyco", "Clerk", "clerk", "ops.counter.serve");

        // No button for anyone; the old start is gone.
        (HttpResponseMessage _, string counter) = await owner.GetAsync("/staff/counter");
        Assert.DoesNotContain("/staff/counter/company", counter, StringComparison.Ordinal);
        Assert.NotEqual(HttpStatusCode.Redirect, (await owner.PostAsync("/staff/counter/company", counter)).Response.StatusCode);

        // Without the right, the company phone finds nobody (and makes nothing).
        (HttpResponseMessage clerkFind, string clerkFound) = await clerk.GetAsync("/staff/counter?find=" + Uri.EscapeDataString("3700-9999"));
        Assert.Equal(HttpStatusCode.OK, clerkFind.StatusCode);
        Assert.Contains("No customer has this phone number", WebUtility.HtmlDecode(clerkFound), StringComparison.Ordinal);

        // With it: the company's own account, made the first time from the company profile, the same one after, by the number typed in full or its end.
        string account = (await owner.GetAsync("/staff/counter?find=" + Uri.EscapeDataString("+509 3700 9999"))).Response.Headers.Location?.OriginalString ?? string.Empty;
        Assert.StartsWith("/staff/counter/customers/", account, StringComparison.Ordinal);
        Assert.Equal(account, (await owner.GetAsync("/staff/counter?find=37009999")).Response.Headers.Location?.OriginalString);
        Guid company = Guid.Parse(account[^36..]);
        OperationsCustomer row;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            row = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Customers.AsNoTracking().SingleAsync(item => item.Id == company);
        }

        Assert.True(row.IsCompanyAccount);
        Assert.Null(row.PasswordHash);
        Assert.Equal("+50937009999", row.Phone);

        // The company profile shows another phone: once the page is opened, that number opens the account and the old one no longer does.
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/staff/company")).Response.StatusCode);
        Assert.Equal(account, (await owner.GetAsync("/staff/counter?find=2222-3333")).Response.Headers.Location?.OriginalString);
        Assert.DoesNotContain(account, (await owner.GetAsync("/staff/counter?find=3700-9999")).Html, StringComparison.Ordinal);

        // Never where customers are: not found by its code, not in the list, no customer page; the clerk cannot open it either.
        Assert.DoesNotContain(account, (await owner.GetAsync("/staff/counter?find=" + row.Code)).Html, StringComparison.Ordinal);
        Assert.DoesNotContain(row.Code!, (await owner.GetAsync("/staff/customers")).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/customers/" + company)).Response.StatusCode);
        Assert.DoesNotContain("/shipments\"", (await clerk.GetAsync(account)).Html, StringComparison.Ordinal);

        // Priced at the counter as any shipment; it waits unpaid, with no cashier button, until cleared.
        (Guid shipmentId, List<OperationsParcel> _, string _) = await BundledShipmentAsync(tenant, owner, company, origin, destination, 1, pay: false, bundle: false);
        Assert.True((await ShipmentRowAsync(tenant, shipmentId)).IsCompanyUse);
        string shipmentPath = "/staff/counter/shipments/" + shipmentId;
        (HttpResponseMessage _, string shipmentPage) = await owner.GetAsync(shipmentPath);
        Assert.Contains("Request company use", shipmentPage, StringComparison.Ordinal);
        Assert.DoesNotContain("/staff/cashier/invoices/", shipmentPage, StringComparison.Ordinal);
        Assert.Null((await ShipmentRowAsync(tenant, shipmentId)).TrackingNumber);

        Assert.Equal(shipmentPath + "?done=company_use", (await owner.PostAsync(shipmentPath + "/company-use", shipmentPage, ("key", Key()), ("reason", "Router for the hub")))
            .Response.Headers.Location?.OriginalString);
        Assert.Contains("Company use requested by", WebUtility.HtmlDecode((await owner.GetAsync(shipmentPath)).Html), StringComparison.Ordinal);

        // The one who asked never approves; someone with the company-wide right does.
        (HttpResponseMessage _, string ownList) = await owner.GetAsync("/staff/invoices/credits");
        (HttpResponseMessage _, string toApprove) = await approver.GetAsync("/staff/invoices/credits");
        string decide = Regex.Match(toApprove, "/staff/invoices/credits/[0-9a-f-]{36}/decide").Value;
        Assert.NotEmpty(decide);
        Assert.DoesNotContain(decide, ownList, StringComparison.Ordinal);
        Assert.Contains("Someone else approves it: you made this company shipment.", WebUtility.HtmlDecode((await owner.PostAsync(decide, ownList, ("approve", "true"), ("back", "credits"))).Html),
            StringComparison.Ordinal);
        Assert.Contains("Company use", toApprove, StringComparison.Ordinal);
        Assert.Contains("Router for the hub", toApprove, StringComparison.Ordinal);
        Assert.Equal("/staff/invoices/credits?done=approved", (await approver.PostAsync(decide, toApprove, ("approve", "true"), ("back", "credits"))).Response.Headers.Location
            ?.OriginalString);

        // Cleared: it moves like a paid shipment and gets its tracking number; nothing is owed.
        Assert.NotNull((await ShipmentRowAsync(tenant, shipmentId)).TrackingNumber);
        Assert.Contains("Cleared as company use, approved by Approver Person.", WebUtility.HtmlDecode((await owner.GetAsync(shipmentPath)).Html), StringComparison.Ordinal);

        await using AsyncServiceScope check = _host.Services.CreateAsyncScope();
        check.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = check.ServiceProvider.GetRequiredService<OperationsDbContext>();
        Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await context.Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == shipmentId);
        Assert.Equal((Vixly.Operations.Domain.Billing.OperationsPaymentState.Paid, 0m), (invoice.PaymentState, invoice.Owed));
        Assert.True(invoice.Total > 0m);
    }

    // Owner, 2026-11-26: Settings → Terms and privacy → Acceptances lists who accepted which version, when, how, from which address and browser; it filters by version,
    // searches by customer and exports what it shows as CSV (in the activity history). A proof kept from the counter opens from there; the counter records nothing any more.
    [SqlServerFact]
    public async Task CustomerTerms_Acceptances_AreListedFilteredAndExported_InOnePlace()
    {
        Guid tenant = NewTenant("termslist", "Terms List");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("termslist");
        using CookieClient _owner = owner;
        await WarehouseAsync(tenant);
        (Guid ana, string anaCode) = await CustomerAsync(tenant, "ana.list@example.com");
        (Guid ben, string benCode) = await CustomerAsync(tenant, "ben.list@example.com");
        Guid first;
        Guid second;
        Guid proofId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-10);
            Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsDocument one = Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsDocument.CreateDraft(
                tenant, Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.Terms, "2026.11", Guid.NewGuid(), now);
            one.ChangeText("en", "First terms.", null, now);
            one.ChangeText("fr", "Premières conditions.", null, now);
            one.Publish(Guid.NewGuid(), now);
            Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsDocument two = Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsDocument.CreateDraft(
                tenant, Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.Terms, "2026.12", Guid.NewGuid(), now.AddMinutes(1));
            two.ChangeText("en", "Second terms.", null, now.AddMinutes(1));
            two.Publish(Guid.NewGuid(), now.AddMinutes(1));
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            context.AddRange(one, two);
            const string Chrome = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0.0.0 Safari/537.36";
            context.Add(Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsAcceptance.Online(tenant, ana, one, "fr", true, "203.0.113.7", Chrome, now.AddMinutes(2)));
            context.Add(Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsAcceptance.Online(tenant, ana, two, "en", false, "203.0.113.8", Chrome, now.AddMinutes(3)));
            // Recorded at the counter before 4.0.297, with its signature kept.
            string key = await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsFileStore>().SaveAsync(tenant, "terms", Png(), "image/png",
                CancellationToken.None);
            Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsAcceptance signed = Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsAcceptance.ByStaff(tenant, ben,
                two, "en", false, Guid.NewGuid(), key, now.AddMinutes(4));
            context.Add(signed);
            await context.SaveChangesAsync();
            (first, second, proofId) = (one.Id, two.Id, signed.Id);
        }

        const string Path = "/staff/settings/terms/acceptances";
        Assert.Contains("href=\"" + Path + "?version=" + second + "\"", (await owner.GetAsync("/staff/settings/terms")).Html, StringComparison.Ordinal);

        string all = WebUtility.HtmlDecode((await owner.GetAsync(Path)).Html);
        Assert.Contains("3 acceptances", all, StringComparison.Ordinal);
        Assert.Contains("203.0.113.7", all, StringComparison.Ordinal);
        Assert.Contains("Chrome on Windows", all, StringComparison.Ordinal);
        Assert.Contains("At sign-up", all, StringComparison.Ordinal);
        Assert.Contains("At the counter, signed on screen", all, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/settings/terms/" + first + "?language=fr\"", all, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/customers/" + ana + "\"", all, StringComparison.Ordinal);

        string filtered = WebUtility.HtmlDecode((await owner.GetAsync(Path + "?version=" + first)).Html);
        Assert.Contains("1 acceptances", filtered, StringComparison.Ordinal);
        Assert.DoesNotContain("203.0.113.8", filtered, StringComparison.Ordinal);
        string searched = WebUtility.HtmlDecode((await owner.GetAsync(Path + "?search=" + benCode)).Html);
        Assert.Contains("1 acceptances", searched, StringComparison.Ordinal);
        Assert.Contains(benCode, searched, StringComparison.Ordinal);
        Assert.DoesNotContain(anaCode, searched, StringComparison.Ordinal);
        Assert.Contains("No acceptance found.", (await owner.GetAsync(Path + "?search=nobody-at-all")).Html, StringComparison.Ordinal);

        // The CSV of what the filter shows: guarded cells, the full browser and the text's fingerprint.
        (HttpResponseMessage file, string csv) = await owner.GetRawAsync(Path + "/export?version=" + second);
        Assert.Equal(("text/csv", "nosniff"), (file.Content.Headers.ContentType?.MediaType, file.Headers.GetValues("X-Content-Type-Options").Single()));
        string[] lines = csv.TrimStart('\uFEFF').Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(3, lines.Length);
        Assert.StartsWith("\"Customer\",\"Customer number\",\"Version\",\"Accepted (UTC)\"", lines[0], StringComparison.Ordinal);
        Assert.Contains("\"203.0.113.8\"", csv, StringComparison.Ordinal);
        Assert.Contains("Chrome/130.0.0.0", csv, StringComparison.Ordinal);
        Assert.DoesNotContain("203.0.113.7", csv, StringComparison.Ordinal);

        // The signature kept from the counter, from the tab; the counter and the customer's page no longer carry the terms.
        Assert.Contains("href=\"" + Path + "/" + proofId + "/proof\"", all, StringComparison.Ordinal);
        (HttpResponseMessage image, string _) = await owner.GetAsync(Path + "/" + proofId + "/proof");
        Assert.Equal(("image/png", "nosniff"), (image.Content.Headers.ContentType?.MediaType, image.Headers.GetValues("X-Content-Type-Options").Single()));
        (HttpResponseMessage _, string counter) = await owner.GetAsync("/staff/counter/customers/" + ana);
        Assert.DoesNotContain("Record the acceptance", counter, StringComparison.Ordinal);
        Assert.DoesNotContain("/terms/paper", counter, StringComparison.Ordinal);
        Assert.Contains((await owner.PostAsync("/staff/counter/customers/" + ana + "/terms", counter, ("documentId", second.ToString()))).Response.StatusCode,
            new[] { HttpStatusCode.NotFound, HttpStatusCode.MethodNotAllowed });
        Assert.DoesNotContain("customer-terms-title", (await owner.GetAsync("/staff/customers/" + ana)).Html, StringComparison.Ordinal);

        await using AsyncServiceScope check = _host.Services.CreateAsyncScope();
        check.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        Assert.Equal(1, await check.ServiceProvider.GetRequiredService<OperationsDbContext>().AuditEntries.AsNoTracking()
            .CountAsync(item => item.ActionCode == "ops.customer_terms.acceptances_exported"));
    }

    // Owner, 2026-11-25: someone without the right never sees the terms and privacy page, in the menu or on the page, and cannot start a version.
    [SqlServerFact]
    public async Task CustomerTerms_AreHiddenAndRefused_WithoutTheRight()
    {
        NewTenant("termsrights", "Terms Rights");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("termsrights");
        using CookieClient _owner = owner;
        using CookieClient clerk = await PersonAsync(owner, "termsrights", "Clerk", "clerk.terms", "ops.counter.serve");
        const string Path = "/staff/settings/terms";

        Assert.DoesNotContain("href=\"" + Path + "\"", (await clerk.GetAsync("/staff")).Html, StringComparison.Ordinal);
        (HttpResponseMessage _, string page) = await clerk.GetAsync(Path);
        Assert.DoesNotContain("name=\"version\"", page, StringComparison.Ordinal);
        (HttpResponseMessage refused, string _) = await clerk.PostAsync(Path + "/new", page, ("kind", "Terms"), ("version", "1"), ("from", "Blank"));
        Assert.NotEqual(HttpStatusCode.Redirect, refused.StatusCode);
        Assert.DoesNotContain("<table", (await clerk.GetAsync(Path + "/acceptances")).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await clerk.GetRawAsync(Path + "/acceptances/export")).Response.StatusCode);
        Assert.Contains("href=\"" + Path + "\"", (await owner.GetAsync("/staff")).Html, StringComparison.Ordinal);
    }

    // Owner, 2026-11-05 (E-1 to E-10): an administrator turns employee discounts on, makes a level and gives it to an employee for their own customer account. A colleague
    // serves them; the invoice shows the discount, the month's cap holds, and nobody gives themselves a level or serves their own account.
    [SqlServerFact]
    public async Task EmployeeDiscounts_AreGivenBySomeoneElse_KeepToTheCap_AndShowOnTheInvoice()
    {
        Guid tenant = NewTenant("employeeco", "Employee Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("employeeco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false);
        using CookieClient clerk = await PersonAsync(owner, "employeeco", "Clerk", "clerk.employee", "ops.counter.serve");
        (Guid own, string _) = await CustomerAsync(tenant, "clerk.own@example.com");
        string code;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            code = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Customers.AsNoTracking().SingleAsync(item => item.Id == own)).Code!;
        }

        const string Path = "/staff/settings/employee-discounts";

        // Someone without the right never sees its forms.
        Assert.DoesNotContain("name=\"change\"", (await clerk.GetAsync(Path)).Html, StringComparison.Ordinal);
        (HttpResponseMessage _, string page) = await owner.GetAsync(Path);
        Assert.Equal(Path + "?done=1", (await owner.PostAsync(Path, page, ("change", "Switch"), ("on", "true"))).Response.Headers.Location?.OriginalString);
        Assert.Contains("Give the level a short name", WebUtility.HtmlDecode((await owner.PostAsync(Path, page, ("change", "SaveLevel"), ("name", "Staff"), ("percent", "150"), ("cap", "5"))).Html),
            StringComparison.Ordinal);
        Assert.Equal(Path + "?done=1", (await owner.PostAsync(Path, page, ("change", "SaveLevel"), ("name", "Staff"), ("percent", "50"), ("cap", "5"))).Response.Headers.Location?.OriginalString);
        page = (await owner.GetAsync(Path)).Html;
        string level = Regex.Match(page, "<select name=\"level\"[^>]*>\\s*<option value=\"(?<id>[0-9a-f-]{36})\"").Groups["id"].Value;
        string clerkId = Regex.Match(page, "<option value=\"(?<id>[0-9a-f-]{36})\">Clerk Person</option>").Groups["id"].Value;
        Assert.NotEmpty(level);
        Assert.NotEmpty(clerkId);
        string ownerId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            ownerId = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Users.AsNoTracking().Where(item => item.FullName != "Clerk Person").SingleAsync()).Id.ToString();
        }

        // The administrator is not among those they give a level to.
        Assert.DoesNotContain(ownerId, page, StringComparison.Ordinal);

        // Nobody gives themselves a level; an unknown code is refused; then the clerk gets it for their own account.
        Assert.Contains("Another administrator gives or changes your own discount.", WebUtility.HtmlDecode((await owner.PostAsync(Path, page, ("change", "Give"), ("employee", ownerId),
            ("customer", code), ("level", level))).Html), StringComparison.Ordinal);
        Assert.Contains("No active customer account has this code.", WebUtility.HtmlDecode((await owner.PostAsync(Path, page, ("change", "Give"), ("employee", clerkId),
            ("customer", "NOPE1"), ("level", level))).Html), StringComparison.Ordinal);
        Assert.Equal(Path + "?done=1", (await owner.PostAsync(Path, page, ("change", "Give"), ("employee", clerkId), ("customer", code), ("level", level))).Response.Headers.Location
            ?.OriginalString);
        Assert.Contains(code, (await owner.GetAsync(Path)).Html, StringComparison.Ordinal);

        // The clerk never serves their own account.
        string ownPath = "/staff/counter/customers/" + own;
        (HttpResponseMessage _, string ownPage) = await clerk.GetAsync(ownPath);
        Assert.Contains("This is your own account", WebUtility.HtmlDecode((await clerk.PostAsync(ownPath + "/shipments", ownPage, ("key", FormKey(ownPage, ownPath + "/shipments")),
            ("origin", origin.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"))).Html), StringComparison.Ordinal);

        // A colleague serves them: half the freight off, up to the month's cap of 5; the next shipment that month at the normal price.
        (Guid first, List<OperationsParcel> _, string _) = await BundledShipmentAsync(tenant, owner, own, origin, destination, 1, pay: false, bundle: false);
        (Guid second, List<OperationsParcel> _, string _) = await BundledShipmentAsync(tenant, owner, own, origin, destination, 1, pay: false, bundle: false);
        Vixly.Operations.Domain.Billing.OperationsInvoice firstInvoice;
        Vixly.Operations.Domain.Billing.OperationsInvoice secondInvoice;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            firstInvoice = await context.Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == first);
            secondInvoice = await context.Invoices.AsNoTracking().SingleAsync(item => item.ShipmentId == second);
        }

        Assert.Equal((Guid.Parse(clerkId), "Staff", 50m, 5m, true), (firstInvoice.EmployeeDiscountUserId!.Value, firstInvoice.EmployeeDiscountLevel!, firstInvoice.EmployeeDiscountPercent!.Value,
            firstInvoice.EmployeeDiscountAmount!.Value, firstInvoice.EmployeeDiscountCapped));
        Assert.Equal(5m, firstInvoice.DiscountTotal);
        Assert.Equal((0m, 0m), (secondInvoice.EmployeeDiscountAmount!.Value, secondInvoice.DiscountTotal));
        Assert.Contains("Employee discount, Staff (50%), up to the month's cap", WebUtility.HtmlDecode((await owner.GetAsync("/staff/invoices/" + firstInvoice.Id)).Html),
            StringComparison.Ordinal);

        // The administrators' report: per employee and month, with their level.
        string report = WebUtility.HtmlDecode((await owner.GetAsync("/staff/reports/employee_discounts")).Html);
        Assert.Matches("Clerk Person · [0-9]{4}-[0-9]{2} · Staff", report);
    }

    // Owner, 2026-11-05: a hub's own Served through is greyed (H-1), and the pickup counter offers only the warehouses where shipments end, never an origin office
    // or a hub, even to the owner whose rights cover every warehouse.
    [SqlServerFact]
    public async Task AHubIsServedThroughNobody_AndThePickupCounterOffersOnlyWhereShipmentsEnd()
    {
        Guid tenant = NewTenant("counterco", "Counter Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("counterco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid destination, Guid hub) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: true);

        string hubPage = (await owner.GetAsync("/staff/locations/warehouse/" + hub)).Html;
        Assert.Matches("<select name=\"hub\" data-hub-select[^>]*disabled", hubPage);
        Assert.Contains("A hub is served through nobody.", WebUtility.HtmlDecode(hubPage), StringComparison.Ordinal);
        Assert.DoesNotMatch("<select name=\"hub\" data-hub-select[^>]*disabled", (await owner.GetAsync("/staff/locations/warehouse/" + destination)).Html);

        // Owner, 2026-11-07: no warehouse to choose at all; the search looks at every counter the person serves (here one), never the origin office or the hub.
        string counter = (await owner.GetAsync("/staff/pickup")).Html;
        Assert.Contains("name=\"query\"", counter, StringComparison.Ordinal);
        Assert.DoesNotContain("name=\"warehouse\"", counter, StringComparison.Ordinal);
        Assert.DoesNotContain(origin.ToString(), counter, StringComparison.Ordinal);
        Assert.DoesNotContain(hub.ToString(), counter, StringComparison.Ordinal);
        Assert.DoesNotContain(origin.ToString(), (await owner.GetAsync("/staff/pickup?warehouse=" + origin)).Html, StringComparison.Ordinal);
    }

    // Door pickup (owner, 2026-12-01/02): a plan feature; the company offers it, sets its pickup areas, and the website shows the Pickup calendar.
    [SqlServerFact]
    public async Task DoorPickup_AreasAndCalendar_FollowTheSettingAndThePlan()
    {
        Guid tenant = NewTenant("pickupco", "Pickup Co");
        Guid warehouse = await WarehouseAsync(tenant);
        using CookieClient owner = await OwnerAsync("pickupco");

        (HttpResponseMessage first, string settings) = await owner.GetAsync("/staff/settings/door-pickup");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Contains("Offer door pickup", settings, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/settings/door-pickup\"", (await owner.GetAsync("/staff")).Html, StringComparison.Ordinal);

        // Not offered yet: no calendar on the website.
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/en/pickup")).Response.StatusCode);
        Assert.Equal("/staff/settings/door-pickup?done=1", (await owner.PostAsync("/staff/settings/door-pickup", settings, ("offered", "true"))).Response.Headers.Location?.OriginalString);

        // Offered but no area: still nothing.
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/en/pickup")).Response.StatusCode);

        (HttpResponseMessage _, string blank) = await owner.GetAsync("/staff/settings/door-pickup/areas/new");
        (string, string)[] area =
        [
            ("name", "Broward"), ("warehouse", warehouse.ToString()), ("postal", "330*, 33301\n33312"), ("cities", ""),
            ("weekdays", "Monday"), ("weekdays", "Tuesday"), ("weekdays", "Wednesday"), ("weekdays", "Thursday"), ("weekdays", "Friday"), ("weekdays", "Saturday"), ("weekdays", "Sunday"),
            ("from", "09:00"), ("to", "17:00"), ("cutoffDays", "1"), ("cutoffTime", "17:00"), ("capacity", ""), ("fee", "PerPickup"), ("amount", "15.00"), ("freeFrom", "3"), ("missed", "")
        ];
        Assert.Contains("Check the fee", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/door-pickup/areas", blank,
            area.Select(field => field.Item1 == "amount" ? ("amount", "0") : field).ToArray())).Html), StringComparison.Ordinal);
        string? saved = (await owner.PostAsync("/staff/settings/door-pickup/areas", blank, area)).Response.Headers.Location?.OriginalString;
        Assert.Matches("^/staff/settings/door-pickup/areas/[0-9a-f-]{36}\\?done=1$", saved);
        Assert.NotNull(saved);
        string areaPath = saved[..saved.IndexOf('?', StringComparison.Ordinal)];

        // An address belongs to one area only.
        Assert.Contains("already served by another area", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/door-pickup/areas", blank,
            area.Select(field => field.Item1 switch { "name" => ("name", "Fort Lauderdale"), "postal" => ("postal", "33312"), _ => field }).ToArray())).Html), StringComparison.Ordinal);

        // A blocked date leaves the calendar.
        DateOnly blocked = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10);
        (HttpResponseMessage _, string areaPage) = await owner.GetAsync(areaPath);
        Assert.Equal(areaPath + "?done=1", (await owner.PostAsync(areaPath + "/dates", areaPage, ("date", blocked.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), ("kind", "blocked")))
            .Response.Headers.Location?.OriginalString);

        string home = (await owner.GetAsync("/en")).Html;
        Assert.Contains("href=\"/en/pickup\"", home, StringComparison.Ordinal);
        string calendar = WebUtility.HtmlDecode((await owner.GetAsync("/en/pickup?postal=33012")).Html);
        Assert.Contains("Broward", calendar, StringComparison.Ordinal);
        Assert.Contains("15.00 USD per pickup · free from 3 pieces", calendar, StringComparison.Ordinal);
        Assert.Contains("datetime=\"" + DateOnly.FromDateTime(DateTime.UtcNow).AddDays(11).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + "\"", calendar, StringComparison.Ordinal);
        Assert.DoesNotContain("datetime=\"" + blocked.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + "\"", calendar, StringComparison.Ordinal);
        Assert.Contains("We do not pick up at this postal code yet", WebUtility.HtmlDecode((await owner.GetAsync("/en/pickup?postal=99999")).Html), StringComparison.Ordinal);

        // The plan without door pickup: the settings, the area and the calendar are gone, and the menu link too.
        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All with { ModulesOff = new HashSet<string>(StringComparer.Ordinal) { Vixly.Operations.Application.Plans.OperationsPlanModules.DoorPickup } };
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/settings/door-pickup")).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync(areaPath)).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/en/pickup")).Response.StatusCode);
        Assert.DoesNotContain("href=\"/en/pickup\"", (await owner.GetAsync("/en")).Html, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/staff/settings/door-pickup\"", (await owner.GetAsync("/staff")).Html, StringComparison.Ordinal);
    }

    // Door pickup step 2 (2026-12-02): staff book a pickup for a customer, move it and cancel it; the customer is told each time.
    [SqlServerFact]
    public async Task DoorPickup_StaffBookMoveAndCancel_AndTheCustomerIsTold()
    {
        Guid tenant = NewTenant("pickupdesk", "Pickup Desk");
        Guid warehouse = await WarehouseAsync(tenant);
        using CookieClient owner = await OwnerAsync("pickupdesk");
        (HttpResponseMessage _, string settings) = await owner.GetAsync("/staff/settings/door-pickup");
        await owner.PostAsync("/staff/settings/door-pickup", settings, ("offered", "true"));
        (HttpResponseMessage _, string blank) = await owner.GetAsync("/staff/settings/door-pickup/areas/new");
        await owner.PostAsync("/staff/settings/door-pickup/areas", blank,
            ("name", "Broward"), ("warehouse", warehouse.ToString()), ("postal", "330*"), ("cities", ""),
            ("weekdays", "Monday"), ("weekdays", "Tuesday"), ("weekdays", "Wednesday"), ("weekdays", "Thursday"), ("weekdays", "Friday"), ("weekdays", "Saturday"), ("weekdays", "Sunday"),
            ("from", "09:00"), ("to", "17:00"), ("cutoffDays", "1"), ("cutoffTime", "17:00"), ("capacity", ""), ("fee", "PerPickup"), ("amount", "15.00"), ("freeFrom", "3"), ("missed", ""));
        (Guid customer, string code) = await CustomerAsync(tenant, "ana.pickup@example.com");

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            scope.ServiceProvider.GetRequiredService<IOperationsReceivingRepository>().Add(OperationsShipment.Request(tenant, customer, warehouse,
                OperationsShipmentInstructions.HomeDelivery(OperationsPostalAddress.Create("12 Rue Capois", null, "Port-au-Prince", null, null, "HT"), "Ana Pierre", "+50937123456",
                    OperationsShipmentOptions.None), DateTimeOffset.UtcNow));
            await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None);
        }

        string desk = (await owner.GetAsync("/staff/pickups")).Html;
        Assert.Contains("Book a pickup for a customer", desk, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/pickups\"", (await owner.GetAsync("/staff")).Html, StringComparison.Ordinal);
        Assert.Contains("No active customer has this number or email", WebUtility.HtmlDecode((await owner.GetAsync("/staff/pickups/new?customer=nobody@example.com")).Html),
            StringComparison.Ordinal);
        Assert.Contains("No pickup area covers this address", WebUtility.HtmlDecode((await owner.GetAsync("/staff/pickups/new?customer=" + code + "&postal=99999")).Html),
            StringComparison.Ordinal);

        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/pickups/new?customer=" + code + "&postal=33012");
        Assert.Contains("Broward", form, StringComparison.Ordinal);
        string date = Regex.Match(form, "<option value=\"(?<date>\\d{4}-\\d{2}-\\d{2})\"").Groups["date"].Value;
        Assert.NotEqual(string.Empty, date);
        string shipment = Regex.Match(form, "name=\"shipment\"[^>]*>\\s*<option value=\"(?<id>[0-9a-f-]{36})\"").Groups["id"].Value;
        (string, string)[] booking =
        [
            ("key", Guid.NewGuid().ToString("N")), ("customerId", customer.ToString()), ("customer", code), ("postalCode", "33012"), ("date", date), ("ready", "10:00"),
            ("shipment", shipment), ("line1", "12 Palm Street"), ("line2", ""), ("city", "Hollywood"), ("region", "FL"), ("phone", "+1 954 555 0100"), ("pieces", "2"), ("weight", ""),
            ("contents", "Household goods"), ("note", "")
        ];
        Assert.Contains("Enter between 1 and 200 pieces", WebUtility.HtmlDecode((await owner.PostAsync("/staff/pickups/new", form,
            booking.Select(field => field.Item1 == "pieces" ? ("pieces", "0") : field).ToArray())).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/pickups?done=booked&from=" + date, (await owner.PostAsync("/staff/pickups/new", form, booking)).Response.Headers.Location?.OriginalString);

        string booked = WebUtility.HtmlDecode((await owner.GetAsync("/staff/pickups?from=" + date)).Html);
        Assert.Matches("PU[0-9]{8}", booked);
        Assert.Contains("Ana Pierre", booked, StringComparison.Ordinal);
        Assert.Contains("15.00 USD", booked, StringComparison.Ordinal);
        Assert.Contains("12 Palm Street", booked, StringComparison.Ordinal);

        Guid request;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            request = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().CollectionRequests.AsNoTracking().SingleAsync()).Id;
        }

        string later = DateOnly.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture).AddDays(1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/pickups?from=" + date);
        Assert.Equal("/staff/pickups?done=moved&from=" + later, (await owner.PostAsync("/staff/pickups/" + request + "/move", list, ("date", later), ("from", date), ("to", ""))).Response.Headers
            .Location?.OriginalString);
        (HttpResponseMessage _, string moved) = await owner.GetAsync("/staff/pickups?from=" + later);
        Assert.Contains("Give a reason", WebUtility.HtmlDecode((await owner.PostAsync("/staff/pickups/" + request + "/cancel", moved, ("reason", " "), ("from", later), ("to", ""))).Html),
            StringComparison.Ordinal);
        Assert.Equal("/staff/pickups?done=cancelled&from=" + later, (await owner.PostAsync("/staff/pickups/" + request + "/cancel", moved, ("reason", "Customer travelling"),
            ("from", later), ("to", ""))).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Collections.OperationsCollectionRequest saved = await context.CollectionRequests.AsNoTracking().SingleAsync();
            Assert.Equal((Vixly.Operations.Domain.Collections.OperationsCollectionStatus.Cancelled, "Customer travelling", false), (saved.Status, saved.CancelReason, saved.CancelledByCustomer));
            Assert.Equal(15m, saved.FeeFor(saved.Pieces));
            Assert.Equal(3, await context.OutboxMessages.CountAsync(item => item.TenantId == tenant && item.Type == Vixly.Operations.Application.Collections.OperationsCollectionNotice.MessageType));
        }

        // The plan without door pickup: the desk and its menu item are gone.
        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All with { ModulesOff = new HashSet<string>(StringComparer.Ordinal) { Vixly.Operations.Application.Plans.OperationsPlanModules.DoorPickup } };
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/pickups")).Response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/pickups/new?customer=" + code)).Response.StatusCode);
        Assert.DoesNotContain("href=\"/staff/pickups\"", (await owner.GetAsync("/staff")).Html, StringComparison.Ordinal);
    }

    // Door pickup step 3 (2026-12-02): pickups go on a route, are picked up or missed, received at the warehouse, and their fees go on the shipment's invoice.
    [SqlServerFact]
    public async Task DoorPickup_OnARoute_PickedUpOrMissed_ReceivedAndBilled()
    {
        Guid tenant = NewTenant("pickuproute", "Pickup Route");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("pickuproute");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false);
        (Guid customer, string code) = await CustomerAsync(tenant, "ana.route@example.com");

        (HttpResponseMessage _, string settings) = await owner.GetAsync("/staff/settings/door-pickup");
        await owner.PostAsync("/staff/settings/door-pickup", settings, ("offered", "true"));
        (HttpResponseMessage _, string blank) = await owner.GetAsync("/staff/settings/door-pickup/areas/new");
        await owner.PostAsync("/staff/settings/door-pickup/areas", blank,
            ("name", "Broward"), ("warehouse", origin.ToString()), ("postal", "330*"), ("cities", ""),
            ("weekdays", "Monday"), ("weekdays", "Tuesday"), ("weekdays", "Wednesday"), ("weekdays", "Thursday"), ("weekdays", "Friday"), ("weekdays", "Saturday"), ("weekdays", "Sunday"),
            ("from", "09:00"), ("to", "17:00"), ("cutoffDays", "1"), ("cutoffTime", "17:00"), ("capacity", ""), ("fee", "PerPickup"), ("amount", "15.00"), ("freeFrom", "3"), ("missed", "10.00"));
        (HttpResponseMessage _, string deliverySettings) = await owner.GetAsync("/staff/settings/delivery");
        await owner.PostAsync("/staff/settings/delivery", deliverySettings, ("recording", "Sheet"), ("tries", "1"), ("afterFailed", "ReturnToOrigin"), ("proofs", "Signature"));

        // An open shipment at the counter, two parcels expected, none in yet.
        string customerPath = "/staff/counter/customers/" + customer;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", origin.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "2"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        string shipmentPath = Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "^(?<path>/staff/counter/shipments/[0-9a-f-]{36})").Groups["path"].Value;
        Assert.NotEmpty(shipmentPath);
        Guid shipment = Guid.Parse(shipmentPath[^36..]);

        // Two pickups booked by staff for the same date.
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/pickups/new?customer=" + code + "&postal=33012");
        string date = Regex.Match(form, "<option value=\"(?<date>\\d{4}-\\d{2}-\\d{2})\"").Groups["date"].Value;
        Assert.Contains(shipment.ToString(), form, StringComparison.Ordinal);
        foreach (string contents in new[] { "Household goods", "Barrel" })
        {
            Assert.StartsWith("/staff/pickups?done=booked", (await owner.PostAsync("/staff/pickups/new", form, ("key", Guid.NewGuid().ToString("N")), ("customerId", customer.ToString()),
                ("customer", code), ("postalCode", "33012"), ("date", date), ("ready", "10:00"), ("shipment", shipment.ToString()), ("line1", "12 Palm Street"), ("line2", ""),
                ("city", "Hollywood"), ("region", "FL"), ("phone", "+1 954 555 0100"), ("pieces", "2"), ("weight", ""), ("contents", contents), ("note", ""))).Response.Headers.Location?.OriginalString,
                StringComparison.Ordinal);
        }

        List<Vixly.Operations.Domain.Collections.OperationsCollectionRequest> requests;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            requests = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().CollectionRequests.AsNoTracking().OrderBy(item => item.Contents).ToListAsync();
        }

        Guid barrel = requests[0].Id;
        Guid household = requests[1].Id;

        // The delivery desk offers them; a route of their date takes both (pickups only).
        string desk = "/staff/delivery?warehouse=" + origin;
        (HttpResponseMessage _, string deskPage) = await owner.GetAsync(desk);
        Assert.Contains(requests[0].Number, deskPage, StringComparison.Ordinal);
        Assert.Contains("not on a route", WebUtility.HtmlDecode((await owner.GetAsync("/staff/pickups?show=waiting&from=" + date)).Html).ToLowerInvariant(), StringComparison.Ordinal);
        string tomorrowWrong = DateOnly.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture).AddDays(1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        Assert.Contains("A route takes pickups of its own date", WebUtility.HtmlDecode((await owner.PostAsync("/staff/delivery", deskPage, ("warehouse", origin.ToString()), ("key", Key()),
            ("date", tomorrowWrong), ("driverName", "Paul"), ("pickups", barrel.ToString()))).Html), StringComparison.Ordinal);
        string route = Regex.Match((await owner.PostAsync("/staff/delivery", deskPage, ("warehouse", origin.ToString()), ("key", Key()), ("date", date), ("driverName", "Paul"),
            ("pickups", barrel.ToString()), ("pickups", household.ToString()))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/delivery/routes/[0-9a-f-]{36}").Value;
        Assert.NotEmpty(route);
        Assert.DoesNotContain(requests[0].Number, (await owner.GetAsync(desk)).Html, StringComparison.Ordinal);
        (HttpResponseMessage sheet, string _) = await owner.GetAsync(route + "/sheet");
        Assert.Equal("application/pdf", sheet.Content.Headers.ContentType?.MediaType);

        // Taken off and put back: requested again in between.
        (HttpResponseMessage _, string planned) = await owner.GetAsync(route);
        Assert.Contains("data-kind=\"pickup\"", planned, StringComparison.Ordinal);
        Guid barrelStop;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            barrelStop = (await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().DeliveryStops.AsNoTracking().SingleAsync(item => item.CollectionRequestId == barrel)).Id;
        }

        await owner.PostAsync(route + "/stops", planned, ("stop", barrelStop.ToString()), ("action", "remove"));
        Assert.Equal(Vixly.Operations.Domain.Collections.OperationsCollectionStatus.Requested, (await PickupRowAsync(tenant, barrel)).Status);
        (HttpResponseMessage _, string again) = await owner.GetAsync(route);
        Assert.Equal(route + "?done=changed", (await owner.PostAsync(route + "/stops", again, ("action", "add"), ("pickups", barrel.ToString()))).Response.Headers.Location?.OriginalString);
        Assert.Equal(Vixly.Operations.Domain.Collections.OperationsCollectionStatus.Scheduled, (await PickupRowAsync(tenant, barrel)).Status);

        // Out: one picked up (two pieces), one missed because the goods were not ready.
        (HttpResponseMessage _, string toStart) = await owner.GetAsync(route);
        Assert.Equal(route + "?done=started", (await owner.PostAsync(route + "/start", toStart)).Response.Headers.Location?.OriginalString);
        Dictionary<Guid, Guid> stops;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            stops = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().DeliveryStops.AsNoTracking().Where(item => item.CollectionRequestId != null)
                .ToDictionaryAsync(item => item.CollectionRequestId!.Value, item => item.Id);
        }

        // Driver and customer apps (2026-12-10, A-9): the "on the way" notice of a pickup links to the driver for that day, as for a delivery.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            IOperationsOutboxHandler handler = scope.ServiceProvider.GetServices<IOperationsOutboxHandler>()
                .Single(item => item.MessageType == Vixly.Operations.Application.Collections.OperationsCollectionNotice.MessageType);

            foreach (OperationsOutboxMessage message in (await context.OutboxMessages.AsNoTracking()
                .Where(item => item.TenantId == tenant && item.Type == Vixly.Operations.Application.Collections.OperationsCollectionNotice.MessageType).ToListAsync())
                .Where(item => item.Payload.Contains("on_the_way", StringComparison.Ordinal)))
            {
                await handler.HandleAsync(message, CancellationToken.None);
            }

            string onTheWay = _host.CustomerMailer.Sent.Last(item => item.Kind == OperationsCustomerMailKind.PickupOnTheWay).Link;
            Assert.Contains("/customer/track/", onTheWay, StringComparison.Ordinal);
            // The link is kept as a hash on the pickup stop (it shows the driver on the route's day only; this route is on the pickup date).
            Assert.Contains(await context.DeliveryStops.AsNoTracking().Where(item => item.CollectionRequestId != null).Select(item => item.TrackTokenHash).ToListAsync(),
                hash => hash is not null);
        }

        (HttpResponseMessage _, string outPage) = await owner.GetAsync(route);
        Assert.Contains("Save as picked up", WebUtility.HtmlDecode(outPage), StringComparison.Ordinal);
        Assert.StartsWith(route + "?done=recorded", (await owner.PostAsync(route + "/stops/" + stops[household], outPage, ("outcome", "picked_up"), ("sender", "Ana Pierre"), ("pieces", "2")))
            .Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.StartsWith(route + "?done=recorded", (await owner.PostAsync(route + "/stops/" + stops[barrel], outPage, ("outcome", "missed"), ("miss", "not_ready"), ("note", "")))
            .Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal(Vixly.Operations.Domain.Delivery.OperationsRouteStatus.Returned, (await RouteRowAsync(tenant, Guid.Parse(route[^36..]))).Status);

        // Back at the warehouse: the pickup to receive is listed and received; the missed one shows why.
        string toReceive = WebUtility.HtmlDecode((await owner.GetAsync("/staff/pickups?show=to_receive")).Html);
        Assert.Contains(requests[1].Number, toReceive, StringComparison.Ordinal);
        Assert.DoesNotContain(requests[0].Number, toReceive, StringComparison.Ordinal);
        Assert.Contains("Goods not ready", WebUtility.HtmlDecode((await owner.GetAsync("/staff/pickups?show=missed")).Html), StringComparison.Ordinal);
        (HttpResponseMessage _, string receivePage) = await owner.GetAsync("/staff/pickups?show=to_receive");
        Assert.Equal("/staff/pickups?show=received&done=received", (await owner.PostAsync("/staff/pickups/" + household + "/receive", receivePage)).Response.Headers.Location?.OriginalString);
        Assert.Contains("href=\"" + shipmentPath + "\"", (await owner.GetAsync("/staff/pickups?show=received")).Html, StringComparison.Ordinal);

        // The pieces added at the counter: the shipment is booked and its invoice carries both pickup fees (15.00 for two pieces, 10.00 for the miss).
        for (int index = 0; index < 2; index++)
        {
            (HttpResponseMessage _, string shipmentPage) = await owner.GetAsync(shipmentPath);
            await owner.PostAsync(shipmentPath + "/parcels", shipmentPage, ("key", FormKey(shipmentPage, shipmentPath + "/parcels")), ("weight", "4"), ("length", "30"), ("width", "20"),
                ("height", "10"), ("contents", "Clothes"), ("value", "60"));
        }

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Billing.OperationsInvoice invoice = await context.Invoices.AsNoTracking()
                .SingleAsync(item => item.ShipmentId == shipment && item.Kind == Vixly.Operations.Domain.Billing.OperationsInvoiceKind.Shipment);
            Assert.Equal(new[] { 10m, 15m }, invoice.Lines.Where(line => line.ChargeKind == Vixly.Operations.Domain.Charges.OperationsChargeLineKind.DoorPickup)
                .Select(line => line.Gross).OrderBy(amount => amount).ToArray());
            Assert.All(await context.CollectionRequests.AsNoTracking().ToListAsync(), item => Assert.Equal(invoice.Id, item.InvoiceId));
            List<string> codes = await context.TrackingEvents.AsNoTracking().Where(item => item.SubjectId == shipment).Select(item => item.Code).ToListAsync();
            Assert.Equal(2, codes.Count(item => item == Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DoorPickupBooked));
            Assert.Contains(Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DoorPickupCollected, codes);
            Assert.Contains(Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DoorPickupMissed, codes);
            Assert.Contains(Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DoorPickupReceived, codes);

            // Booked twice, on the way twice, picked up, missed, received.
            Assert.Equal(7, await context.OutboxMessages.CountAsync(item => item.TenantId == tenant
                && item.Type == Vixly.Operations.Application.Collections.OperationsCollectionNotice.MessageType));
        }

        // The plan loses door pickup: a pickup still requested is withdrawn and its customer told; the routes stay for what is on them.
        (HttpResponseMessage _, string newForm) = await owner.GetAsync("/staff/pickups/new?customer=" + code + "&postal=33012");
        (HttpResponseMessage _, string openShipment) = await owner.GetAsync(customerPath);
        (HttpResponseMessage another, string _) = await owner.PostAsync(customerPath + "/shipments", openShipment, ("key", FormKey(openShipment, customerPath + "/shipments")),
            ("origin", origin.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "1"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        Guid second = Guid.Parse(Regex.Match(another.Headers.Location?.OriginalString ?? string.Empty, "[0-9a-f-]{36}").Value);
        (HttpResponseMessage _, string secondForm) = await owner.GetAsync("/staff/pickups/new?customer=" + code + "&postal=33012");
        await owner.PostAsync("/staff/pickups/new", secondForm, ("key", Guid.NewGuid().ToString("N")), ("customerId", customer.ToString()), ("customer", code), ("postalCode", "33012"),
            ("date", date), ("ready", "10:00"), ("shipment", second.ToString()), ("line1", "12 Palm Street"), ("line2", ""), ("city", "Hollywood"), ("region", "FL"),
            ("phone", "+1 954 555 0100"), ("pieces", "1"), ("weight", ""), ("contents", "Box"), ("note", ""));
        _host.Features.Tenants[tenant] = OperationsPlanFeatures.All with { ModulesOff = new HashSet<string>(StringComparer.Ordinal) { Vixly.Operations.Application.Plans.OperationsPlanModules.DoorPickup } };

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Collections.OperationsDoorPickupWithdrawals>()
                .RunAsync(tenant, "pickuproute", DateTimeOffset.UtcNow, CancellationToken.None));
        }

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Collections.OperationsCollectionRequest withdrawn = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().CollectionRequests.AsNoTracking()
                .SingleAsync(item => item.ShipmentId == second);
            Assert.Equal((Vixly.Operations.Domain.Collections.OperationsCollectionStatus.Cancelled, true), (withdrawn.Status, withdrawn.Withdrawn));
        }

        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync(route)).Response.StatusCode);
        _ = newForm;
    }

    // Owner, 2026-12-02 (4.0.310): the driver collects the fee at the door when the company says so; four email switches; pieces by kind.
    [SqlServerFact]
    public async Task DoorPickup_CashAtTheDoor_EmailSwitches_AndPiecesByKind()
    {
        Guid tenant = NewTenant("pickupcash", "Pickup Cash");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("pickupcash");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false);
        (Guid customer, string code) = await CustomerAsync(tenant, "ana.cash@example.com");
        Guid barrelKind;
        Guid boxKind;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Charges.OperationsItemType barrelType = Vixly.Operations.Domain.Charges.OperationsItemType.Create(tenant, "Barrel", null, DateTimeOffset.UtcNow);
            Vixly.Operations.Domain.Charges.OperationsItemType boxType = Vixly.Operations.Domain.Charges.OperationsItemType.Create(tenant, "Box", null, DateTimeOffset.UtcNow);
            context.AddRange(barrelType, boxType);
            await context.SaveChangesAsync();
            (barrelKind, boxKind) = (barrelType.Id, boxType.Id);
        }

        // The cash policy (off until ticked) and two of the four emails.
        (HttpResponseMessage _, string settings) = await owner.GetAsync("/staff/settings/door-pickup");
        Assert.Contains("name=\"cashAtDoor\"", settings, StringComparison.Ordinal);
        Assert.DoesNotContain("name=\"cashAtDoor\" value=\"true\" checked", settings, StringComparison.Ordinal);
        await owner.PostAsync("/staff/settings/door-pickup", settings, ("offered", "true"), ("cashAtDoor", "true"));
        Assert.Contains("checked", Regex.Match((await owner.GetAsync("/staff/settings/door-pickup")).Html, "<input[^>]*name=\"cashAtDoor\"[^>]*>").Value, StringComparison.Ordinal);
        (HttpResponseMessage _, string events) = await owner.GetAsync("/staff/settings/events");
        Assert.Contains("data-door-pickup-emails", events, StringComparison.Ordinal);
        Assert.Equal("/staff/settings/events?done=1", (await owner.PostAsync("/staff/settings/events", events, ("emails", "true"), ("doorPickupShown", "true"),
            ("doorPickup", "OnTheWay"), ("doorPickup", "Received"))).Response.Headers.Location?.OriginalString);
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.Settings.OperationsTenantSettings saved = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().TenantSettings.AsNoTracking().SingleAsync();
            Assert.Equal((Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices.OnTheWay | Vixly.Operations.Domain.Collections.OperationsDoorPickupNotices.Received, true),
                (saved.DoorPickupNotices, saved.DoorPickupCashAtDoor));
        }

        (HttpResponseMessage _, string blank) = await owner.GetAsync("/staff/settings/door-pickup/areas/new");
        await owner.PostAsync("/staff/settings/door-pickup/areas", blank,
            ("name", "Broward"), ("warehouse", origin.ToString()), ("postal", "330*"), ("cities", ""),
            ("weekdays", "Monday"), ("weekdays", "Tuesday"), ("weekdays", "Wednesday"), ("weekdays", "Thursday"), ("weekdays", "Friday"), ("weekdays", "Saturday"), ("weekdays", "Sunday"),
            ("from", "09:00"), ("to", "17:00"), ("cutoffDays", "1"), ("cutoffTime", "17:00"), ("capacity", ""), ("fee", "PerPickup"), ("amount", "15.00"), ("freeFrom", "3"), ("missed", "10.00"));
        (HttpResponseMessage _, string deliverySettings) = await owner.GetAsync("/staff/settings/delivery");
        await owner.PostAsync("/staff/settings/delivery", deliverySettings, ("recording", "Sheet"), ("tries", "1"), ("afterFailed", "ReturnToOrigin"), ("proofs", "Signature"));

        string customerPath = "/staff/counter/customers/" + customer;
        (HttpResponseMessage _, string customerPage) = await owner.GetAsync(customerPath);
        (HttpResponseMessage created, string _) = await owner.PostAsync(customerPath + "/shipments", customerPage, ("key", FormKey(customerPage, customerPath + "/shipments")),
            ("origin", origin.ToString()), ("destination", destination.ToString()), ("delivery", "pickup"), ("service", "air_standard"), ("parcelCount", "3"), ("recipient", "Jean Baptiste"),
            ("recipientPhone", "+50937000000"));
        Guid shipment = Guid.Parse(Regex.Match(created.Headers.Location?.OriginalString ?? string.Empty, "[0-9a-f-]{36}").Value);

        // Pieces by kind: offered, the total is their sum; a kind the company does not have is refused.
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/pickups/new?customer=" + code + "&postal=33012");
        Assert.Contains("data-door-pickup-kinds", form, StringComparison.Ordinal);
        Assert.Contains("name=\"kind." + barrelKind + "\"", form, StringComparison.Ordinal);
        string date = Regex.Match(form, "<option value=\"(?<date>\\d{4}-\\d{2}-\\d{2})\"").Groups["date"].Value;
        (string, string)[] Booking(string contents, string pieces, params (string, string)[] kinds) => new[] { ("key", Guid.NewGuid().ToString("N")), ("customerId", customer.ToString()),
            ("customer", code), ("postalCode", "33012"), ("date", date), ("ready", "10:00"), ("shipment", shipment.ToString()), ("line1", "12 Palm Street"), ("line2", ""),
            ("city", "Hollywood"), ("region", "FL"), ("phone", "+1 954 555 0100"), ("pieces", pieces), ("weight", ""), ("contents", contents), ("note", "") }.Concat(kinds).ToArray();
        Assert.Contains("must add up to the number of pieces", WebUtility.HtmlDecode((await owner.PostAsync("/staff/pickups/new", form,
            Booking("Unknown kind", "1", ("kind." + Guid.NewGuid(), "1")))).Html), StringComparison.Ordinal);
        Assert.StartsWith("/staff/pickups?done=booked", (await owner.PostAsync("/staff/pickups/new", form,
            Booking("Household goods", "9", ("kind." + barrelKind, "1"), ("kind." + boxKind, "1")))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.StartsWith("/staff/pickups?done=booked", (await owner.PostAsync("/staff/pickups/new", form, Booking("Tools", "1"))).Response.Headers.Location?.OriginalString,
            StringComparison.Ordinal);

        List<Vixly.Operations.Domain.Collections.OperationsCollectionRequest> requests;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            requests = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().CollectionRequests.AsNoTracking().OrderBy(item => item.Contents).ToListAsync();
        }

        Assert.Equal(2, requests.Count);
        Guid household = requests[0].Id;
        Guid tools = requests[1].Id;
        Assert.Equal((2, "1 Barrel, 1 Box"), (requests[0].Pieces, requests[0].KindsLine));
        Assert.Contains("1 Barrel, 1 Box", WebUtility.HtmlDecode((await owner.GetAsync("/staff/pickups")).Html), StringComparison.Ordinal);

        // On a route: the driver is told what to collect; one pays at the door, the other cannot.
        string desk = "/staff/delivery?warehouse=" + origin;
        (HttpResponseMessage _, string deskPage) = await owner.GetAsync(desk);
        string route = Regex.Match((await owner.PostAsync("/staff/delivery", deskPage, ("warehouse", origin.ToString()), ("key", Key()), ("date", date), ("driverName", "Paul"),
            ("pickups", household.ToString()), ("pickups", tools.ToString()))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/delivery/routes/[0-9a-f-]{36}").Value;
        Assert.NotEmpty(route);
        (HttpResponseMessage _, string toStart) = await owner.GetAsync(route);
        Assert.Equal(route + "?done=started", (await owner.PostAsync(route + "/start", toStart)).Response.Headers.Location?.OriginalString);
        Dictionary<Guid, Guid> stops;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            stops = await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().DeliveryStops.AsNoTracking().Where(item => item.CollectionRequestId != null)
                .ToDictionaryAsync(item => item.CollectionRequestId!.Value, item => item.Id);
        }

        (HttpResponseMessage _, string outPage) = await owner.GetAsync(route);
        Assert.Contains("data-pickup-collect", outPage, StringComparison.Ordinal);
        Assert.Contains("Collect 15.00", WebUtility.HtmlDecode(outPage), StringComparison.Ordinal);
        Assert.Contains("name=\"notPaid\"", outPage, StringComparison.Ordinal);
        Assert.StartsWith(route + "?done=recorded", (await owner.PostAsync(route + "/stops/" + stops[household], outPage, ("outcome", "picked_up"), ("sender", "Ana Pierre"), ("pieces", "2")))
            .Response.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.StartsWith(route + "?done=recorded", (await owner.PostAsync(route + "/stops/" + stops[tools], outPage, ("outcome", "picked_up"), ("sender", "Ana Pierre"), ("pieces", "1"),
            ("notPaid", "true"))).Response.Headers.Location?.OriginalString, StringComparison.Ordinal);

        Vixly.Operations.Domain.Billing.OperationsInvoice atDoor;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            atDoor = await context.Invoices.AsNoTracking().SingleAsync(item => item.Kind == Vixly.Operations.Domain.Billing.OperationsInvoiceKind.DoorPickup);
            Assert.Equal(shipment, atDoor.ShipmentId);
            Assert.Equal(new[] { 15m }, atDoor.Lines.Select(line => line.Gross).ToArray());
            Vixly.Operations.Domain.Collections.OperationsCollectionRequest paid = await context.CollectionRequests.AsNoTracking().SingleAsync(item => item.Id == household);
            Vixly.Operations.Domain.Collections.OperationsCollectionRequest unpaid = await context.CollectionRequests.AsNoTracking().SingleAsync(item => item.Id == tools);
            Assert.Equal((true, (Guid?)atDoor.Id), (paid.PaidAtDoor, paid.InvoiceId));
            Assert.Equal((false, (Guid?)null), (unpaid.PaidAtDoor, unpaid.InvoiceId));
            Assert.Equal(15m, (await context.DeliveryStops.AsNoTracking().SingleAsync(item => item.Id == stops[household])).CashCollected);
            Assert.Equal(0m, (await context.DeliveryStops.AsNoTracking().SingleAsync(item => item.Id == stops[tools])).CashCollected);

            // Booked twice and on the way twice; "picked up" is switched off.
            Assert.Equal(4, await context.OutboxMessages.CountAsync(item => item.TenantId == tenant
                && item.Type == Vixly.Operations.Application.Collections.OperationsCollectionNotice.MessageType));
        }

        Assert.Contains("Paid at the door", WebUtility.HtmlDecode((await owner.GetAsync("/staff/pickups?show=to_receive")).Html), StringComparison.Ordinal);

        // Settled once the cash is paid in at the cashier.
        (HttpResponseMessage _, string backPage) = await owner.GetAsync(route);
        Assert.Contains("still unpaid", WebUtility.HtmlDecode((await owner.PostAsync(route + "/settle", backPage, ("handedIn", "15.00"))).Html), StringComparison.Ordinal);
        (HttpResponseMessage _, string drawers) = await owner.GetAsync("/staff/cashier/drawers");
        await owner.PostAsync("/staff/cashier/drawers/open", drawers, ("warehouse", origin.ToString()), ("float", "20"));
        (HttpResponseMessage _, string payPage) = await owner.GetAsync("/staff/cashier/invoices/" + atDoor.Id);
        await owner.PostAsync("/staff/cashier/invoices/" + atDoor.Id + "/pay", payPage, ("key", Key()), ("method_1", "Cash"), ("amount_1", "15.00"));
        (HttpResponseMessage _, string paidIn) = await owner.GetAsync(route);
        Assert.Equal(route + "?done=settled", (await owner.PostAsync(route + "/settle", paidIn, ("handedIn", "15.00"))).Response.Headers.Location?.OriginalString);
    }

    // Owner, 2026-12-03 (legal tools, package 5): a customer's data request is logged, exported, refused while money is owed, then anonymised;
    // the privacy rule closes sign-up until a privacy notice is published.
    [SqlServerFact]
    public async Task DataRequest_Exported_ThenAnonymised_AndSignUpWaitsForThePrivacyNotice()
    {
        Guid tenant = NewTenant("lawco", "Law Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("lawco");
        using CookieClient _owner = owner;
        Guid customerId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsCustomer customer = OperationsCustomer.EnteredByStaff(tenant, "Ana", "Pierre", null, EmailAddress.Create("ana.law@example.com"), "+50937120000", LanguageCode.En,
                "CLAW1", DateTimeOffset.UtcNow);
            context.Customers.Add(customer);
            await context.SaveChangesAsync();
            customerId = customer.Id;
        }

        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/legal/requests");
        Assert.Contains("data-request-log", list, StringComparison.Ordinal);
        Assert.Contains("No single customer matches", WebUtility.HtmlDecode((await owner.PostAsync("/staff/legal/requests", list, ("customer", "nobody@example.com"), ("kind", "Delete"),
            ("received", DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), ("details", "Please delete my data"))).Html), StringComparison.Ordinal);
        string? logged = (await owner.PostAsync("/staff/legal/requests", list, ("customer", "ana.law@example.com"), ("kind", "Delete"),
            ("received", DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), ("details", "Please delete my data"))).Response.Headers.Location?.OriginalString;
        Assert.StartsWith("/staff/legal/requests/", logged, StringComparison.Ordinal);
        string address = logged!.Split('?')[0];

        (HttpResponseMessage _, string request) = await owner.GetAsync(address);
        Assert.Contains("Ana Pierre", request, StringComparison.Ordinal);
        Assert.Contains("data-anonymise", request, StringComparison.Ordinal);
        (HttpResponseMessage zip, string _) = await owner.PostAsync(address + "/export", request);
        Assert.Equal("application/zip", zip.Content.Headers.ContentType?.MediaType);

        // Nothing is open with the customer: no shipment, no money owed, no claim.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Empty(await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsPersonData>().BlockersAsync(customerId, CancellationToken.None));
        }

        Assert.Equal(address + "?done=anonymised", (await owner.PostAsync(address + "/anonymise", request, ("confirm", "yes"))).Response.Headers.Location?.OriginalString);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsCustomer anonymised = await context.Customers.SingleAsync(item => item.Id == customerId);
            Assert.Equal("Removed", anonymised.FirstName);
            Assert.EndsWith("@removed.invalid", anonymised.Email.Value, StringComparison.Ordinal);
            Assert.Equal(string.Empty, anonymised.Phone);
            Assert.Equal(OperationsCustomerStatus.Closed, anonymised.Status);
            Assert.Equal("CLAW1", anonymised.Code);
            Assert.Equal(2, await context.DataRequestEntries.CountAsync());

            // A new company asks for a privacy notice first: no notice, no sign-up.
            Vixly.Operations.Domain.Settings.OperationsTenantSettings? settings = await context.TenantSettings.SingleOrDefaultAsync();

            if (settings is null)
            {
                settings = Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(tenant, DateTimeOffset.UtcNow);
                Assert.True(settings.PrivacyBeforeSignUp);
                context.TenantSettings.Add(settings);
            }
            settings.ChangeLegal(true, 30, DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
            var signUp = await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.UseCases.Customers.SignUpOperationsCustomer.SignUpOperationsCustomerUseCase>()
                .ExecuteAsync(Vixly.Operations.Application.Security.OperationsAuthorizationContext.ForTenant(tenant),
                    new Vixly.Operations.Application.UseCases.Customers.SignUpOperationsCustomer.SignUpOperationsCustomerRequest
                    {
                        Email = "new.customer@example.com", FirstName = "New", LastName = "Customer", Phone = "+50937129999", Language = "en", Password = "A-strong-pass-2026!", PortalSlug = "lawco"
                    }, CancellationToken.None);
            Assert.Equal("ops.legal.signup_closed", signUp.Error?.Code);

            // The staff notice is kept a minute per company; forget it so the next page reads the new rule.
            scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>().Remove("ops.privacy.rule:" + tenant);
        }

        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/legal/settings");
        Assert.Contains("data-privacy-published=\"no\"", settingsPage, StringComparison.Ordinal);
        Assert.Contains("data-privacy-rule=\"closed\"", (await owner.GetAsync("/staff/legal/emails")).Html, StringComparison.Ordinal);
    }

    // Owner, 2026-12-03 (legal package 7a): once a staff notice is published, staff read it before anything else; the Owner does not; the list shows who read it.
    [SqlServerFact]
    public async Task StaffNotice_IsReadOnceAtTheNextPage_TheOwnerIsExempt_AndTheListShowsWho()
    {
        Guid tenant = NewTenant("noticeco", "Notice Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("noticeco");
        using CookieClient _owner = owner;
        using CookieClient staff = await StaffAsync(owner, "noticeco");
        owner.Header("Accept", "text/html");
        staff.Header("Accept", "text/html");

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Guid ownerId = (await context.Users.SingleAsync(user => user.IsOwner)).Id;
            Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsDocument notice = Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsDocument.CreateDraft(tenant,
                Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.StaffNotice, "2026.12", ownerId, DateTimeOffset.UtcNow);
            notice.ChangeText("en", "We record your sign-ins and the changes you make.", "What we record.", DateTimeOffset.UtcNow);
            notice.Publish(ownerId, DateTimeOffset.UtcNow, emailCustomers: true);
            Assert.False(notice.EmailCustomers);
            context.CustomerTermsDocuments.Add(notice);
            await context.SaveChangesAsync();
        }

        // Staff are sent to the notice from any page; the Owner is not.
        HttpResponseMessage gated = (await staff.GetAsync("/staff/account")).Response;
        Assert.Equal(HttpStatusCode.SeeOther, gated.StatusCode);
        Assert.StartsWith("/staff/notice", gated.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.NotEqual(HttpStatusCode.SeeOther, (await owner.GetAsync("/staff/account")).Response.StatusCode);

        (HttpResponseMessage _, string page) = await staff.GetAsync("/staff/notice?returnUrl=%2Fstaff%2Faccount");
        Assert.Contains("data-staff-document=\"StaffNotice\"", page, StringComparison.Ordinal);
        Assert.Contains("We record your sign-ins", page, StringComparison.Ordinal);

        // A link to another site is never followed back.
        Assert.Equal("/staff/notice?returnUrl=%2Fstaff%2Faccount",
            (await staff.PostAsync("/staff/notice/accept", page, ("documentId", System.Text.RegularExpressions.Regex.Match(page, "name=\"documentId\" value=\"(?<id>[^\"]+)\"").Groups["id"].Value),
                ("language", "en"), ("returnUrl", "/staff/account"))).Response.Headers.Location?.OriginalString);
        Assert.Equal("/staff/account", (await staff.GetAsync("/staff/notice?returnUrl=%2Fstaff%2Faccount")).Response.Headers.Location?.OriginalString);
        Assert.Equal("/staff", (await staff.GetAsync("/staff/notice?returnUrl=https%3A%2F%2Fexample.com")).Response.Headers.Location?.OriginalString);
        Assert.NotEqual(HttpStatusCode.SeeOther, (await staff.GetAsync("/staff/account")).Response.StatusCode);

        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/legal/staff-documents");
        Assert.Contains("data-staff-document=\"StaffNotice\"", list, StringComparison.Ordinal);
        Assert.Contains("Read by (1)", list, StringComparison.Ordinal);
        Assert.DoesNotContain("data-staff-document", (await staff.GetAsync("/staff/legal/staff-documents")).Html, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Domain.CustomerTerms.OperationsStaffDocumentAcceptance read =
                await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().StaffDocumentAcceptances.SingleAsync();
            Assert.Equal("2026.12", read.Version);
            Assert.Equal(64, read.Sha256.Length);
        }
    }

    // Owner, 2026-12-03 (keeping data): a new period shows what it removes first; the nightly clean-up anonymises a closed account past it, once a day.
    [SqlServerFact]
    public async Task KeepingData_PreviewedThenSaved_AndTheNightlyCleanUpAnonymisesAClosedAccount()
    {
        Guid tenant = NewTenant("keepco", "Keep Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("keepco");
        using CookieClient _owner = owner;
        Guid customerId;

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsCustomer customer = OperationsCustomer.EnteredByStaff(tenant, "Lia", "Morel", null, EmailAddress.Create("lia.keep@example.com"), "+50937120001", LanguageCode.En,
                "CKEEP1", DateTimeOffset.UtcNow.AddYears(-3));
            customer.ChangeStatus(OperationsCustomerStatus.Closed, "Closed at the customer's request", DateTimeOffset.UtcNow.AddYears(-2));
            context.Customers.Add(customer);

            if (await context.TenantSettings.SingleOrDefaultAsync() is null)
            {
                context.TenantSettings.Add(Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(tenant, DateTimeOffset.UtcNow));
            }

            await context.SaveChangesAsync();
            customerId = customer.Id;
        }

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/legal/retention");
        Assert.Contains("data-retention", page, StringComparison.Ordinal);
        Assert.Contains("data-driver-days=\"7\"", page, StringComparison.Ordinal);
        Assert.DoesNotContain("data-retention-preview", (await owner.PostAsync("/staff/legal/retention", page, ("closedAccounts", "500"))).Html, StringComparison.Ordinal);

        // A first period: the counts come first, nothing saved.
        (HttpResponseMessage _, string preview) = await owner.PostAsync("/staff/legal/retention", page, ("closedAccounts", "12"));
        Assert.Contains("data-retention-preview=\"1\"", preview, StringComparison.Ordinal);
        Assert.Equal("/staff/legal/retention?done=saved",
            (await owner.PostAsync("/staff/legal/retention", preview, ("closedAccounts", "12"), ("confirmed", "true"))).Response.Headers.Location?.OriginalString);

        OperationsRetentionWorker worker = _host.Services.GetRequiredService<OperationsRetentionWorker>();
        Assert.True(await worker.RunAsync(CancellationToken.None) >= 1);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            OperationsCustomer anonymised = await context.Customers.SingleAsync(item => item.Id == customerId);
            Assert.Equal("Removed", anonymised.FirstName);
            Assert.NotNull(anonymised.AnonymisedUtc);
            Assert.Equal("CKEEP1", anonymised.Code);
            Assert.Equal(1, await context.RetentionRuns.CountAsync());
        }

        // Once a day per company: the next tick finds nothing to do for it.
        await worker.RunAsync(CancellationToken.None);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().RetentionRuns.CountAsync());
        }

        Assert.Contains("data-retention-runs", (await owner.GetAsync("/staff/legal/retention")).Html, StringComparison.Ordinal);
    }

    // Owner, 2026-12-03 (legal tools, package 2): a company sends from its own mail server; while it fails, its emails wait and its administrators are told.
    [SqlServerFact]
    public async Task CompanyMail_TestedThenUsed_HeldWhileFailing_AndSentAgain()
    {
        Guid tenant = NewTenant("mailco", "Mail Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("mailco");
        using CookieClient _owner = owner;

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/settings/email");
        Assert.Contains("default sending address", WebUtility.HtmlDecode(page), StringComparison.Ordinal);
        Assert.Contains("send from your own domain", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/email", page, ("fromAddress", "notices@vixly.ltd"),
            ("host", "mail.mailco.test"), ("port", "587"), ("useTls", "true"), ("userName", "notices@mailco.test"), ("password", "Secret-123"))).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/settings/email?done=saved", (await owner.PostAsync("/staff/settings/email", page, ("fromAddress", "notices@mailco.test"), ("fromName", "Mail Co"),
            ("host", "mail.mailco.test"), ("port", "587"), ("useTls", "true"), ("userName", "notices@mailco.test"), ("password", "Secret-123"))).Response.Headers.Location?.OriginalString);

        (HttpResponseMessage _, string saved) = await owner.GetAsync("/staff/settings/email");
        Assert.Contains("v=spf1 include:mail.example -all", saved, StringComparison.Ordinal);
        Assert.DoesNotContain("Secret-123", saved, StringComparison.Ordinal);
        Assert.Contains("data-email-state=\"Testing\"", saved, StringComparison.Ordinal);

        // A failed test shows the server's answer and changes nothing; a passing one puts the server in use.
        _host.MailServer.Failure = "5.7.8 Authentication failed";
        Assert.Contains("5.7.8 Authentication failed", WebUtility.HtmlDecode((await owner.PostAsync("/staff/settings/email/test", saved)).Html), StringComparison.Ordinal);
        _host.MailServer.Failure = null;
        Assert.Equal("/staff/settings/email?done=tested", (await owner.PostAsync("/staff/settings/email/test", saved)).Response.Headers.Location?.OriginalString);
        Assert.Single(_host.MailServer.Tests);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Mail.OperationsCompanyMail mail = await context.CompanyMails.SingleAsync();
            Assert.Equal(Vixly.Operations.Domain.Mail.OperationsCompanyMailState.On, mail.State);
            Assert.DoesNotContain("Secret-123", mail.PasswordProtected, StringComparison.Ordinal);

            // The server fails with an email to send.
            context.HeldEmails.Add(Vixly.Operations.Domain.Mail.OperationsHeldEmail.Hold(tenant, "ready_for_pickup", "ana@example.com", "Ana", "Mail Co", "en", "Ready", "Body", null,
                new[] { "Footer" }, null, null, TimeSpan.FromDays(7), DateTimeOffset.UtcNow));
            Assert.True(mail.Failed("Connection refused", DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
        }

        (HttpResponseMessage _, string failing) = await owner.GetAsync("/staff/settings/email");
        Assert.Contains("data-email-problem", failing, StringComparison.Ordinal);
        Assert.Contains("Connection refused", WebUtility.HtmlDecode(failing), StringComparison.Ordinal);
        Assert.Contains("1 email(s) waiting", WebUtility.HtmlDecode(failing), StringComparison.Ordinal);

        // Still failing: the email waits, the administrators are told once; working again: it goes and the server is in use.
        _host.MailServer.Failure = "Connection refused";
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Equal(0, await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Mail.OperationsHeldMailDesk>().RunAsync(tenant, "mailco",
                DateTimeOffset.UtcNow.AddMinutes(20), CancellationToken.None));
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(1, await context.OutboxMessages.CountAsync(item => item.TenantId == tenant && item.Type == Vixly.Operations.Application.Mail.OperationsMailProblemNotice.MessageType));
        }

        _host.MailServer.Failure = null;
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.Mail.OperationsHeldMailDesk>().RunAsync(tenant, "mailco",
                DateTimeOffset.UtcNow.AddMinutes(40), CancellationToken.None));
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(Vixly.Operations.Domain.Mail.OperationsCompanyMailState.On, (await context.CompanyMails.AsNoTracking().SingleAsync()).State);
            Assert.Equal(Vixly.Operations.Domain.Mail.OperationsHeldEmailStatus.Sent, (await context.HeldEmails.AsNoTracking().SingleAsync()).Status);
        }

        Assert.Equal(("ana@example.com", "mail.mailco.test"), (_host.MailServer.Sent.Single().To, _host.MailServer.Sent.Single().Server));

        // Turned off: the default address again.
        (HttpResponseMessage _, string on) = await owner.GetAsync("/staff/settings/email");
        Assert.Equal("/staff/settings/email?done=off", (await owner.PostAsync("/staff/settings/email/off", on)).Response.Headers.Location?.OriginalString);
        Assert.Contains("data-email-state=\"Off\"", (await owner.GetAsync("/staff/settings/email")).Html, StringComparison.Ordinal);
    }

    private async Task<Vixly.Operations.Domain.Collections.OperationsCollectionRequest> PickupRowAsync(Guid tenant, Guid requestId)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().CollectionRequests.AsNoTracking().SingleAsync(item => item.Id == requestId);
    }

    private async Task<Vixly.Operations.Domain.Delivery.OperationsDeliveryRoute> RouteRowAsync(Guid tenant, Guid routeId)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().DeliveryRoutes.AsNoTracking().SingleAsync(item => item.Id == routeId);
    }

    // Owner, 2026-11-07: the release version on the staff menu and the health check, never on the company's website; every stylesheet and script
    // address carries a fingerprint of its content, never a date typed by hand.
    [SqlServerFact]
    public async Task Pages_ShowTheVersionToStaff_AndFingerprintTheirStylesheets()
    {
        NewTenant("versionco", "Version Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("versionco");
        using CookieClient _owner = owner;

        string staff = WebUtility.HtmlDecode((await owner.GetAsync("/staff")).Html);
        Assert.Contains("Version " + Vixly.Shared.Hosting.VixlyVersion.Current, staff, StringComparison.Ordinal);
        // The page takes each address from the shared helper (whose fingerprint VixlyAssetUrlsTests proves; this test host has no wwwroot).
        Vixly.Shared.Hosting.Assets.VixlyAssetUrls assets = _host.Services.GetRequiredService<Vixly.Shared.Hosting.Assets.VixlyAssetUrls>();
        Assert.Contains("href=\"" + assets.Url("/css/ops-editor.css") + "\"", staff, StringComparison.Ordinal);
        Assert.DoesNotMatch("\\?v=20[0-9]{6}", staff);

        (HttpResponseMessage live, string body) = await owner.GetAsync("/health/live");
        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal("Healthy " + Vixly.Shared.Hosting.VixlyVersion.Current, body);

        string site = (await owner.GetAsync("/en")).Html;
        Assert.Contains("href=\"" + assets.Url("/css/tenant-site.css") + "\"", site, StringComparison.Ordinal);
        Assert.DoesNotMatch("\\?v=20[0-9]{6}", site);
        Assert.DoesNotContain(Vixly.Shared.Hosting.VixlyVersion.Current, site, StringComparison.Ordinal);
    }

    // A person invited with a new role given at one warehouse (owner, 2026-11-07: where you work is what you see).
    private async Task<CookieClient> PersonAtAsync(CookieClient owner, string slug, string roleName, string mailbox, Guid warehouse, params string[] permissions)
    {
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", form, new[] { ("name", roleName) }.Concat(permissions.Select(permission => ("permissions", permission))).ToArray());
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">" + Regex.Escape(roleName) + "</option>").Groups["id"].Value;
        await owner.PostAsync("/staff/people/invite", people, ("fullName", roleName + " Person"), ("email", mailbox + "@" + slug + ".example"), ("language", "en"), ("roleId", role),
            ("scope", "warehouse:" + warehouse));
        string link = _host.Mailer.Invitations.Last().Link;
        CookieClient person = _host.Browser(slug + ".techcrafters.ltd");
        await person.AcceptInvitationAsync(link, Password);
        await EnrolAsync(person);
        return person;
    }

    private async Task<string> DispatchNumberAsync(Guid tenant, Guid dispatch)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Dispatches.AsNoTracking().Where(item => item.Id == dispatch).Select(item => item.Number).SingleAsync();
    }

    // The Les Cayes hub serves Jérémie and Miragoâne; the Cap-Haïtien hub serves Gonaïves.
    private async Task<(Guid Cayes, Guid Miragoane, Guid Jeremie, Guid Gonaives)> HubAreasAsync(Guid tenant)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
        DateTimeOffset now = DateTimeOffset.UtcNow.AddMinutes(-1);
        OperationsBranch haiti = OperationsBranch.Create(tenant, new OperationsLocationDetails("HT", "Haiti", OperationsPostalAddress.Create("1 Rue", null, "Les Cayes", null, null, "HT"),
            null, null, null, true), "HT", OperationsBranchLegal.None, now);
        OperationsWarehouse Place(string code, string name, OperationsWarehouseRoles roles) => OperationsWarehouse.Create(tenant, haiti.Id, new OperationsLocationDetails(code, name,
            OperationsPostalAddress.Create("1 Rue", null, name, null, null, "HT"), null, null, null, true), roles, false, now);
        OperationsWarehouse cayes = Place("CAY", "Les Cayes", OperationsWarehouseRoles.DispatchHub | OperationsWarehouseRoles.PickupPoint);
        OperationsWarehouse cap = Place("CAP", "Cap-Haïtien", OperationsWarehouseRoles.DispatchHub | OperationsWarehouseRoles.PickupPoint);
        OperationsWarehouse miragoane = Place("MIR", "Miragoâne", OperationsWarehouseRoles.PickupPoint);
        OperationsWarehouse jeremie = Place("JER", "Jérémie", OperationsWarehouseRoles.PickupPoint);
        OperationsWarehouse gonaives = Place("GON", "Gonaïves", OperationsWarehouseRoles.PickupPoint);

        foreach ((OperationsWarehouse town, OperationsWarehouse hub) in new[] { (miragoane, cayes), (jeremie, cayes), (gonaives, cap) })
        {
            town.ChangeDestination(new OperationsDestinationTerms(false, hub.Id, OperationsDestinationOperator.Company, null, null, null, null), now);
        }

        Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup air = Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup.Create(tenant, "air_standard", now);
        air.Change(true, null, 1, 5, 5000m, true, now);
        context.AddRange(haiti, cayes, cap, miragoane, jeremie, gonaives, air);
        context.Add(Vixly.Operations.Domain.Charges.OperationsRateCard.Create(tenant, "air_standard", null, null, null, Vixly.Operations.Domain.Charges.OperationsCustomsPolicy.TransportOnly,
            new Vixly.Operations.Domain.Charges.OperationsRatePrices(new[] { new Vixly.Operations.Domain.Charges.OperationsRateBand(0, Vixly.Operations.Domain.Charges.OperationsBandKind.PerUnit, 3m) },
                Array.Empty<Vixly.Operations.Domain.Charges.OperationsRateItem>(), null, null, null), null, now));
        await context.SaveChangesAsync();
        return (cayes.Id, miragoane.Id, jeremie.Id, gonaives.Id);
    }

    // A dispatch from a warehouse to the destination with the bundle and one truck leg, closed and departed.
    private static async Task<string> SentAsync(CookieClient owner, Guid from, Guid destination, string bundleNumber)
    {
        (HttpResponseMessage _, string desk) = await owner.GetAsync("/staff/dispatches");
        string dispatchPath = Regex.Match((await owner.PostAsync("/staff/dispatches", desk, ("key", Key()), ("warehouse", from.ToString()), ("destination", "w:" + destination.ToString("N")),
            ("service", "air_standard"))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/dispatches/[0-9a-f-]{36}").Value;
        Assert.NotEmpty(dispatchPath);
        (HttpResponseMessage _, string page) = await owner.GetAsync(dispatchPath);
        Assert.Equal(dispatchPath + "?done=bundle", (await owner.PostAsync(dispatchPath + "/bundles", page, ("number", bundleNumber))).Response.Headers.Location?.OriginalString);
        await owner.PostAsync(dispatchPath + "/legs", page, ("key", Key()), ("kind", "Ground"), ("from", "MIA"), ("to", "PAP"), ("driver", "Paul"));
        Assert.Equal(dispatchPath + "?done=closed", (await owner.PostAsync(dispatchPath + "/close", page)).Response.Headers.Location?.OriginalString);
        Guid leg;
        string html = (await owner.GetAsync(dispatchPath)).Html;
        leg = Guid.Parse(Regex.Match(html, dispatchPath + "/legs/(?<leg>[0-9a-f-]{36})/depart").Groups["leg"].Value);
        Assert.Equal(dispatchPath + "?done=departed", (await owner.PostAsync(dispatchPath + "/legs/" + leg + "/depart", page)).Response.Headers.Location?.OriginalString);
        return dispatchPath;
    }

    private async Task<OperationsShipment> ShipmentRowAsync(Guid tenant, Guid shipmentId)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Shipments.AsNoTracking().SingleAsync(item => item.Id == shipmentId);
    }

    private async Task<OperationsParcel> ParcelRowAsync(Guid tenant, Guid parcelId)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Parcels.AsNoTracking().SingleAsync(item => item.Id == parcelId);
    }

    private async Task<Vixly.Operations.Domain.Dispatch.OperationsDispatch> DispatchRowAsync(Guid tenant, Guid dispatchId)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().Dispatches.AsNoTracking().SingleAsync(item => item.Id == dispatchId);
    }

    private async Task<List<OperationsArrivalDiscrepancy>> DiscrepanciesAsync(Guid tenant)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().ArrivalDiscrepancies.AsNoTracking().ToListAsync();
    }

    private async Task<int> OutboxCountAsync(Guid tenant, string type)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        return await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().OutboxMessages.AsNoTracking().CountAsync(item => item.Type == type && item.TenantId == tenant);
    }

    // Slice 12B (owner H-4): the phone sends each stop to /sync, now or later. Sent without a signal, a code that is not accepted keeps the stop (marked for the desk);
    // sent at once, it is refused as before. The phone's time is kept within the route's start and now; a resend changes nothing.
    [SqlServerFact]
    public async Task Driver_SendsStopsFromThePhone_LaterWithoutASignal_TheCodeIsMarkedNotRefused()
    {
        Guid tenant = NewTenant("offlineco", "Offline Co");
        (CookieClient owner, string _) = await OwnerWithKeyAsync("offlineco");
        using CookieClient _owner = owner;
        Guid origin = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.offline@example.com");
        (Guid destination, Guid _) = await DestinationsAsync(tenant, clearsCustoms: false, withHub: false, deliversHome: true);
        (Guid first, List<OperationsParcel> firstParcels, string firstBundle) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, home: true);
        (Guid second, List<OperationsParcel> secondParcels, string secondBundle) = await BundledShipmentAsync(tenant, owner, ana, origin, destination, 1, home: true);

        foreach ((string bundle, OperationsParcel parcel) in new[] { (firstBundle, firstParcels[0]), (secondBundle, secondParcels[0]) })
        {
            string dispatchPath = await SentAsync(owner, origin, destination, bundle);
            string arrival = "/staff/arrivals/" + dispatchPath[^36..];
            (HttpResponseMessage _, string arrivalPage) = await owner.GetAsync(arrival + "?warehouse=" + destination);
            await owner.PostAsync(arrival + "/scan", arrivalPage, ("warehouse", destination.ToString()), ("code", parcel.Number!));
        }

        (HttpResponseMessage _, string settingsPage) = await owner.GetAsync("/staff/settings/delivery");
        await owner.PostAsync("/staff/settings/delivery", settingsPage, ("recording", "Phone"), ("tries", "2"), ("afterFailed", "WaitForPickup"), ("proofs", "Code"), ("emails", "true"));
        (HttpResponseMessage _, string nearbyPage) = await owner.GetAsync("/staff/settings/delivery");
        Assert.Contains("data-driver-nearby", nearbyPage, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, (await owner.PostAsync("/staff/settings/delivery/nearby", nearbyPage, ("on", "true"), ("minutes", "1"), ("channel", "Email"))).Response.StatusCode);
        Assert.Equal("/staff/settings/delivery?done=1#nearby", (await owner.PostAsync("/staff/settings/delivery/nearby", nearbyPage, ("on", "true"), ("minutes", "6"), ("channel", "Email")))
            .Response.Headers.Location?.OriginalString);
        using CookieClient driver = await PersonAsync(owner, "offlineco", "Driver", "driver.offline", "ops.delivery.drive");
        (HttpResponseMessage _, string deskPage) = await owner.GetAsync("/staff/delivery?warehouse=" + destination);
        string driverId = Regex.Match(deskPage, "<option value=\"(?<id>[0-9a-f-]{36})\">Driver Person</option>").Groups["id"].Value;
        string today = Regex.Match(deskPage, "name=\"date\"[^>]*value=\"(?<day>[0-9-]{10})\"").Groups["day"].Value;
        string route = Regex.Match((await owner.PostAsync("/staff/delivery", deskPage, ("warehouse", destination.ToString()), ("key", Key()), ("date", today), ("driver", driverId),
            ("shipments", first.ToString()), ("shipments", second.ToString()))).Response.Headers.Location?.OriginalString ?? string.Empty, "^/staff/delivery/routes/[0-9a-f-]{36}").Value;
        // Driver app (2026-12-10, section 13.3): the named driver is told by push (written with the plan); the driver's phone registers and forgets its token.
        (HttpResponseMessage _, string drivePage) = await driver.GetAsync("/staff/drive");
        Assert.Contains("\"ok\":true", (await driver.PostAsync("/staff/app/push", drivePage, ("token", "fcm-test-token:1"), ("platform", "android"))).Html, StringComparison.Ordinal);
        Assert.Contains("\"ok\":false", (await owner.PostAsync("/staff/app/push", (await owner.GetAsync("/staff/drive")).Html, ("token", "has space"))).Html, StringComparison.Ordinal);
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Assert.Equal(1, await context.PushTokens.CountAsync(item => item.Token == "fcm-test-token:1"));
            Assert.Equal(1, await context.OutboxMessages.CountAsync(item => item.TenantId == tenant
                && item.Type == Vixly.Operations.Application.Notifications.OperationsDriverPushNotice.MessageType && item.Payload.Contains("assigned")));
        }

        Assert.Contains("\"ok\":true", (await driver.PostAsync("/staff/app/push/forget", drivePage, ("token", "fcm-test-token:1"))).Html, StringComparison.Ordinal);
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Equal(0, await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().PushTokens.CountAsync());
        }

        // Driver and customer apps (2026-12-10): with no map service key, Order the route keeps the stops; the planner places one by hand, the route uses it.
        (HttpResponseMessage _, string plannedPage) = await owner.GetAsync(route);
        Assert.Contains("value=\"order\"", plannedPage, StringComparison.Ordinal);
        Assert.Contains("Not on the map yet", plannedPage, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Redirect, (await owner.PostAsync(route + "/stops", plannedPage, ("action", "order"))).Response.StatusCode);
        string placeLink = Regex.Match(plannedPage, route + "/stops/(?<id>[0-9a-f-]{36})/place").Value;
        Assert.NotEmpty(placeLink);
        Assert.DoesNotContain("/place\"", (await driver.GetAsync(route)).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await driver.GetAsync(placeLink)).Response.StatusCode);
        (HttpResponseMessage _, string placePage) = await owner.GetAsync(placeLink);
        Assert.Contains("name=\"latitude\"", placePage, StringComparison.Ordinal);
        Assert.Contains("That place is not on the map", (await owner.PostAsync(placeLink, placePage, ("latitude", "95"), ("longitude", "-72.3"))).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Redirect, (await owner.PostAsync(placeLink, placePage, ("latitude", "18.5401"), ("longitude", "-72.3361"))).Response.StatusCode);
        Assert.Contains("destination=18.5401,-72.3361", (await owner.GetAsync(route)).Html, StringComparison.Ordinal);
        (HttpResponseMessage _, string routePage) = await driver.GetAsync(route);
        await driver.PostAsync(route + "/start", routePage);
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            IOperationsOutboxHandler handler = scope.ServiceProvider.GetServices<IOperationsOutboxHandler>()
                .Single(item => item.MessageType == Vixly.Operations.Application.Delivery.OperationsOutForDeliveryNotice.MessageType);

            foreach (OperationsOutboxMessage message in await context.OutboxMessages.AsNoTracking()
                .Where(item => item.TenantId == tenant && item.Type == Vixly.Operations.Application.Delivery.OperationsOutForDeliveryNotice.MessageType).ToListAsync())
            {
                await handler.HandleAsync(message, CancellationToken.None);
            }
        }

        // Slice 12C (owner H-5): the notice carries a private link for the day; the driver's phone sends its position, the map reads it; nobody else's position is kept.
        Assert.All(_host.CustomerMailer.Sent.Where(item => item.Kind == OperationsCustomerMailKind.OutForDeliveryCode), mail => Assert.Contains("/customer/track/", mail.Link, StringComparison.Ordinal));
        string link = _host.CustomerMailer.Sent.Last(item => item.Kind == OperationsCustomerMailKind.OutForDeliveryCode).Link;
        (HttpResponseMessage _, string mapPage) = await driver.GetAsync(route);
        Assert.Contains("ops-drive-location.js", mapPage, StringComparison.Ordinal);
        Assert.Contains("\"ok\":true", (await driver.PostAsync(route + "/position", mapPage, ("lat", "18.539300"), ("lng", "-72.335000"), ("accuracy", "12"))).Html, StringComparison.Ordinal);
        Assert.Contains("\"stop\":true", (await owner.PostAsync(route + "/position", (await owner.GetAsync(route)).Html, ("lat", "1"), ("lng", "1"))).Html, StringComparison.Ordinal);
        (HttpResponseMessage _, string map) = await owner.GetAsync(route + "/map");
        Assert.Contains("18.5393", map, StringComparison.Ordinal);

        // Driver and customer apps (2026-12-10, section 4.3): the driver's position near the placed stop tells its customer once, with a link that shows the minutes.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            List<OperationsOutboxMessage> nearby = await context.OutboxMessages.AsNoTracking()
                .Where(item => item.TenantId == tenant && item.Type == Vixly.Operations.Application.Delivery.OperationsDriverNearbyNotice.MessageType).ToListAsync();
            Assert.Single(nearby);
            IOperationsOutboxHandler handler = scope.ServiceProvider.GetServices<IOperationsOutboxHandler>()
                .Single(item => item.MessageType == Vixly.Operations.Application.Delivery.OperationsDriverNearbyNotice.MessageType);
            await handler.HandleAsync(nearby[0], CancellationToken.None);
        }

        string nearLink = Assert.Single(_host.CustomerMailer.Sent, item => item.Kind == OperationsCustomerMailKind.DriverNearby).Link;
        Assert.Contains("/customer/track/", nearLink, StringComparison.Ordinal);
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Application.UseCases.Customers.GetOperationsTrackedDelivery.GetOperationsTrackedDeliveryResponse near = await scope.ServiceProvider
                .GetRequiredService<Vixly.Operations.Application.UseCases.Customers.GetOperationsTrackedDelivery.GetOperationsTrackedDeliveryUseCase>()
                .ExecuteAsync(Vixly.Operations.Application.Security.OperationsAuthorizationContext.ForTenant(tenant),
                    new Vixly.Operations.Application.UseCases.Customers.GetOperationsTrackedDelivery.GetOperationsTrackedDeliveryRequest { Token = nearLink[(nearLink.IndexOf("/track/", StringComparison.Ordinal) + 7)..] },
                    CancellationToken.None);
            Assert.True(near.Succeeded);
            Assert.InRange(near.Driver!.MinutesAway ?? -1, 0, 5);
        }

        (HttpResponseMessage _, string again) = await driver.GetAsync(route);
        await Task.Delay(TimeSpan.FromSeconds(11));
        await driver.PostAsync(route + "/position", again, ("lat", "18.539400"), ("lng", "-72.335100"), ("accuracy", "10"));
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<OperationsDbContext>().OutboxMessages
                .CountAsync(item => item.TenantId == tenant && item.Type == Vixly.Operations.Application.Delivery.OperationsDriverNearbyNotice.MessageType));
        }
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Application.UseCases.Customers.GetOperationsTrackedDelivery.GetOperationsTrackedDeliveryResponse tracked = await scope.ServiceProvider
                .GetRequiredService<Vixly.Operations.Application.UseCases.Customers.GetOperationsTrackedDelivery.GetOperationsTrackedDeliveryUseCase>()
                .ExecuteAsync(Vixly.Operations.Application.Security.OperationsAuthorizationContext.ForTenant(tenant),
                    new Vixly.Operations.Application.UseCases.Customers.GetOperationsTrackedDelivery.GetOperationsTrackedDeliveryRequest { Token = link[(link.IndexOf("/track/", StringComparison.Ordinal) + 7)..] },
                    CancellationToken.None);
            Assert.True(tracked.Succeeded);
            Assert.False(tracked.Driver!.Delivered);
            Assert.True(tracked.Driver.StopsAway is 0 or 1);
            Assert.False((await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Application.UseCases.Customers.GetOperationsTrackedDelivery.GetOperationsTrackedDeliveryUseCase>()
                .ExecuteAsync(Vixly.Operations.Application.Security.OperationsAuthorizationContext.ForTenant(tenant),
                    new Vixly.Operations.Application.UseCases.Customers.GetOperationsTrackedDelivery.GetOperationsTrackedDeliveryRequest { Token = "not-a-link" }, CancellationToken.None)).Succeeded);
        }

        // The phone's page carries the stops' texts and script.
        (HttpResponseMessage _, string outPage) = await driver.GetAsync(route);
        Assert.Contains("data-drive-text", outPage, StringComparison.Ordinal);
        Assert.Contains("/js/ops-drive.js", outPage, StringComparison.Ordinal);
        Assert.Contains("/js/ops-drive.js", (await driver.GetAsync("/staff/drive")).Html, StringComparison.Ordinal);
        List<string> stops = Regex.Matches(outPage, route + "/stops/(?<id>[0-9a-f-]{36})\"").Select(match => match.Groups["id"].Value).Distinct().ToList();
        Assert.Equal(2, stops.Count);

        // Sent at once with a wrong code: refused, as on the page.
        (HttpResponseMessage _, string refused) = await driver.PostAsync(route + "/stops/" + stops[0] + "/sync", outPage, ("outcome", "delivered"), ("receiver", "Jean Baptiste"),
            ("code", "000000"), ("queued", "0"));
        Assert.Contains("\"ok\":false", refused, StringComparison.Ordinal);

        // Sent later, recorded without a signal: kept, marked, at the time of the route's start (the phone's clock was wrong).
        (string, string)[] later = { ("outcome", "delivered"), ("receiver", "Jean Baptiste"), ("code", "000000"), ("queued", "1"), ("happenedUtc", "2000-01-01T00:00:00Z") };
        Assert.Contains("\"ok\":true", (await driver.PostAsync(route + "/stops/" + stops[0] + "/sync", outPage, later)).Html, StringComparison.Ordinal);
        Assert.Contains("\"ok\":true", (await driver.PostAsync(route + "/stops/" + stops[0] + "/sync", outPage, later)).Html, StringComparison.Ordinal);

        // The other with the right code, at once: checked.
        string code = _host.CustomerMailer.Sent.Last(item => item.Kind == OperationsCustomerMailKind.OutForDeliveryCode && item.Extra["shipment"].Length > 0
            && item.Extra["shipment"] != _host.CustomerMailer.Sent.First(mail => mail.Kind == OperationsCustomerMailKind.OutForDeliveryCode).Extra["shipment"]).Extra["code"];
        string firstCode = _host.CustomerMailer.Sent.First(item => item.Kind == OperationsCustomerMailKind.OutForDeliveryCode).Extra["code"];
        (HttpResponseMessage _, string other) = await driver.PostAsync(route + "/stops/" + stops[1] + "/sync", outPage, ("outcome", "delivered"), ("receiver", "Marie Joseph"),
            ("code", code), ("queued", "0"));
        if (!other.Contains("\"ok\":true", StringComparison.Ordinal))
        {
            other = (await driver.PostAsync(route + "/stops/" + stops[1] + "/sync", outPage, ("outcome", "delivered"), ("receiver", "Marie Joseph"), ("code", firstCode), ("queued", "0"))).Html;
        }

        Assert.Contains("\"ok\":true", other, StringComparison.Ordinal);

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsDbContext context = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
            Vixly.Operations.Domain.Delivery.OperationsDeliveryRoute row = await context.DeliveryRoutes.AsNoTracking().SingleAsync();
            List<Vixly.Operations.Domain.Delivery.OperationsDeliveryStop> done = await context.DeliveryStops.AsNoTracking().ToListAsync();
            Vixly.Operations.Domain.Delivery.OperationsDeliveryStop marked = done.Single(item => item.Id == Guid.Parse(stops[0]));
            Assert.True(marked.CodeUnconfirmed);
            Assert.False(marked.CodeChecked);
            Assert.Equal(row.StartedUtc, marked.DoneUtc);
            Vixly.Operations.Domain.Delivery.OperationsDeliveryStop checkedStop = done.Single(item => item.Id == Guid.Parse(stops[1]));
            Assert.True(checkedStop.CodeChecked);
            Assert.False(checkedStop.CodeUnconfirmed);
        }

        Assert.Contains("Code not confirmed", (await owner.GetAsync(route)).Html, StringComparison.Ordinal);
    }

    // Slice 12D (owner H-7): the basic shelf count: found, missing, recorded elsewhere (moved here from the count), unknown; the camera is allowed on the station pages.
    // Slice 12E (owner H-6): a phone joins with its one-time code, saves its portable printer, and only that phone gets its labels.
    [SqlServerFact]
    public async Task ShelfCount_FindsWhatIsMissingAndMisplaced_AndAPhonePrintsOnItsOwnPrinterOnly()
    {
        Guid tenant = NewTenant("countco", "Count Co");
        using CookieClient owner = await OwnerAsync("countco");
        Guid warehouse = await WarehouseAsync(tenant);
        (Guid ana, string _) = await CustomerAsync(tenant, "ana.count@example.com");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456790", "Shoes");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456791", "Books");
        await PreAlertAsync(tenant, ana, "1Z999AA10123456792", "Toys");
        (string station, Guid delivery) = await OpenAsync(owner, warehouse, "UPS");
        string first = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456790")).GetProperty("number").GetString()!;
        string second = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456791")).GetProperty("number").GetString()!;
        string third = (await ScanOkAsync(owner, station, delivery, "1Z999AA10123456792")).GetProperty("number").GetString()!;
        (HttpResponseMessage _, string shelves) = await owner.GetAsync("/staff/locations/warehouse/" + warehouse + "/storage");
        await owner.PostAsync("/staff/locations/warehouse/" + warehouse + "/storage", shelves, ("code", "C-01"), ("zone", "storage"));
        (HttpResponseMessage _, string move) = await owner.GetAsync("/staff/parcels/move");

        foreach (string parcel in new[] { first, second })
        {
            await owner.PostAsync("/staff/parcels/move", move, ("package", parcel), ("shelf", "C-01"), ("key", NewKey()));
        }

        // Start by scanning the shelf; the page may use the camera.
        (HttpResponseMessage listed, string countsPage) = await owner.GetAsync("/staff/parcels/shelf-counts");
        Assert.Contains("camera=(self)", string.Join(";", listed.Headers.GetValues("Permissions-Policy")), StringComparison.Ordinal);
        Assert.Contains("ops-camera-field.js", countsPage, StringComparison.Ordinal);
        Assert.Contains("No active shelf has this code", (await owner.PostAsync("/staff/parcels/shelf-counts/", countsPage, ("shelf", "Z-99"))).Html, StringComparison.Ordinal);
        (HttpResponseMessage started, string _) = await owner.PostAsync("/staff/parcels/shelf-counts/", countsPage, ("shelf", "c-01"));
        string count = started.Headers.Location!.OriginalString;
        Assert.Matches("^/staff/parcels/shelf-counts/[0-9a-f-]{36}$", count);
        Assert.Equal(count, (await owner.PostAsync("/staff/parcels/shelf-counts/", countsPage, ("shelf", "C-01"))).Response.Headers.Location?.OriginalString);

        // Scan: the first, the first again, the third (on hand, no shelf) and a code that is no parcel; the second is not found.
        (HttpResponseMessage _, string open) = await owner.GetAsync(count);
        Assert.Contains("the records put 2 parcel(s) on this shelf", open, StringComparison.Ordinal);
        Assert.Equal(count + "?done=scanned", (await owner.PostAsync(count + "/scan", open, ("code", "]C0" + first.ToLowerInvariant()))).Response.Headers.Location?.OriginalString);
        Assert.Equal(count + "?done=again", (await owner.PostAsync(count + "/scan", open, ("code", first))).Response.Headers.Location?.OriginalString);
        await owner.PostAsync(count + "/scan", open, ("code", third));
        await owner.PostAsync(count + "/scan", open, ("code", "NOPE123"));
        Assert.Equal(count + "?done=finished", (await owner.PostAsync(count + "/finish", open)).Response.Headers.Location?.OriginalString);

        (HttpResponseMessage _, string done) = await owner.GetAsync(count);
        Assert.Contains("1 found, 1 missing, 1 recorded elsewhere, 1 unknown", done, StringComparison.Ordinal);
        Assert.Matches("data-list=\"missing\">(?:(?!</ul>).)*" + second, done);
        Assert.Matches("data-list=\"extra\">(?:(?!</ul>).)*" + third, done);
        Assert.Matches("data-list=\"unknown\">(?:(?!</ul>).)*NOPE123", done);
        Assert.Contains("This count is already finished.", (await owner.PostAsync(count + "/scan", done, ("code", second))).Html, StringComparison.Ordinal);

        // Move the misplaced one here: it is now on the shelf.
        Assert.Equal(count + "?done=moved", (await owner.PostAsync(count + "/move", done, ("parcel", third))).Response.Headers.Location?.OriginalString);
        Assert.Contains(">" + third + "<", (await owner.GetAsync("/staff/parcels/on-hand?zone=storage")).Html, StringComparison.Ordinal);

        // A phone joins with the one-time code shown on the Printers page; the code works once.
        string printers = "/staff/locations/warehouse/" + warehouse + "/printers";
        (HttpResponseMessage _, string printersPage) = await owner.GetAsync(printers);
        (HttpResponseMessage _, string paired) = await owner.PostAsync(printers + "/agents/phone", printersPage, ("name", "Paul phone"));
        string code = Regex.Match(paired, "data-pairing-code>(?<code>[A-Z2-9]{4}-[A-Z2-9]{4}-[A-Z2-9]{4})<").Groups["code"].Value;
        Assert.NotEmpty(code);
        Assert.Contains("data:image/svg+xml;base64,", paired, StringComparison.Ordinal);
        using HttpClient anonymous = Agent("countco", "none");
        HttpResponseMessage joined = await anonymous.PostAsJsonAsync("/agent/v1/pair", new PhonePairBody(code.ToLowerInvariant().Replace("-", string.Empty, StringComparison.Ordinal), "Pixel 8"));
        Assert.Equal(HttpStatusCode.OK, joined.StatusCode);
        PhonePairDto phone = (await joined.Content.ReadFromJsonAsync<PhonePairDto>())!;
        Assert.Equal(HttpStatusCode.BadRequest, (await anonymous.PostAsJsonAsync("/agent/v1/pair", new PhonePairBody(code, "Other"))).StatusCode);

        // It saves the printer next to it; the desk sees it and may choose it, but cannot change it.
        using HttpClient app = Agent("countco", phone.Key);
        HttpResponseMessage savedPrinter = await app.PostAsJsonAsync("/agent/v1/printers", new PhonePrinterBody("ZQ520", "AC:3F:A4:12:34:56", 203, "id", true));
        Assert.Equal(HttpStatusCode.OK, savedPrinter.StatusCode);
        Guid portable = (await savedPrinter.Content.ReadFromJsonAsync<PhonePrinterDto>())!.PrinterId;
        Assert.Equal(portable, (await (await app.PostAsJsonAsync("/agent/v1/printers", new PhonePrinterBody("ZQ520 dock", "AC:3F:A4:12:34:56", 203, "id", true))).Content
            .ReadFromJsonAsync<PhonePrinterDto>())!.PrinterId);
        (HttpResponseMessage _, string withPhone) = await owner.GetAsync(printers);
        Assert.Contains("data-phone-printer", withPhone, StringComparison.Ordinal);
        Assert.Contains("Paul phone · Pixel 8", withPhone, StringComparison.Ordinal);

        // Its labels go to that phone only, as Bluetooth jobs; a computer's print program never gets them.
        (HttpResponseMessage _, string desk) = await owner.PostAsync(printers + "/agents", withPhone, ("name", "Dock PC"));
        using HttpClient computer = Agent("countco", Regex.Match(desk, "<code[^>]*>(?<key>vxpa\\.[^<]+)</code>").Groups["key"].Value);
        Assert.Equal(printers + "?done=tested", (await owner.PostAsync(printers + "/" + portable + "/test", withPhone)).Response.Headers.Location?.OriginalString);
        Assert.Empty(await JobsAsync(computer));
        PrintJobDto job = Assert.Single(await JobsAsync(app));
        Assert.Equal(("bluetooth", "AC:3F:A4:12:34:56"), (job.Connection, job.Address));
        Assert.Equal(HttpStatusCode.Unauthorized, (await computer.PostAsJsonAsync("/agent/v1/printers", new PhonePrinterBody("X", "AA:BB", 203, "id", true))).StatusCode);
    }
}
