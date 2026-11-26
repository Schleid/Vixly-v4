using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OtpNet;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Web.Hosting;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsCustomerHttpTests.cs
//
// PURPOSE:
// Proves the staff customer pages over HTTP with a real database (Slice 2, design section 3).
//
// RESPONSIBILITIES:
// - Self-registered customers are listed and found; staff cannot create or edit them (owner, 2026-10-18)
// - Status with a reason, credit, history
// - Staff without ops.customers.* see nothing
//
// IMPORTANT NOTES:
// - Needs VIXLY_TEST_SQL_SERVER
// =========================================================
public sealed partial class OperationsCustomerHttpTests : IClassFixture<OperationsWebDatabase>, IAsyncLifetime
{
    private const string Password = "harbour lights at dawn";

    private readonly OperationsWebDatabase _database;

    private OperationsWebTestHost _host = null!;

    public OperationsCustomerHttpTests(OperationsWebDatabase database)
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
    public async Task Owner_SeesSelfRegisteredCustomers_AndLooksAfterThem_ButNeverEntersTheirDetails()
    {
        Guid tenant = NewTenant("custco", "Cust Co");
        using CookieClient owner = await OwnerAsync("custco");

        (HttpResponseMessage _, string empty) = await owner.GetAsync("/staff/customers");
        Assert.Contains("No customer found.", empty, StringComparison.Ordinal);
        Assert.DoesNotContain("/staff/customers/create", empty, StringComparison.Ordinal);

        // The menu: four chapters (owner, 2026-10-22); billing and Terms are tabs of Company, not menu items of their own (owner, 2026-10-18).
        Assert.Contains(">Front Office<", empty, StringComparison.Ordinal);
        Assert.Contains(">Warehouse Operations<", empty, StringComparison.Ordinal);
        Assert.Contains(">Back Office<", empty, StringComparison.Ordinal);
        Assert.Contains(">Technical<", empty, StringComparison.Ordinal);
        Assert.Contains(">Customer drop-off<", empty, StringComparison.Ordinal);
        Assert.Contains(">Warehouse reception<", empty, StringComparison.Ordinal);
        Assert.DoesNotContain("Team and access", empty, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/staff/billing\"", empty, StringComparison.Ordinal);
        (HttpResponseMessage _, string company) = await owner.GetAsync("/staff/company");
        Assert.Contains("href=\"/staff/billing\"", company, StringComparison.Ordinal);
        Assert.Contains("href=\"/staff/legal\"", company, StringComparison.Ordinal);

        Guid customerId = await RegisteredCustomerAsync(tenant, "ana@example.com", "C00001");
        string customerPath = "/staff/customers/" + customerId;

        (HttpResponseMessage _, string found) = await owner.GetAsync("/staff/customers?search=C00001");
        Assert.Contains("Ana Pierre", found, StringComparison.Ordinal);
        (HttpResponseMessage _, string page) = await owner.GetAsync(customerPath);
        Assert.Contains("+509 3712-3456", page, StringComparison.Ordinal);
        Assert.DoesNotContain("name=\"firstName\"", page, StringComparison.Ordinal);
        Assert.DoesNotContain("/invitation", page, StringComparison.Ordinal);

        // No route takes customer details from staff (owner, 2026-10-18).
        (HttpResponseMessage create, string _) = await owner.PostAsync("/staff/customers/create", page,
            ("firstName", "Eve"), ("lastName", "Staff"), ("email", "eve@example.com"), ("phone", "+50937123456"), ("language", "en"));
        (HttpResponseMessage edit, string _) = await owner.PostAsync(customerPath, page, ("firstName", "Changed"), ("lastName", "Name"), ("phone", "+50937123456"), ("language", "en"));
        Assert.True(create.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed);
        Assert.True(edit.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed);

        (HttpResponseMessage _, string noReason) = await owner.PostAsync(customerPath + "/status", page, ("status", "suspended"), ("reason", " "));
        Assert.Contains("Enter a reason.", noReason, StringComparison.Ordinal);
        (HttpResponseMessage suspended, string _) = await owner.PostAsync(customerPath + "/status", page, ("status", "suspended"), ("reason", "Unpaid shipments"));
        Assert.Equal(customerPath + "?done=status", suspended.Headers.Location?.OriginalString);

        // Owner, 2026-11-19: opened from the filtered list, the back link returns there, named; a save keeps the origin; another site never.
        string origin = "/staff/customers?search=C00001";
        (HttpResponseMessage _, string fromList) = await owner.GetAsync(customerPath + "?from=" + Uri.EscapeDataString(origin));
        Assert.Contains("href=\"" + origin + "\"", fromList, StringComparison.Ordinal);
        Assert.Contains("Back to Customers", fromList, StringComparison.Ordinal);
        Assert.Contains("data-vx-return", fromList, StringComparison.Ordinal);
        (HttpResponseMessage kept, string _) = await owner.PostAsync(customerPath + "/status?from=" + Uri.EscapeDataString(origin), fromList, ("status", "suspended"), ("reason", "Unpaid shipments"));
        Assert.Equal(customerPath + "?done=status&from=" + Uri.EscapeDataString(origin), kept.Headers.Location?.OriginalString);
        foreach (string unsafeOrigin in new[] { "//evil.example/x", "https://evil.example", "/customer/packages", "/staff/../evil" })
        {
            (HttpResponseMessage _, string refused) = await owner.GetAsync(customerPath + "?from=" + Uri.EscapeDataString(unsafeOrigin));
            Assert.DoesNotContain("evil.example", refused, StringComparison.Ordinal);
            Assert.Contains("href=\"/staff/customers\" class=\"ops-editor__back-link\"", refused, StringComparison.Ordinal);
            (HttpResponseMessage notKept, string _) = await owner.PostAsync(customerPath + "/status?from=" + Uri.EscapeDataString(unsafeOrigin), refused, ("status", "suspended"), ("reason", "Unpaid shipments"));
            Assert.Equal(customerPath + "?done=status", notKept.Headers.Location?.OriginalString);
        }
        // Slice 5F step 2b: credit is the credit department's account now; the old toggle is gone.
        (HttpResponseMessage credit, string _) = await owner.PostAsync(customerPath + "/credit", page, ("allowed", "true"), ("reason", "Good customer since 2019"));
        Assert.True(credit.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed);

        (HttpResponseMessage _, string after) = await owner.GetAsync(customerPath);
        Assert.Contains("Ana Pierre", after, StringComparison.Ordinal);
        Assert.Contains("Suspended", after, StringComparison.Ordinal);
        Assert.Contains("Unpaid shipments", after, StringComparison.Ordinal);
        // Owner, 2026-10-31: no credit account from the customer page; the status panel and the customer's shipments are there.
        Assert.DoesNotContain("/staff/credit/customers/", after, StringComparison.Ordinal);
        Assert.Contains("action=\"" + customerPath + "/status\"", after, StringComparison.Ordinal);
        Assert.Contains("value=\"banned\"", after, StringComparison.Ordinal);
        Assert.Contains("id=\"customer-shipments\"", after, StringComparison.Ordinal);
        Assert.Contains(_host.CustomerMailer.Sent, mail => mail.Kind == OperationsCustomerMailKind.AccountSuspended && mail.ToAddress == "ana@example.com");

        // A suspension that ends by itself; then reactivated by hand, closed, reopened and banned for good.
        string day = DateTime.UtcNow.AddDays(10).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(customerPath + "?done=status", (await owner.PostAsync(customerPath + "/status", after, ("status", "suspended"), ("reason", "Check documents"), ("until", day)))
            .Response.Headers.Location?.OriginalString);
        Assert.Contains("Suspended until " + day, (await owner.GetAsync(customerPath)).Html, StringComparison.Ordinal);
        Assert.Contains(_host.CustomerMailer.Sent, mail => mail.Kind == OperationsCustomerMailKind.AccountSuspendedUntil);
        foreach ((string status, string reason) in new[] { ("active", "Documents received"), ("closed", "Asked to close"), ("active", "Came back"), ("banned", "Fraud") })
        {
            Assert.Equal(customerPath + "?done=status", (await owner.PostAsync(customerPath + "/status", after, ("status", status), ("reason", reason))).Response.Headers.Location?.OriginalString);
        }

        string banned = (await owner.GetAsync(customerPath)).Html;
        Assert.Contains("This customer is banned.", banned, StringComparison.Ordinal);
        Assert.DoesNotContain("action=\"" + customerPath + "/status\"", banned, StringComparison.Ordinal);
        Assert.Contains(_host.CustomerMailer.Sent, mail => mail.Kind == OperationsCustomerMailKind.AccountBanned);

        (HttpResponseMessage _, string history) = await owner.GetAsync("/staff/audit?area=customers");
        Assert.Contains("ops.customers.status_changed", history, StringComparison.Ordinal);
    }

    // Owner, 2026-11-03: the confirmation email did not arrive or the address was mistyped; staff send it again, to the corrected address.
    [SqlServerFact]
    public async Task Staff_SendTheConfirmationAgain_ToACorrectedAddress_AFewTimesAnHour()
    {
        Guid tenant = NewTenant("confco", "Conf Co");
        using CookieClient owner = await OwnerAsync("confco");
        Guid pending;
        Guid other = await RegisteredCustomerAsync(tenant, "taken@example.com", "C00001");

        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            OperationsCustomer customer = OperationsCustomer.SignUp(tenant, "Clif", "Naccius", null, EmailAddress.Create("cnacius@yaho.com"), "+50931636384", LanguageCode.Fr, "$2a$12$hash", DateTimeOffset.UtcNow);
            scope.ServiceProvider.GetRequiredService<IOperationsCustomerRepository>().Add(customer);
            await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None);
            pending = customer.Id;
        }

        string path = "/staff/customers/" + pending;
        (HttpResponseMessage _, string page) = await owner.GetAsync(path);
        Assert.Contains("action=\"" + path + "/confirmation\"", page, StringComparison.Ordinal);
        (HttpResponseMessage _, string confirmed) = await owner.GetAsync("/staff/customers/" + other);
        Assert.DoesNotContain("/confirmation\"", confirmed, StringComparison.Ordinal);

        // Another customer's address, or a work email, is refused; nothing is sent.
        (HttpResponseMessage _, string taken) = await owner.PostAsync(path + "/confirmation", page, ("email", "taken@example.com"));
        Assert.Contains("Another customer already uses this email.", System.Net.WebUtility.HtmlDecode(taken), StringComparison.Ordinal);
        Assert.DoesNotContain(_host.CustomerMailer.Sent, mail => mail.ToAddress == "taken@example.com" && mail.Kind == OperationsCustomerMailKind.Verification);

        // Corrected and sent: the link goes to the new address.
        Assert.Equal(path + "?done=confirmation", (await owner.PostAsync(path + "/confirmation", page, ("email", "cnaccius@yahoo.com"))).Response.Headers.Location?.OriginalString);
        Assert.Contains(_host.CustomerMailer.Sent, mail => mail.ToAddress == "cnaccius@yahoo.com" && mail.Kind == OperationsCustomerMailKind.Verification);
        (HttpResponseMessage _, string after) = await owner.GetAsync(path + "?done=confirmation");
        Assert.Contains("cnaccius@yahoo.com", after, StringComparison.Ordinal);
        Assert.Contains("The confirmation email was sent again.", System.Net.WebUtility.HtmlDecode(after), StringComparison.Ordinal);

        // Five links an hour at most.
        for (int sent = 1; sent < Vixly.Operations.Domain.Customers.OperationsCustomerLimits.ConfirmationResendsPerHour; sent++)
        {
            Assert.EndsWith("?done=confirmation", (await owner.PostAsync(path + "/confirmation", after, ("email", "cnaccius@yahoo.com"))).Response.Headers.Location?.OriginalString);
        }

        (HttpResponseMessage _, string limited) = await owner.PostAsync(path + "/confirmation", after, ("email", "cnaccius@yahoo.com"));
        Assert.Contains("already sent 5 times in the last hour", System.Net.WebUtility.HtmlDecode(limited), StringComparison.Ordinal);
    }

    [SqlServerFact]
    public async Task StaffWithoutCustomerPermissions_SeeNothing()
    {
        Guid tenant = NewTenant("closedco", "Closed Co");
        using CookieClient owner = await OwnerAsync("closedco");
        string customerPath = "/staff/customers/" + await RegisteredCustomerAsync(tenant, "secret@example.com", "C00001");

        using CookieClient ada = await StaffAsync(owner, "closedco");

        (HttpResponseMessage _, string refusedList) = await ada.GetAsync("/staff/customers");
        Assert.Contains("Your role does not allow this.", refusedList, StringComparison.Ordinal);
        Assert.DoesNotContain("secret@example.com", refusedList, StringComparison.Ordinal);

        (HttpResponseMessage _, string refusedPage) = await ada.GetAsync(customerPath);
        Assert.Contains("Your role does not allow this.", refusedPage, StringComparison.Ordinal);
        Assert.DoesNotContain("secret@example.com", refusedPage, StringComparison.Ordinal);
    }

    // Owner, 2026-10-29 (design 4.4, R-4): staff with the lookup find the one customer they serve by an exact detail; never the list; every lookup is recorded.
    [SqlServerFact]
    public async Task StaffWithTheLookup_FindOneCustomerByAnExactDetail_NeverTheList()
    {
        Guid tenant = NewTenant("deskco", "Desk Co");
        using CookieClient owner = await OwnerAsync("deskco");
        Guid customerId = await RegisteredCustomerAsync(tenant, "jean@example.com", "C00001");
        await RegisteredCustomerAsync(tenant, "marie@example.com", "C00002");

        using CookieClient ada = await StaffAsync(owner, "deskco", "Desk", "ops.customers.lookup");

        (HttpResponseMessage _, string page) = await ada.GetAsync("/staff/customers");
        Assert.Contains("Find a customer", page, StringComparison.Ordinal);
        Assert.DoesNotContain("jean@example.com", page, StringComparison.Ordinal);
        Assert.DoesNotContain("marie@example.com", page, StringComparison.Ordinal);

        (HttpResponseMessage _, string byName) = await ada.GetAsync("/staff/customers?search=Pierre");
        Assert.Contains("No customer has exactly this phone number, email or code.", System.Net.WebUtility.HtmlDecode(byName), StringComparison.Ordinal);

        HttpResponseMessage found = (await ada.GetAsync("/staff/customers?search=jean%40example.com")).Response;
        Assert.Equal("/staff/customers/" + customerId, found.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string customer) = await ada.GetAsync("/staff/customers/" + customerId);
        Assert.Contains("jean@example.com", customer, StringComparison.Ordinal);
        Assert.DoesNotContain("Your role does not allow this.", customer, StringComparison.Ordinal);

        (HttpResponseMessage _, string history) = await owner.GetAsync("/staff/audit?area=lookups");
        Assert.Contains("ops.lookups.customer", history, StringComparison.Ordinal);
        Assert.DoesNotContain("jean@example.com", history, StringComparison.Ordinal);
    }

    // Owner, 2026-10-29 (design section 9): an outside support agent finds the caller by phone, then opens only the caller's shipment by its tracking number,
    // sees amounts and masked contact, opens a call ticket for staff; without a caller, the status only; outside its days, nothing.
    [SqlServerFact]
    public async Task SupportAgent_PhoneThenTrackingNumber_SeesOnlyTheCallersShipment_AndOpensACallTicket()
    {
        Guid tenant = NewTenant("callco", "Call Co");
        using CookieClient owner = await OwnerAsync("callco");
        Guid jean = await RegisteredCustomerAsync(tenant, "jean@example.com", "C00001", "+50937123456");
        Guid marie = await RegisteredCustomerAsync(tenant, "marie@example.com", "C00002", "+50948605107");
        string jeans = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Make("VX", new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 });
        string maries = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Make("VX", new[] { 0, 9, 8, 7, 6, 5, 4, 3, 2, 1 });
        await ShipmentAsync(tenant, (jean, jeans), (marie, maries));

        using CookieClient ada = await StaffAsync(owner, "callco", "Calls", "ops.support.lookup");
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string adaId = Regex.Match(people, "/staff/people/(?<id>[0-9a-f-]{36})\"[^>]*>(<strong>)?Ada Lovelace").Groups["id"].Value;
        (HttpResponseMessage _, string member) = await owner.GetAsync("/staff/people/" + adaId);
        (HttpResponseMessage outside, string _) = await owner.PostAsync("/staff/people/" + adaId + "/outside", member,
            ("outside", "true"), ("days", "1"), ("days", "2"), ("days", "4"), ("days", "8"), ("days", "16"), ("days", "32"), ("days", "64"));
        Assert.Equal("/staff/people/" + adaId + "?done=outside", outside.Headers.Location?.OriginalString);

        // An outside account holds nothing but the support lookup.
        (HttpResponseMessage _, string start) = await ada.GetAsync("/staff/support");
        Assert.Contains("Find the caller", start, StringComparison.Ordinal);
        (HttpResponseMessage _, string list) = await ada.GetAsync("/staff/customers");
        Assert.DoesNotContain("jean@example.com", list, StringComparison.Ordinal);

        // Step 1: the phone, typed another way, names Jean briefly.
        (HttpResponseMessage _, string caller) = await ada.PostAsync("/staff/support/caller", start, ("phone", "509 3712-3456"));
        caller = WebUtility.HtmlDecode(caller);
        Assert.Contains("Ana P.", caller, StringComparison.Ordinal);
        Assert.Contains("Good standing", caller, StringComparison.Ordinal);
        Assert.DoesNotContain("jean@example.com", caller, StringComparison.Ordinal);
        string token = Regex.Match(caller, "name=\"caller\" value=\"(?<token>[^\"]+)\"").Groups["token"].Value;
        Assert.NotEmpty(token);

        // Marie's shipment is not Jean's: nothing, and recorded.
        (HttpResponseMessage _, string notTheirs) = await ada.PostAsync("/staff/support/case", caller, ("caller", token), ("number", maries));
        Assert.Contains("Nothing found for this number for this caller.", WebUtility.HtmlDecode(notTheirs), StringComparison.Ordinal);
        Assert.DoesNotContain(jeans, notTheirs, StringComparison.Ordinal);

        // Jean's own: masked contact, never the email or the full phone.
        (HttpResponseMessage _, string own) = await ada.PostAsync("/staff/support/case", caller, ("caller", token), ("number", jeans.ToLowerInvariant()));
        own = WebUtility.HtmlDecode(own);
        Assert.Contains("Not invoiced yet", own, StringComparison.Ordinal);
        Assert.Contains("j\u2022\u2022\u2022@e\u2022\u2022\u2022.com", own, StringComparison.Ordinal);
        Assert.DoesNotContain("jean@example.com", own, StringComparison.Ordinal);
        Assert.DoesNotContain("37123456", own, StringComparison.Ordinal);

        // A forged caller opens nothing more than the status.
        (HttpResponseMessage _, string forged) = await ada.PostAsync("/staff/support/case", caller, ("caller", "not-a-token"), ("number", jeans));
        Assert.Contains("Status only", WebUtility.HtmlDecode(forged), StringComparison.Ordinal);
        Assert.DoesNotContain("Amount due", forged, StringComparison.Ordinal);

        // Owner, 2026-11-06: a ticket on behalf of the caller with nothing found under a number (a package not seen yet), their reference kept as said.
        Assert.Contains("A ticket for this caller", WebUtility.HtmlDecode(notTheirs), StringComparison.Ordinal);
        (HttpResponseMessage forCaller, string _) = await ada.PostAsync("/staff/support/request", notTheirs, ("caller", token), ("reference", "TBA3021884455"), ("topic", "Package"),
            ("text", "Amazon says delivered, not in his account"));
        Assert.Equal("/staff/support?done=request", forCaller.Headers.Location?.OriginalString);
        (HttpResponseMessage noCaller, string _) = await ada.PostAsync("/staff/support/request", notTheirs, ("caller", "not-a-token"), ("text", "Anything"));
        Assert.Null(noCaller.Headers.Location);
        (HttpResponseMessage _, string packages) = await owner.GetAsync("/staff/tickets?topic=Package");
        Assert.Contains("TBA3021884455", packages, StringComparison.Ordinal);
        string callerTicket = Regex.Match(packages, "/staff/tickets/(?<id>[0-9a-f-]{36})\"").Groups["id"].Value;
        (HttpResponseMessage _, string callerPage) = await owner.GetAsync("/staff/tickets/" + callerTicket);
        Assert.Contains("Amazon says delivered, not in his account", callerPage, StringComparison.Ordinal);
        Assert.Contains("Ada Lovelace", callerPage, StringComparison.Ordinal);

        // A carrier's number needs the phone first.
        (HttpResponseMessage _, string carrier) = await ada.PostAsync("/staff/support/case", caller, ("number", "1Z999AA10123456784"));
        Assert.Contains("A carrier's tracking number needs the caller's phone number first.", WebUtility.HtmlDecode(carrier), StringComparison.Ordinal);

        // A call ticket for staff.
        (HttpResponseMessage opened, string _) = await ada.PostAsync("/staff/support/request", own, ("caller", token), ("number", jeans), ("text", "Change the pickup person to his mother"));
        Assert.Equal("/staff/support?done=request", opened.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string workspace) = await owner.GetAsync("/staff");
        Assert.Contains("Open customer service tickets", WebUtility.HtmlDecode(workspace), StringComparison.Ordinal);

        // Owner, 2026-10-29 (ticket desk): the call ticket is a ticket of the desk, for customer service, never the customer's.
        (HttpResponseMessage _, string desk) = await owner.GetAsync("/staff/tickets?topic=Other");
        Assert.Contains("Support call", desk, StringComparison.Ordinal);
        string ticket = Regex.Match(desk, "/staff/tickets/(?<id>[0-9a-f-]{36})\"").Groups["id"].Value;
        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/tickets/" + ticket);
        Assert.Contains("Change the pickup person to his mother", page, StringComparison.Ordinal);
        Assert.Contains("Ada Lovelace", page, StringComparison.Ordinal);
        Assert.Equal("/staff/tickets/" + ticket + "?done=taken", (await owner.PostAsync("/staff/tickets/" + ticket + "/take", page)).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string taken) = await owner.GetAsync("/staff/tickets/" + ticket);
        Assert.Contains("Release it", taken, StringComparison.Ordinal);
        Assert.Equal("/staff/tickets/" + ticket + "?done=resolved", (await owner.PostAsync("/staff/tickets/" + ticket + "/answer", taken,
            ("message", "Pickup person changed"), ("resolve", "true"), ("key", Guid.NewGuid().ToString("N")))).Response.Headers.Location?.OriginalString);
        Assert.Equal(0, await OutboxCountAsync(Vixly.Operations.Application.Tickets.OperationsTicketNotice.MessageType, Guid.Parse(ticket)));

        // Every lookup is recorded, never the phone typed.
        (HttpResponseMessage _, string history) = await owner.GetAsync("/staff/audit?area=calls");
        Assert.Contains("ops.calls.tracking", history, StringComparison.Ordinal);
        Assert.Contains("ops.calls.caller", history, StringComparison.Ordinal);
        Assert.DoesNotContain("3712-3456", history, StringComparison.Ordinal);

        // Outside its days (only tomorrow), the account does nothing.
        int tomorrow = Vixly.Operations.Domain.Identity.OperationsOutsideHours.DayBit(DateTime.UtcNow.AddDays(1).DayOfWeek);
        (HttpResponseMessage _, string again) = await owner.GetAsync("/staff/people/" + adaId);
        await owner.PostAsync("/staff/people/" + adaId + "/outside", again, ("outside", "true"), ("days", tomorrow.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        (HttpResponseMessage _, string closed) = await ada.GetAsync("/staff/support");
        Assert.DoesNotContain("Find the caller", closed, StringComparison.Ordinal);
    }

    // Slice 5B step 2 (owner, 2026-11-06: "Claim processing module"): a claim from the first notice to closed, the approval above the company's amount,
    // a recovery from the carrier, and nobody without the right sees any of it.
    [SqlServerFact]
    public async Task Claims_FromFirstNoticeToClosed_WithTheApprovalAboveTheCompanysAmount()
    {
        Guid tenant = NewTenant("claimco", "Claim Co");
        using CookieClient owner = await OwnerAsync("claimco");
        Guid jean = await RegisteredCustomerAsync(tenant, "jean@example.com", "C00001", "+50937123456");
        string tracking = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Make("VX", new[] { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3 });
        await ShipmentAsync(tenant, (jean, tracking));
        string today = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        static string Key() => Guid.NewGuid().ToString("N");

        using CookieClient handler = await StaffAsync(owner, "claimco", "Claims", "ops.claims.handle");
        Assert.Contains("/staff/claims", (await handler.GetAsync("/staff")).Html, StringComparison.Ordinal);

        // Opened on the shipment; the same incident twice is refused (the case holds every claim of it).
        (HttpResponseMessage _, string desk) = await handler.GetAsync("/staff/claims");
        (HttpResponseMessage opened, string _) = await handler.PostAsync("/staff/claims", desk, ("number", tracking), ("kind", "Damage"), ("foundOn", today), ("amount", "400"),
            ("description", "The TV screen is cracked"), ("key", Key()));
        string claim = opened.Headers.Location!.OriginalString.Split('?')[0];
        Assert.StartsWith("/staff/claims/", claim, StringComparison.Ordinal);
        (HttpResponseMessage _, string twice) = await handler.PostAsync("/staff/claims", desk, ("number", tracking), ("kind", "Damage"), ("foundOn", today), ("amount", "400"),
            ("description", "Again"), ("key", Key()));
        Assert.Contains("A claim of this kind is already open for this shipment", WebUtility.HtmlDecode(twice), StringComparison.Ordinal);

        (HttpResponseMessage _, string page) = await handler.GetAsync(claim);
        page = WebUtility.HtmlDecode(page);
        Assert.Contains("CL" + DateTime.UtcNow.ToString("yy", System.Globalization.CultureInfo.InvariantCulture), page, StringComparison.Ordinal);
        Assert.Contains("Not insured", page, StringComparison.Ordinal);
        Assert.Contains("C00001", page, StringComparison.Ordinal);

        // Assessed, decided; with no approval amount set, the handler cannot settle alone.
        Assert.Equal(claim + "?done=saved", (await handler.PostAsync(claim + "/change", page, ("action", "assess"), ("responsibility", "Transporter"), ("reserve", "380"),
            ("key", Key()))).Response.Headers.Location?.OriginalString);
        Assert.Equal(claim + "?done=decided", (await handler.PostAsync(claim + "/decide", page, ("outcome", "AcceptedInFull"), ("reason", "Accepted: the box arrived crushed"),
            ("key", Key()))).Response.Headers.Location?.OriginalString);

        // Claims step 3 (owner, 2026-11-08): the customer is emailed about a message and the decision, never about an internal note.
        Guid claimId = Guid.Parse(claim["/staff/claims/".Length..]);
        Assert.Equal(1, await OutboxCountAsync(Vixly.Operations.Application.Claims.OperationsClaimNotice.MessageType, claimId));
        Assert.Equal(claim + "?done=written#history", (await handler.PostAsync(claim + "/write", page, ("message", "false"), ("text", "Internal: check the scans"), ("key", Key())))
            .Response.Headers.Location?.OriginalString);
        Assert.Equal(1, await OutboxCountAsync(Vixly.Operations.Application.Claims.OperationsClaimNotice.MessageType, claimId));
        Assert.Equal(claim + "?done=written#history", (await handler.PostAsync(claim + "/write", page, ("message", "true"), ("text", "We will credit your account."), ("key", Key())))
            .Response.Headers.Location?.OriginalString);
        Assert.Equal(2, await OutboxCountAsync(Vixly.Operations.Application.Claims.OperationsClaimNotice.MessageType, claimId));
        (HttpResponseMessage _, string alone) = await handler.PostAsync(claim + "/settle", page, ("method", "CreditOnAccount"), ("amount", "400"), ("key", Key()));
        Assert.Contains("needs the approval", WebUtility.HtmlDecode(alone), StringComparison.Ordinal);
        (HttpResponseMessage notApprover, string _) = await handler.PostAsync(claim + "/settle", page, ("approve", "true"), ("key", Key()));
        Assert.Null(notApprover.Headers.Location);

        // The Administrator approves; the handler settles.
        (HttpResponseMessage _, string ownerPage) = await owner.GetAsync(claim);
        Assert.Contains("Approve 400", WebUtility.HtmlDecode(ownerPage), StringComparison.Ordinal);
        Assert.Equal(claim + "?done=approved", (await owner.PostAsync(claim + "/settle", ownerPage, ("approve", "true"), ("key", Key()))).Response.Headers.Location?.OriginalString);
        Assert.Equal(claim + "?done=settled", (await handler.PostAsync(claim + "/settle", page, ("method", "CreditOnAccount"), ("amount", "400"), ("reference", "CN-1"),
            ("key", Key()))).Response.Headers.Location?.OriginalString);

        // A recovery from the carrier: open, then paid in part; closing waits for it.
        Assert.Equal(claim + "?done=recovery", (await handler.PostAsync(claim + "/recoveries", page, ("party", "Transporter"), ("name", "Sky Cargo"), ("asked", "400"),
            ("noticeBy", today), ("key", Key()))).Response.Headers.Location?.OriginalString.Split('#')[0]);
        (HttpResponseMessage _, string withRecovery) = await handler.GetAsync(claim);
        Assert.Contains("Some recoveries are still open", WebUtility.HtmlDecode((await handler.PostAsync(claim + "/change", withRecovery, ("action", "close"), ("key", Key()))).Html),
            StringComparison.Ordinal);
        string recovery = Regex.Match(withRecovery, "name=\"recovery\" value=\"(?<id>[0-9a-f-]{36})\"").Groups["id"].Value;
        Assert.NotEmpty(recovery);
        await handler.PostAsync(claim + "/recoveries", withRecovery, ("recovery", recovery), ("status", "Paid"), ("received", "150"), ("reference", "SC-88"), ("key", Key()));
        (HttpResponseMessage _, string recovered) = await handler.GetAsync(claim);
        Assert.Contains("250.00 USD", WebUtility.HtmlDecode(recovered), StringComparison.Ordinal);
        Assert.Equal(claim + "?done=closed", (await handler.PostAsync(claim + "/change", recovered, ("action", "close"), ("key", Key()))).Response.Headers.Location?.OriginalString);
        Assert.Contains(claim, (await handler.GetAsync("/staff/claims?group=closed")).Html, StringComparison.Ordinal);

        // Claims step 3 (owner, 2026-11-08): the claims reports. The carrier was asked 400 and paid 150, nothing outstanding; the company paid 400 and got 150 back; nothing stays open.
        string recoveries = WebUtility.HtmlDecode((await owner.GetAsync("/staff/reports/claims_recoveries")).Html);
        Assert.Contains("400.00 USD", recoveries, StringComparison.Ordinal);
        Assert.Contains("150.00 USD", recoveries, StringComparison.Ordinal);
        Assert.Contains("The transporter", recoveries, StringComparison.Ordinal);
        string loss = WebUtility.HtmlDecode((await owner.GetAsync("/staff/reports/claims_loss_ratio")).Html);
        Assert.Contains("400.00 USD", loss, StringComparison.Ordinal);
        Assert.Contains("150.00 USD", loss, StringComparison.Ordinal);
        (HttpResponseMessage openReport, string openHtml) = await owner.GetAsync("/staff/reports/claims_open");
        Assert.Equal(HttpStatusCode.OK, openReport.StatusCode);
        Assert.Matches("<tbody>\\s*</tbody>", openHtml);
        Assert.Contains("Your role does not allow this.", (await handler.GetAsync("/staff/reports/claims_loss_ratio")).Html, StringComparison.Ordinal);

        // Nobody without the right: no menu item, no list, no case. The claim settings show only to whoever manages insurance.
        using CookieClient wally = await PersonAsync(owner, "claimco", "wally", "Warehouse", "ops.parcels.view", "ops.insurance.view");
        Assert.DoesNotContain("/staff/claims", (await wally.GetAsync("/staff")).Html, StringComparison.Ordinal);
        Assert.Contains("Your role does not allow this.", (await wally.GetAsync("/staff/claims")).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await wally.GetAsync(claim)).Response.StatusCode);
        Assert.DoesNotContain("/staff/insurance/claims-settings", (await wally.GetAsync("/staff/insurance")).Html, StringComparison.Ordinal);
        Assert.Contains("/staff/insurance/claims-settings", (await owner.GetAsync("/staff/insurance")).Html, StringComparison.Ordinal);
    }

    // Claims step 3 (owner, 2026-11-08): a damage or claim ticket opens the claim with its reference and what was said already filled in.
    [SqlServerFact]
    public async Task ClaimTicket_OpensTheClaimForm_FilledIn()
    {
        Guid tenant = NewTenant("claimdesk", "Claim Desk Co");
        using CookieClient owner = await OwnerAsync("claimdesk");
        Guid jean = await RegisteredCustomerAsync(tenant, "jean@example.com", "C00001", "+50937123456");
        string jeans = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Make("VX", new[] { 7, 7, 7, 1, 2, 3, 4, 5, 6, 7 });
        await ShipmentAsync(tenant, (jean, jeans));

        using CookieClient agent = await StaffAsync(owner, "claimdesk", "Calls", "ops.support.lookup");
        (HttpResponseMessage _, string start) = await agent.GetAsync("/staff/support");
        (HttpResponseMessage _, string caller) = await agent.PostAsync("/staff/support/caller", start, ("phone", "+50937123456"));
        string token = Regex.Match(caller, "name=\"caller\" value=\"(?<token>[^\"]+)\"").Groups["token"].Value;
        (HttpResponseMessage _, string found) = await agent.PostAsync("/staff/support/case", caller, ("caller", token), ("number", jeans));
        Assert.Equal("/staff/support?done=request", (await agent.PostAsync("/staff/support/request", found, ("caller", token), ("number", jeans), ("topic", "Claim"),
            ("text", "The fridge door is dented"))).Response.Headers.Location?.OriginalString);

        string ticket = Regex.Match((await owner.GetAsync("/staff/tickets?topic=Claim")).Html, "/staff/tickets/(?<id>[0-9a-f-]{36})").Groups["id"].Value;
        Assert.NotEmpty(ticket);
        string page = WebUtility.HtmlDecode((await owner.GetAsync("/staff/tickets/" + ticket)).Html);
        Match link = Regex.Match(page, "href=\"(?<link>/staff/claims\\?open=[^\"]+)\"");
        Assert.True(link.Success);
        Assert.Contains("Open a claim", page, StringComparison.Ordinal);
        string form = WebUtility.HtmlDecode((await owner.GetAsync(link.Groups["link"].Value.Split('#')[0])).Html);
        string reference = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Format(jeans);
        Assert.Contains("value=\"" + reference + "\"", form, StringComparison.Ordinal);
        Assert.Contains("The fridge door is dented</textarea>", form, StringComparison.Ordinal);

        // Sent as filled in: the claim opens on the ticket's shipment.
        (HttpResponseMessage opened, string _) = await owner.PostAsync("/staff/claims", (await owner.GetAsync("/staff/claims")).Html, ("number", reference), ("kind", "Damage"),
            ("amount", "250"), ("description", "The fridge door is dented"), ("key", Guid.NewGuid().ToString("N")));
        Assert.StartsWith("/staff/claims/", opened.Headers.Location?.OriginalString, StringComparison.Ordinal);

        // The agent (no claims right) sees no such button where it can open the ticket.
        Assert.DoesNotContain("/staff/claims?open=", (await agent.GetAsync("/staff/tickets/" + ticket)).Html, StringComparison.Ordinal);
    }

    // Owner, 2026-10-29 (ticket desk): a billing ticket goes to Finance only; the warehouse never sees it. Nobody takes it in time: the managers are told, once.
    [SqlServerFact]
    public async Task BillingTicket_IsSeenByFinanceOnly_AndEscalatedOnceWhenNobodyTakesIt()
    {
        Guid tenant = NewTenant("deptco", "Dept Co");
        using CookieClient owner = await OwnerAsync("deptco");
        Guid jean = await RegisteredCustomerAsync(tenant, "jean@example.com", "C00001", "+50937123456");
        string jeans = Vixly.Operations.Domain.Shipments.OperationsTrackingNumbers.Make("VX", new[] { 5, 5, 5, 1, 2, 3, 4, 5, 6, 7 });
        await ShipmentAsync(tenant, (jean, jeans));

        using CookieClient agent = await StaffAsync(owner, "deptco", "Calls", "ops.support.lookup");
        (HttpResponseMessage _, string start) = await agent.GetAsync("/staff/support");
        (HttpResponseMessage _, string caller) = await agent.PostAsync("/staff/support/caller", start, ("phone", "+50937123456"));
        string token = Regex.Match(caller, "name=\"caller\" value=\"(?<token>[^\"]+)\"").Groups["token"].Value;
        (HttpResponseMessage _, string found) = await agent.PostAsync("/staff/support/case", caller, ("caller", token), ("number", jeans));
        Assert.Equal("/staff/support?done=request", (await agent.PostAsync("/staff/support/request", found, ("caller", token), ("number", jeans), ("topic", "Billing"),
            ("text", "Disputes the amount"))).Response.Headers.Location?.OriginalString);

        using CookieClient warehouse = await PersonAsync(owner, "deptco", "wally", "Warehouse", "ops.parcels.view", "ops.parcels.assign");
        using CookieClient finance = await PersonAsync(owner, "deptco", "fiona", "Billing", "ops.invoices.view");

        (HttpResponseMessage _, string ownerDesk) = await owner.GetAsync("/staff/tickets?topic=Billing");
        string ticket = Regex.Match(ownerDesk, "/staff/tickets/(?<id>[0-9a-f-]{36})\"").Groups["id"].Value;
        Assert.NotEmpty(ticket);

        (HttpResponseMessage _, string wallyDesk) = await warehouse.GetAsync("/staff/tickets");
        Assert.DoesNotContain(ticket, wallyDesk, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await warehouse.GetAsync("/staff/tickets/" + ticket)).Response.StatusCode);

        (HttpResponseMessage _, string fionaDesk) = await finance.GetAsync("/staff/tickets");
        Assert.Contains(ticket, fionaDesk, StringComparison.Ordinal);

        // Owner, 2026-11-06: when managers are told is a setting, for whoever changes the company's settings only.
        Assert.DoesNotContain("/staff/tickets/settings", fionaDesk, StringComparison.Ordinal);
        Assert.Contains("/staff/tickets/settings", ownerDesk, StringComparison.Ordinal);
        (HttpResponseMessage _, string fionaPage) = await finance.GetAsync("/staff/tickets/" + ticket);
        Assert.Contains("Disputes the amount", fionaPage, StringComparison.Ordinal);
        Assert.Contains("I'm on it", WebUtility.HtmlDecode(fionaPage), StringComparison.Ordinal);

        // Five hours old, nobody took it: step 1, once; the second round sends nothing.
        await using (AsyncServiceScope scope = _host.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
            Vixly.Operations.Infrastructure.Persistence.OperationsDbContext context = scope.ServiceProvider.GetRequiredService<Vixly.Operations.Infrastructure.Persistence.OperationsDbContext>();
            Guid id = Guid.Parse(ticket);
            await context.Tickets.Where(item => item.Id == id).ExecuteUpdateAsync(set => set.SetProperty(item => item.CreatedUtc, DateTimeOffset.UtcNow.AddHours(-5)));
        }

        Vixly.Operations.Web.Hosting.OperationsTicketEscalationWorker escalations = _host.Services.GetRequiredService<Vixly.Operations.Web.Hosting.OperationsTicketEscalationWorker>();
        Assert.True(await escalations.RunAsync(CancellationToken.None) >= 1);
        Assert.Equal(1, await OutboxCountAsync(Vixly.Operations.Application.Tickets.OperationsTicketEscalatedNotice.MessageType, Guid.Parse(ticket)));
        await escalations.RunAsync(CancellationToken.None);
        Assert.Equal(1, await OutboxCountAsync(Vixly.Operations.Application.Tickets.OperationsTicketEscalatedNotice.MessageType, Guid.Parse(ticket)));
        (HttpResponseMessage _, string escalated) = await finance.GetAsync("/staff/tickets?status=escalated");
        Assert.Contains(ticket, escalated, StringComparison.Ordinal);
    }

    private async Task<int> OutboxCountAsync(string type, Guid stream)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().EnterSystem();
        return await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Infrastructure.Persistence.OperationsDbContext>().OutboxMessages
            .CountAsync(item => item.Type == type && item.StreamId == stream);
    }

    // Another staff member with their own role (a role per person here, for the tests).
    private async Task<CookieClient> PersonAsync(CookieClient owner, string slug, string person, string roleName, params string[] permissions)
    {
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", form, new[] { ("name", roleName) }.Concat(permissions.Select(permission => ("permissions", permission))).ToArray());
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">" + Regex.Escape(roleName) + "</option>").Groups["id"].Value;
        await owner.PostAsync("/staff/people/invite", people, ("fullName", person + " Staff"), ("email", person + "@" + slug + ".example"), ("language", "en"), ("roleId", role), ("scope", "tenant"));

        string link = _host.Mailer.Invitations.Last().Link;
        CookieClient browser = _host.Browser(slug + ".techcrafters.ltd");
        await browser.AcceptInvitationAsync(link, Password);
        await EnrolAsync(browser);
        return browser;
    }

    // Two booked shipments with their tracking numbers, at a Miami warehouse.
    // Customer reviews (owner, 2026-11-03): the company turns the request on, publishes only what the customer agreed to, hides with a reason,
    // never removes a customer's words, and opens a ticket from a poor review.
    [SqlServerFact]
    public async Task Reviews_TheCompanyDecides_PublishesOnlyWithAgreement_HidesWithAReason_AndOpensATicket()
    {
        Guid tenant = NewTenant("revco", "Rev Co");
        using CookieClient owner = await OwnerAsync("revco");
        Guid jean = await RegisteredCustomerAsync(tenant, "jean.rev@example.com", "C00001");
        Guid marie = await RegisteredCustomerAsync(tenant, "marie.rev@example.com", "C00002", "+50948605107");
        await ShipmentAsync(tenant, (jean, "VXREV0000001"));
        Guid quiet = await ReviewAsync(tenant, jean, false, "Slow this time.", 2);
        Guid happy = await ReviewAsync(tenant, marie, true, "Fast & careful.", 5);

        // The request is off until the company turns it on.
        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/site/testimonials");
        Assert.Contains("name=\"ask\"", page, StringComparison.Ordinal);
        Assert.DoesNotContain("name=\"ask\" value=\"true\" checked", page, StringComparison.Ordinal);
        Assert.Equal("/staff/site/testimonials?saved=1", (await owner.PostAsync("/staff/site/testimonials/reviews", page, ("ask", "true"))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string fresh) = await owner.GetAsync("/staff/site/testimonials?view=new");
        Assert.Contains("name=\"ask\" value=\"true\" checked", fresh, StringComparison.Ordinal);
        Assert.Contains("New (2)", WebUtility.HtmlDecode(fresh), StringComparison.Ordinal);
        // Owner, 2026-11-04: the menu's "Your website" entry counts the new reviews.
        Assert.Contains(">2 waiting</span>", fresh, StringComparison.Ordinal);
        Assert.Contains("Ana P.", fresh, StringComparison.Ordinal);
        Assert.Contains("Not agreed to be quoted", fresh, StringComparison.Ordinal);

        // No agreement, no publication, even by a direct post; the customer's words are never removed by the company.
        Assert.DoesNotContain("/staff/site/testimonials/" + quiet + "/show", fresh, StringComparison.Ordinal);
        Assert.Contains("did not agree to be quoted", WebUtility.HtmlDecode((await owner.PostAsync("/staff/site/testimonials/" + quiet + "/show?view=new", fresh)).Html), StringComparison.Ordinal);
        Assert.Contains("belongs to the customer", WebUtility.HtmlDecode((await owner.PostAsync("/staff/site/testimonials/" + quiet + "/remove?view=new", fresh)).Html), StringComparison.Ordinal);

        // Published with agreement; hidden with a reason the customer never sees.
        Assert.Equal("/staff/site/testimonials?saved=1&view=new", (await owner.PostAsync("/staff/site/testimonials/" + happy + "/show?view=new", fresh)).Response.Headers.Location?.OriginalString);
        Assert.Contains("Fast & careful.", WebUtility.HtmlDecode((await owner.GetAsync("/staff/site/testimonials?view=published")).Html), StringComparison.Ordinal);
        Assert.Equal("/staff/site/testimonials?saved=1&view=new", (await owner.PostAsync("/staff/site/testimonials/" + quiet + "/hide?view=new", fresh, ("reason", "SuspectedFake"))).Response.Headers.Location?.OriginalString);
        string hidden = (await owner.GetAsync("/staff/site/testimonials?view=hidden")).Html;
        Assert.Contains("Suspected fake", hidden, StringComparison.Ordinal);
        Assert.DoesNotContain("New (", WebUtility.HtmlDecode((await owner.GetAsync("/staff/site/testimonials")).Html), StringComparison.Ordinal);

        // A ticket from the poor review, for customer service, about the customer's last finished shipment.
        Assert.Equal("/staff/site/testimonials?done=ticket&view=hidden", (await owner.PostAsync("/staff/site/testimonials/" + quiet + "/ticket?view=hidden", hidden)).Response.Headers.Location?.OriginalString);
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        Vixly.Operations.Domain.Tickets.OperationsTicket ticket = await scope.ServiceProvider.GetRequiredService<Vixly.Operations.Infrastructure.Persistence.OperationsDbContext>()
            .Tickets.SingleAsync(item => item.CustomerId == jean);
        Assert.Equal(Vixly.Operations.Domain.Tickets.OperationsTicketSource.Review, ticket.OpenedBy);
        Assert.Equal(Vixly.Operations.Domain.Tickets.OperationsTicketTopic.Other, ticket.Topic);
        Assert.Equal("VXREV0000001", ticket.TrackingNumber);
        Assert.Contains("From a review", (await owner.GetAsync("/staff/tickets/" + ticket.Id)).Html, StringComparison.Ordinal);
    }

    private async Task<Guid> ReviewAsync(Guid tenant, Guid customer, bool agreed, string quote, int rating)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        Vixly.Operations.Infrastructure.Persistence.OperationsDbContext context = scope.ServiceProvider.GetRequiredService<Vixly.Operations.Infrastructure.Persistence.OperationsDbContext>();
        await context.Shipments.Where(item => item.CustomerId == customer).ExecuteUpdateAsync(set => set.SetProperty(item => item.DeliveredUtc, DateTimeOffset.UtcNow));
        Vixly.Operations.Domain.Branding.OperationsSiteTestimonial review = Vixly.Operations.Domain.Branding.OperationsSiteTestimonial.Submit(tenant, customer, "Ana", "Pierre",
            Vixly.Operations.Domain.Branding.OperationsReviewNameStyle.FirstAndInitial, "Doral", quote, rating, agreed, DateTimeOffset.UtcNow);
        context.Add(review);
        await context.SaveChangesAsync();
        return review.Id;
    }

    private async Task ShipmentAsync(Guid tenant, params (Guid Customer, string Tracking)[] shipments)
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        Vixly.Operations.Infrastructure.Persistence.OperationsDbContext context = scope.ServiceProvider.GetRequiredService<Vixly.Operations.Infrastructure.Persistence.OperationsDbContext>();
        DateTimeOffset now = DateTimeOffset.UtcNow;
        Vixly.Operations.Domain.Locations.OperationsLocationDetails details = new("MIA", "Miami",
            Vixly.Operations.Domain.Locations.OperationsPostalAddress.Create("8400 NW 25th St", null, "Doral", "FL", "33122", "US"), null, null, null, true);
        Vixly.Operations.Domain.Locations.OperationsBranch branch = Vixly.Operations.Domain.Locations.OperationsBranch.Create(tenant, details, "US",
            Vixly.Operations.Domain.Locations.OperationsBranchLegal.None, now);
        Vixly.Operations.Domain.Locations.OperationsWarehouse warehouse = Vixly.Operations.Domain.Locations.OperationsWarehouse.Create(tenant, branch.Id, details,
            Vixly.Operations.Domain.Locations.OperationsWarehouseRoles.Receiving, true, now);
        context.AddRange(branch, warehouse);
        List<Vixly.Operations.Domain.Shipments.OperationsShipment> made = shipments
            .Select(item => Vixly.Operations.Domain.Shipments.OperationsShipment.Open(tenant, item.Customer, warehouse.Id, now)).ToList();
        context.AddRange(made);
        await context.SaveChangesAsync();

        for (int index = 0; index < made.Count; index++)
        {
            Guid id = made[index].Id;
            string tracking = shipments[index].Tracking;
            await context.Shipments.Where(item => item.Id == id).ExecuteUpdateAsync(set => set
                .SetProperty(item => item.Status, Vixly.Operations.Domain.Shipments.OperationsShipmentStatus.Booked)
                .SetProperty(item => item.TrackingNumber, tracking));
        }
    }

    // Review item 3: a confirmed customer email (at any company) is never a work email. The invitation goes as always (the company learns nothing);
    // only the mailbox's owner, accepting it, is told.
    [SqlServerFact]
    public async Task StaffInvite_WithACustomerEmailOfAnyCompany_IsRefusedWhenAccepted()
    {
        Guid other = NewTenant("custelse", "Custelse");
        await RegisteredCustomerAsync(other, "pat@custelse-buyer.example", "C00001");
        NewTenant("hireco", "Hire Co");
        using CookieClient owner = await OwnerAsync("hireco");

        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">[^<]+</option>").Groups["id"].Value;
        (HttpResponseMessage invited, string _) = await owner.PostAsync("/staff/people/invite", people,
            ("fullName", "Pat Buyer"), ("email", "pat@custelse-buyer.example"), ("language", "en"), ("roleId", role), ("scope", "tenant"));
        Assert.Contains("?done=invited", invited.Headers.Location?.OriginalString, StringComparison.Ordinal);

        string link = _host.Mailer.Invitations.Last().Link;
        using CookieClient pat = _host.Browser("hireco.techcrafters.ltd");
        (HttpResponseMessage _, string invitation) = await pat.GetAsync(new Uri(link).PathAndQuery);
        (HttpResponseMessage accepted, string refused) = await pat.PostAsync("/invitation", invitation, ("token", Uri.UnescapeDataString(link.Split("token=")[1])), ("password", Password));

        Assert.Null(accepted.Headers.Location);
        Assert.Contains("This email can't be used for a staff account.", System.Net.WebUtility.HtmlDecode(refused), StringComparison.Ordinal);
        Assert.DoesNotContain("Custelse", refused, StringComparison.Ordinal);
        Assert.Null(pat.Cookie(OperationsCookies.Session));
    }

    // A customer who signed up on the portal and confirmed the email.
    private async Task<Guid> RegisteredCustomerAsync(Guid tenant, string email, string code, string phone = "+50937123456")
    {
        await using AsyncServiceScope scope = _host.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IOperationsTenantScope>().Enter(tenant);
        OperationsCustomer customer = OperationsCustomer.SignUp(tenant, "Ana", "Pierre", null, EmailAddress.Create(email), phone, LanguageCode.En, "$2a$12$hash", DateTimeOffset.UtcNow);
        customer.ConfirmEmail(code, DateTimeOffset.UtcNow);
        scope.ServiceProvider.GetRequiredService<IOperationsCustomerRepository>().Add(customer);
        await scope.ServiceProvider.GetRequiredService<IOperationsUnitOfWork>().SaveChangesAsync(CancellationToken.None);
        return customer.Id;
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
    private Task<CookieClient> StaffAsync(CookieClient owner, string slug) => StaffAsync(owner, slug, "Website editor", "ops.brand.view", "ops.brand.edit");

    private async Task<CookieClient> StaffAsync(CookieClient owner, string slug, string roleName, params string[] permissions)
    {
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", form, new[] { ("name", roleName) }.Concat(permissions.Select(permission => ("permissions", permission))).ToArray());
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">" + Regex.Escape(roleName) + "</option>").Groups["id"].Value;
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
        await browser.PostAsync("/staff/sign-in/enrol", enrol, ("code", Code(ManualKey().Match(enrol).Groups["key"].Value, DateTime.UtcNow)));
        Assert.NotNull(browser.Cookie(OperationsCookies.Session));
        await EnrolAsync(browser);
        return browser;
    }
}
