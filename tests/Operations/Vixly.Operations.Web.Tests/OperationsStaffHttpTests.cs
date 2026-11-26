using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using OtpNet;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Web.Hosting;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsStaffHttpTests.cs
//
// PURPOSE:
// Proves staff, roles and step-up end to end (Slice 1D).
//
// RESPONSIBILITIES:
// - The Owner makes a role, invites a person with it, and the role decides what the person can do
// - A suspended person is signed out
// - A sensitive action without a fresh code goes to the confirm page and back
// - Ownership goes to an Administrator who has an authenticator app
//
// IMPORTANT NOTES:
// - Real pipeline, real database (VIXLY_TEST_SQL_SERVER); Platform and mail are stood in
// =========================================================
public sealed class OperationsStaffHttpTests : IClassFixture<OperationsWebDatabase>, IAsyncLifetime
{
    private const string Password = "harbour lights at dawn";

    private static readonly Regex ManualKey = new("<code>(?<key>[A-Z2-7]{16,})</code>", RegexOptions.CultureInvariant);

    private static readonly Regex RecoveryCode = new("<li><code>(?<code>[A-Z2-9]{5}-[A-Z2-9]{5})</code></li>", RegexOptions.CultureInvariant);

    private readonly OperationsWebDatabase _database;

    private OperationsWebTestHost _host = null!;

    public OperationsStaffHttpTests(OperationsWebDatabase database)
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
    public async Task Owner_InvitesAPerson_AndTheirRoleDecidesWhatTheyCanDo()
    {
        Guid tenant = NewTenant("staffco", "Staff Co");
        (CookieClient browser, string _) = await OwnerAsync(tenant, "staffco");
        using CookieClient owner = browser;

        // A role that edits the website only
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        // Owner, 2026-10-29: approving devices can be in a company role; the company decides who does it. The company details stay reserved.
        Assert.Contains("value=\"ops.devices.approve\"", form, StringComparison.Ordinal);
        Assert.DoesNotContain("value=\"ops.company.request_change\"", form, StringComparison.Ordinal);
        Assert.Contains("company level only", form, StringComparison.Ordinal);
        (HttpResponseMessage saved, string _) = await owner.PostAsync("/staff/roles/save", form, ("name", "Website editor"), ("permissions", "ops.brand.view"), ("permissions", "ops.brand.edit"));
        Assert.Equal("/staff/roles?done=saved", saved.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string roles) = await owner.GetAsync("/staff/roles");
        Assert.Contains("Website editor", roles, StringComparison.Ordinal);
        Assert.Contains("Administrator", roles, StringComparison.Ordinal);
        // Owner, 2026-10-29 (R-5): the standard roles are there from the first look.
        Assert.Contains("Security administrator", roles, StringComparison.Ordinal);
        Assert.Contains("Warehouse worker", roles, StringComparison.Ordinal);

        // Invite a person with it
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Website editor</option>").Groups["id"].Value;
        Assert.NotEmpty(role);
        (HttpResponseMessage invited, string _) = await owner.PostAsync("/staff/people/invite", people,
            ("fullName", "Ada Lovelace"), ("email", "ada@staffco.example"), ("language", "en"), ("roleId", role), ("scope", "tenant"));
        Assert.Contains("?done=invited", invited.Headers.Location?.OriginalString, StringComparison.Ordinal);
        string member = invited.Headers.Location!.OriginalString.Split('?')[0];
        string link = _host.Mailer.Invitations.Last().Link;
        Assert.Equal("ada@staffco.example", _host.Mailer.Invitations.Last().ToAddress);
        Assert.DoesNotContain("Vixly", _host.Mailer.Invitations.Last().CompanyName, StringComparison.Ordinal);

        // The same email cannot be invited twice
        (HttpResponseMessage _, string twice) = await owner.PostAsync("/staff/people/invite", people,
            ("fullName", "Ada Again"), ("email", "ADA@staffco.example"), ("language", "en"), ("roleId", role), ("scope", "tenant"));
        Assert.Contains("Someone on the staff already uses this email.", twice, StringComparison.Ordinal);

        // Ada accepts and sets up her authenticator app: Require MFA is for every staff member (owner, 2026-11-06)
        using CookieClient ada = _host.Browser("staffco.techcrafters.ltd");
        await ada.AcceptInvitationAsync(link, Password);
        Assert.NotNull(ada.Cookie(OperationsCookies.Session));
        await EnrolAsync(ada);

        Assert.Equal(HttpStatusCode.OK, (await ada.GetAsync("/staff/site")).Response.StatusCode);
        (HttpResponseMessage _, string refused) = await ada.GetAsync("/staff/people");
        Assert.Contains("Your role does not allow this.", refused, StringComparison.Ordinal);
        Assert.DoesNotContain("Grace Hopper", refused, StringComparison.Ordinal);
        (HttpResponseMessage _, string noRoles) = await ada.GetAsync("/staff/roles");
        Assert.Contains("Your role does not allow this.", noRoles, StringComparison.Ordinal);
        (HttpResponseMessage _, string noDevices) = await ada.GetAsync("/staff/devices");
        Assert.Contains("Your role does not allow this.", noDevices, StringComparison.Ordinal);

        // The Owner sees Ada with her role, then suspends her: she is signed out
        (HttpResponseMessage _, string page) = await owner.GetAsync(member);
        Assert.Contains("Ada Lovelace", page, StringComparison.Ordinal);
        Assert.Contains("Website editor", page, StringComparison.Ordinal);
        (HttpResponseMessage _, string noReason) = await owner.PostAsync(member + "/status", page, ("status", "Suspended"), ("reason", " "));
        Assert.Contains("Enter a reason.", noReason, StringComparison.Ordinal);
        (HttpResponseMessage suspended, string _) = await owner.PostAsync(member + "/status", page, ("status", "Suspended"), ("reason", "Investigation"));
        Assert.Equal(member + "?done=status", suspended.Headers.Location?.OriginalString);

        (HttpResponseMessage _, string after) = await ada.GetAsync("/staff");
        Assert.Contains("action=\"/staff/sign-in\"", after, StringComparison.Ordinal);
        (HttpResponseMessage _, string landing) = await ada.GetAsync("/staff");
        (HttpResponseMessage _, string again) = await ada.PostAsync("/staff/sign-in", landing, ("email", "ada@staffco.example"), ("password", Password));
        Assert.Null(ada.Cookie(OperationsCookies.Session));
        Assert.Contains("action=\"/staff/sign-in\"", again, StringComparison.Ordinal);
    }

    [SqlServerFact]
    public async Task SensitiveAction_AsksForAFreshCode_ThenContinues()
    {
        Guid tenant = NewTenant("stepco", "Step Co");
        (CookieClient browser, string key) = await OwnerAsync(tenant, "stepco");
        using CookieClient owner = browser;
        await AgeSecondFactorAsync(tenant);

        (HttpResponseMessage _, string account) = await owner.GetAsync("/staff/account");
        Assert.Contains("10 recovery codes left", account, StringComparison.Ordinal);
        (HttpResponseMessage asked, string _) = await owner.PostAsync("/staff/account/recovery-codes", account);
        Assert.Matches("^/staff/confirm\\?returnUrl=%2Fstaff%2Faccount&step=[0-9a-f]{32}$", asked.Headers.Location?.OriginalString);

        (HttpResponseMessage _, string confirm) = await owner.GetAsync(asked.Headers.Location!.OriginalString);
        (HttpResponseMessage _, string wrong) = await owner.PostAsync("/staff/confirm", confirm, ("code", "000000"), ("returnUrl", "/staff/account"), ("step", StepOf(confirm)));
        Assert.DoesNotContain("10 recovery codes left", wrong, StringComparison.Ordinal);
        (HttpResponseMessage confirmed, string continuing) = await owner.PostAsync("/staff/confirm", wrong, ("code", Code(key, DateTime.UtcNow.AddSeconds(30))), ("returnUrl", "/staff/account"), ("step", StepOf(wrong)));

        // Owner, 2026-11-04: the action that asked for the code continues; no second try.
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        (HttpResponseMessage _, string codes) = await ContinueAsync(owner, continuing, "/staff/account/recovery-codes");
        Assert.Equal(10, RecoveryCode.Matches(codes).Count);
        Assert.Contains("shown only once", codes, StringComparison.Ordinal);
    }

    // Owner, 2026-11-04: "the invitation does not go through, I have to do it a 2nd time." It goes through after the code, once.
    [SqlServerFact]
    public async Task Invitation_ThatAsksForACode_GoesThroughAfterIt_Once()
    {
        Guid tenant = NewTenant("contco", "Cont Co");
        (CookieClient browser, string key) = await OwnerAsync(tenant, "contco");
        using CookieClient owner = browser;
        await AgeSecondFactorAsync(tenant);

        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Warehouse worker</option>").Groups["id"].Value;
        (HttpResponseMessage asked, string _) = await owner.PostAsync("/staff/people/invite", people,
            ("fullName", "Henry Louis"), ("email", "henry@contco.example"), ("language", "fr"), ("roleId", role), ("scope", "tenant"));
        Assert.StartsWith("/staff/confirm?", asked.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.NotNull(owner.Cookie(OperationsCookies.StepUp));
        Assert.DoesNotContain("henry", asked.Headers.Location!.OriginalString, StringComparison.OrdinalIgnoreCase);

        (HttpResponseMessage _, string confirm) = await owner.GetAsync(asked.Headers.Location!.OriginalString);
        (HttpResponseMessage _, string continuing) = await owner.PostAsync("/staff/confirm", confirm, ("code", Code(key, DateTime.UtcNow.AddSeconds(30))), ("returnUrl", "/staff/people"), ("step", StepOf(confirm)));
        Assert.Contains("data-stepup-continue", continuing, StringComparison.Ordinal);
        Assert.Contains("ops-stepup-continue.js", continuing, StringComparison.Ordinal);
        Assert.Null(owner.Cookie(OperationsCookies.StepUp));

        (HttpResponseMessage invited, string _) = await ContinueAsync(owner, continuing, "/staff/people/invite");
        Assert.Contains("?done=invited", invited.Headers.Location?.OriginalString, StringComparison.Ordinal);
        Assert.Equal("henry@contco.example", _host.Mailer.Invitations.Last().ToAddress);

        // Once only: the code page again has nothing waiting, and nothing is sent again.
        int sent = _host.Mailer.Invitations.Count;
        (HttpResponseMessage _, string again) = await owner.GetAsync("/staff/confirm?returnUrl=%2Fstaff%2Fpeople");
        (HttpResponseMessage _, string nothing) = await owner.PostAsync("/staff/confirm", again, ("code", Code(key, DateTime.UtcNow.AddSeconds(60))), ("returnUrl", "/staff/people"));
        Assert.DoesNotContain("data-stepup-continue", nothing, StringComparison.Ordinal);
        Assert.Equal(sent, _host.Mailer.Invitations.Count);
    }

    // Review, 2026-11-04: an action left on its code page is never sent by a code entered elsewhere, and an upload that asks drops it.
    [SqlServerFact]
    public async Task AbandonedAction_IsNotSent_ByACodeForSomethingElse()
    {
        Guid tenant = NewTenant("leftco", "Left Co");
        (CookieClient browser, string key) = await OwnerAsync(tenant, "leftco");
        using CookieClient owner = browser;
        await AgeSecondFactorAsync(tenant);

        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Warehouse worker</option>").Groups["id"].Value;
        int sent = _host.Mailer.Invitations.Count;
        (HttpResponseMessage asked, string _) = await owner.PostAsync("/staff/people/invite", people,
            ("fullName", "Iris Noel"), ("email", "iris@leftco.example"), ("language", "fr"), ("roleId", role), ("scope", "tenant"));
        Assert.NotNull(owner.Cookie(OperationsCookies.StepUp));

        // The code page opened by hand, without the step of that action: the code works, nothing waiting is sent.
        (HttpResponseMessage _, string direct) = await owner.GetAsync("/staff/confirm?returnUrl=%2Fstaff%2Fpeople");
        Assert.DoesNotContain("name=\"step\"", direct, StringComparison.Ordinal);
        (HttpResponseMessage confirmed, string done) = await owner.PostAsync("/staff/confirm", direct, ("code", Code(key, DateTime.UtcNow.AddSeconds(30))), ("returnUrl", "/staff/people"));
        Assert.Equal(HttpStatusCode.Redirect, confirmed.StatusCode);
        Assert.DoesNotContain("data-stepup-continue", done, StringComparison.Ordinal);
        Assert.Null(owner.Cookie(OperationsCookies.StepUp));
        Assert.Equal(sent, _host.Mailer.Invitations.Count);
    }

    // Owner, 2026-11-05: "the email never reaches"; "give user a way to fix the email in case there was an error".
    [SqlServerFact]
    public async Task Invitation_ThatDidNotLeave_IsSentAgain_ToACorrectedAddress_AndOnlyTheNewestLinkWorks()
    {
        Guid tenant = NewTenant("typoco", "Typo Co");
        (CookieClient browser, string _) = await OwnerAsync(tenant, "typoco");
        using CookieClient owner = browser;

        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Warehouse worker</option>").Groups["id"].Value;
        int sent = _host.Mailer.Invitations.Count;

        // The mail server refuses: the person is saved, and the page says so next to the way to send it again.
        _host.Mailer.FailInvitations = true;
        HttpResponseMessage invited;

        try
        {
            (invited, string _) = await owner.PostAsync("/staff/people/invite", people,
                ("fullName", "Jean Baptiste"), ("email", "jean@typoco.exampel"), ("language", "fr"), ("roleId", role), ("scope", "tenant"));
        }
        finally
        {
            _host.Mailer.FailInvitations = false;
        }

        Assert.EndsWith("?done=invited_not_sent", invited.Headers.Location?.OriginalString, StringComparison.Ordinal);
        string member = invited.Headers.Location!.OriginalString.Split('?')[0];
        (HttpResponseMessage _, string page) = await owner.GetAsync(invited.Headers.Location!.OriginalString);
        Assert.Contains("The invitation email could not be sent.", page, StringComparison.Ordinal);
        Assert.Contains("action=\"" + member + "/invitation\"", page, StringComparison.Ordinal);
        Assert.Contains("value=\"jean@typoco.exampel\"", page, StringComparison.Ordinal);
        Assert.Equal(sent, _host.Mailer.Invitations.Count);

        // Another staff member's address is refused; the corrected one gets the link.
        (HttpResponseMessage _, string taken) = await owner.PostAsync(member + "/invitation", page, ("email", "grace@typoco.example"));
        Assert.Contains("Someone on the staff already uses this email.", taken, StringComparison.Ordinal);
        (HttpResponseMessage resent, string _) = await owner.PostAsync(member + "/invitation", page, ("email", "jean@typoco.example"));
        Assert.Equal(member + "?done=invitation", resent.Headers.Location?.OriginalString);
        Assert.Equal("jean@typoco.example", _host.Mailer.Invitations.Last().ToAddress);
        string first = _host.Mailer.Invitations.Last().Link;
        (HttpResponseMessage _, string corrected) = await owner.GetAsync(resent.Headers.Location!.OriginalString);
        Assert.Contains("jean@typoco.example ·", corrected, StringComparison.Ordinal);
        Assert.Contains("Only this newest link works.", corrected, StringComparison.Ordinal);

        // Sent again: only the newest link works.
        await owner.PostAsync(member + "/invitation", corrected, ("email", "jean@typoco.example"));
        string newest = _host.Mailer.Invitations.Last().Link;
        Assert.NotEqual(first, newest);

        using CookieClient old = _host.Browser("typoco.techcrafters.ltd");
        (HttpResponseMessage _, string oldPage) = await old.GetAsync(new Uri(first).PathAndQuery);
        await old.PostAsync("/invitation", oldPage, ("token", Uri.UnescapeDataString(first.Split("token=")[1])), ("password", Password));
        Assert.Null(old.Cookie(OperationsCookies.Session));

        using CookieClient jean = _host.Browser("typoco.techcrafters.ltd");
        await jean.AcceptInvitationAsync(newest, Password);
        Assert.NotNull(jean.Cookie(OperationsCookies.Session));

        // Set up: nothing left to send.
        (HttpResponseMessage _, string active) = await owner.GetAsync(member);
        Assert.DoesNotContain("/invitation\"", active, StringComparison.Ordinal);
        (HttpResponseMessage _, string none) = await owner.PostAsync(member + "/invitation", active, ("email", "jean@typoco.example"));
        Assert.Contains("there is no invitation to send", none, StringComparison.Ordinal);
    }

    // Review, 2026-11-05: sending the link again hands the person's roles to whoever reads that inbox, so it follows the rules of inviting them.
    [SqlServerFact]
    public async Task Invitation_IsSentAgain_OnlyBySomeoneWhoCouldInviteThePerson()
    {
        Guid tenant = NewTenant("hireco", "Hire Co");
        (CookieClient browser, string _) = await OwnerAsync(tenant, "hireco");
        using CookieClient owner = browser;

        // A recruiter may invite and give roles, but holds nothing a warehouse worker or an Administrator gives.
        (HttpResponseMessage _, string form) = await owner.GetAsync("/staff/roles/new");
        await owner.PostAsync("/staff/roles/save", form, ("name", "Recruiter"),
            ("permissions", "ops.staff.view"), ("permissions", "ops.staff.invite"), ("permissions", "ops.roles.view"), ("permissions", "ops.roles.grant"));
        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string Role(string name) => Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">" + name + "</option>").Groups["id"].Value;
        async Task<string> InviteAsync(string name, string email, string role)
        {
            (HttpResponseMessage invited, string _) = await owner.PostAsync("/staff/people/invite", people,
                ("fullName", name), ("email", email), ("language", "en"), ("roleId", Role(role)), ("scope", "tenant"));
            return invited.Headers.Location!.OriginalString.Split('?')[0];
        }

        await InviteAsync("Rachel Recruiter", "rachel@hireco.example", "Recruiter");
        string recruiterLink = _host.Mailer.Invitations.Last().Link;
        string worker = await InviteAsync("Will Worker", "will@hireco.example", "Warehouse worker");
        string administrator = await InviteAsync("Alma Admin", "alma@hireco.example", "Administrator");

        // With Require MFA off, nobody sets up an app and the fresh confirmation is the password.
        (HttpResponseMessage _, string settings) = await owner.GetAsync("/staff/settings");
        (HttpResponseMessage saved, string _) = await owner.PostAsync("/staff/settings", settings,
            ("currencyCode", "HTG"), ("weightUnit", "Pound"), ("dimensionUnit", "Inch"), ("allowCollect", "true"), ("pickup", "true"), ("homeDelivery", "true"),
            ("shipmentPrefix", "SH"), ("receivingPrefix", "RC"), ("invoicePrefix", "INV"), ("paymentPrefix", "PAY"), ("requireMfa", "false"));
        Assert.Equal("/staff/settings?done=1", saved.Headers.Location?.OriginalString);

        using CookieClient rachel = _host.Browser("hireco.techcrafters.ltd");
        (HttpResponseMessage _, string invitation) = await rachel.GetAsync(new Uri(recruiterLink).PathAndQuery);
        (HttpResponseMessage accepted, string _) = await rachel.PostAsync("/invitation", invitation, ("token", Uri.UnescapeDataString(recruiterLink.Split("token=")[1])), ("password", Password));

        Assert.DoesNotContain("/staff/sign-in/enrol", accepted.Headers.Location?.OriginalString ?? string.Empty, StringComparison.Ordinal);

        Assert.NotNull(rachel.Cookie(OperationsCookies.Session));
        await EnrolAsync(rachel);

        int sent = _host.Mailer.Invitations.Count;
        (HttpResponseMessage _, string workerPage) = await rachel.GetAsync(worker);
        Assert.Contains("Will Worker", workerPage, StringComparison.Ordinal);
        string refused = await ConfirmedAsync(rachel, Password, worker + "/invitation", workerPage, ("email", "rachel.friend@hireco.example"));
        Assert.Contains("Your role does not allow this.", refused, StringComparison.Ordinal);

        // An Administrator's invitation is the Owner's to send: not even offered.
        (HttpResponseMessage _, string administratorPage) = await rachel.GetAsync(administrator);
        Assert.DoesNotContain(administrator + "/invitation", administratorPage, StringComparison.Ordinal);
        string ownerOnly = await ConfirmedAsync(rachel, Password, administrator + "/invitation", administratorPage, ("email", "rachel.friend@hireco.example"));
        Assert.Contains("Only the company owner can do this.", ownerOnly, StringComparison.Ordinal);
        Assert.Equal(sent, _host.Mailer.Invitations.Count);

        // The Owner may: Will's address is untouched by the refusals.
        (HttpResponseMessage _, string mine) = await owner.GetAsync(worker);
        Assert.Contains("will@hireco.example ·", mine, StringComparison.Ordinal);
        Assert.Contains(worker + "/invitation", mine, StringComparison.Ordinal);
    }

    // Owner, 2026-11-05: a fixed typo or a lost email, never a mail flood: five links an hour, the first invitation included.
    [SqlServerFact]
    public async Task Invitation_IsSentAgain_AtMostFiveTimesAnHour()
    {
        Guid tenant = NewTenant("floodco", "Flood Co");
        (CookieClient browser, string _) = await OwnerAsync(tenant, "floodco");
        using CookieClient owner = browser;

        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string role = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Warehouse worker</option>").Groups["id"].Value;
        (HttpResponseMessage invited, string _) = await owner.PostAsync("/staff/people/invite", people,
            ("fullName", "Rose Pierre"), ("email", "rose@floodco.example"), ("language", "fr"), ("roleId", role), ("scope", "tenant"));
        string member = invited.Headers.Location!.OriginalString.Split('?')[0];
        (HttpResponseMessage _, string page) = await owner.GetAsync(member);

        for (int send = 0; send < 4; send++)
        {
            (HttpResponseMessage resent, string _) = await owner.PostAsync(member + "/invitation", page, ("email", "rose@floodco.example"));
            Assert.Equal(member + "?done=invitation", resent.Headers.Location?.OriginalString);
        }

        int sent = _host.Mailer.Invitations.Count;
        (HttpResponseMessage _, string refused) = await owner.PostAsync(member + "/invitation", page, ("email", "rose@floodco.example"));
        Assert.Contains("Wait a while before sending it again.", refused, StringComparison.Ordinal);
        Assert.Equal(sent, _host.Mailer.Invitations.Count);
    }

    // Sends a form; when it asks for a fresh code, gives it and lets the action continue.
    private static async Task<string> ConfirmedAsync(CookieClient browser, string code, string action, string page, params (string Name, string Value)[] fields)
    {
        (HttpResponseMessage response, string html) = await browser.PostAsync(action, page, fields);

        if (response.Headers.Location?.OriginalString is not { } location || !location.StartsWith("/staff/confirm?", StringComparison.Ordinal))
        {
            return html;
        }

        (HttpResponseMessage _, string confirm) = await browser.GetAsync(location);
        (HttpResponseMessage _, string continuing) = await browser.PostAsync("/staff/confirm", confirm, ("code", code), ("returnUrl", "/staff/people"), ("step", StepOf(confirm)));
        (HttpResponseMessage _, string result) = await ContinueAsync(browser, continuing, action);
        return result;
    }

    private static string StepOf(string page) => Regex.Match(page, "name=\"step\" value=\"(?<step>[0-9a-f]{32})\"").Groups["step"].Value;

    // The continue page as its script sends it: its own form, with its fresh token and the kept fields.
    private static async Task<(HttpResponseMessage Response, string Html)> ContinueAsync(CookieClient browser, string page, string action)
    {
        Match form = Regex.Match(page, "<form method=\"post\" action=\"(?<action>[^\"]+)\"[^>]*data-stepup-continue[^>]*>(?<body>.*?)</form>", RegexOptions.Singleline);
        Assert.True(form.Success, "the continue form");
        Assert.Equal(action, form.Groups["action"].Value);
        (string Name, string Value)[] fields = Regex.Matches(form.Groups["body"].Value, "<input type=\"hidden\" name=\"(?<name>[^\"]+)\" value=\"(?<value>[^\"]*)\"")
            .Where(match => match.Groups["name"].Value != "__RequestVerificationToken")
            .Select(match => (match.Groups["name"].Value, match.Groups["value"].Value))
            .ToArray();
        return await browser.PostAsync(action, page, fields);
    }

    // Owner, R-6 (2026-10-21): the type and browser of a device; used from another country than its own, the device is blocked, the administrators
    // are told, and nobody signs in from it (even back home) until an administrator unblocks it with a fresh code.
    [SqlServerFact]
    public async Task Device_UsedFromAnotherCountry_IsBlocked_UntilAnAdministratorUnblocksIt()
    {
        Guid tenant = NewTenant("travelco", "Travel Co");
        (CookieClient browser, string key) = await OwnerAsync(tenant, "travelco");
        using CookieClient owner = browser;
        owner.Header("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0 Safari/537.36");
        owner.Header("CF-IPCountry", "US");

        (HttpResponseMessage _, string enrolPage) = await owner.GetAsync("/devices/enrol");
        Assert.Contains("value=\"laptop\"", enrolPage, StringComparison.Ordinal);
        Assert.DoesNotContain("value=\"scanner\"", enrolPage, StringComparison.Ordinal);
        await owner.PostAsync("/devices/enrol", enrolPage, ("name", "Front desk laptop"), ("kind", "laptop"));
        (HttpResponseMessage _, string devices) = await owner.GetAsync("/staff/devices");
        Assert.Contains("Front desk laptop", devices, StringComparison.Ordinal);
        Assert.Contains("of 5 licences in use", devices, StringComparison.Ordinal);
        Assert.Matches("<td[^>]*>D-0000", devices);
        Assert.Contains(">Laptop<", devices, StringComparison.Ordinal);
        Assert.Contains("<td>Chrome</td>", devices, StringComparison.Ordinal);
        Assert.Contains("<td>Grace Hopper, ", devices, StringComparison.Ordinal);
        Assert.Contains(">Free<", devices, StringComparison.Ordinal);
        string laptop = Regex.Match(devices, "href=\"/staff/devices/(?<id>[0-9a-f-]{36})\"[^>]*>Front desk laptop<").Groups["id"].Value;
        Assert.NotEmpty(laptop);

        // Signed out, then in again from another country: refused at once (no code asked), and the device is blocked.
        (HttpResponseMessage _, string home) = await owner.GetAsync("/staff");
        await owner.PostAsync("/staff/sign-out", home);
        owner.Header("CF-IPCountry", "FR");
        (HttpResponseMessage _, string signIn) = await owner.GetAsync("/staff");
        (HttpResponseMessage refused, string refusedPage) = await owner.PostAsync("/staff/sign-in", signIn, ("email", "grace@travelco.example"), ("password", Password));
        Assert.Null(refused.Headers.Location);
        Assert.Contains("This device is blocked because it was used from another country.", refusedPage, StringComparison.Ordinal);
        Assert.Null(owner.Cookie(OperationsCookies.Session));

        // Every administrator is told, with the device's page.
        await DrainAsync(tenant, "ops.devices.blocked.v1");
        Vixly.Operations.Application.Ports.OperationsDeviceBlockedMail told = Assert.Single(_host.Mailer.Blocked);
        Assert.Equal("grace@travelco.example", told.ToAddress);
        Assert.Equal("FR", told.Country);
        Assert.Equal("US", told.RegisteredCountry);
        Assert.EndsWith("/staff/devices/" + laptop, told.Link, StringComparison.Ordinal);

        // Back home, still refused: only an administrator lifts the block.
        owner.Header("CF-IPCountry", "US");
        (HttpResponseMessage _, string again) = await owner.PostAsync("/staff/sign-in", signIn, ("email", "grace@travelco.example"), ("password", Password));
        Assert.Contains("This device is blocked because it was used from another country.", again, StringComparison.Ordinal);

        // The Owner unblocks it from another approved computer, with a fresh code.
        using CookieClient office = _host.Browser("travelco.techcrafters.ltd");
        office.Header("CF-IPCountry", "US");
        (HttpResponseMessage _, string officeSignIn) = await office.GetAsync("/staff");
        (HttpResponseMessage password, string _) = await office.PostAsync("/staff/sign-in", officeSignIn, ("email", "grace@travelco.example"), ("password", Password));
        (HttpResponseMessage _, string verify) = await office.GetAsync(password.Headers.Location!.OriginalString);
        await office.PostAsync("/staff/sign-in/verify", verify, ("code", Code(key, DateTime.UtcNow.AddSeconds(30))));
        await EnrolAsync(office);
        (HttpResponseMessage _, string blockedPage) = await office.GetAsync("/staff/devices/" + laptop);
        Assert.Contains("Blocked: used from another country", blockedPage, StringComparison.Ordinal);
        (HttpResponseMessage _, string list) = await office.GetAsync("/staff/devices");
        Assert.Contains("data-status=\"blocked\"", list, StringComparison.Ordinal);
        // The code of the sign-in a moment ago may not be used twice: the test steps the app's clock back one step, as half a minute passing would.
        await using (SqlConnection connection = new(_database.ConnectionString))
        {
            await connection.OpenAsync();
            await using SqlCommand command = new("UPDATE ops.UserAuthenticatorApps SET LastAcceptedTimeStep = LastAcceptedTimeStep - 1 WHERE TenantId = @tenant", connection);
            command.Parameters.AddWithValue("@tenant", tenant);
            await command.ExecuteNonQueryAsync();
        }

        (HttpResponseMessage unblocked, string unblockPage) = await office.PostAsync("/staff/devices/" + laptop + "/unblock", blockedPage, ("code", Code(key, DateTime.UtcNow.AddSeconds(30))));
        Assert.True(unblocked.Headers.Location is not null, unblockPage.Contains("ops-editor__error", StringComparison.Ordinal) ? Regex.Match(unblockPage, "class=\"[^\"]*error[^\"]*\"[^>]*>(?<t>[^<]+)").Groups["t"].Value : "no redirect");
        Assert.Equal("/staff/devices?done=1", unblocked.Headers.Location?.OriginalString);

        // The laptop signs in again from home, with the code as always for the Owner.
        (HttpResponseMessage back, string _) = await owner.PostAsync("/staff/sign-in", signIn, ("email", "grace@travelco.example"), ("password", Password));
        Assert.StartsWith("/staff/sign-in/verify", back.Headers.Location?.OriginalString, StringComparison.Ordinal);
        (HttpResponseMessage _, string history) = await office.GetAsync("/staff/audit?area=auth");
        Assert.Contains("ops.auth.device_blocked", history, StringComparison.Ordinal);
    }

    // Owner, R-6: signed in without the device, then the device's cookie from another country: the session ends and the device is blocked.
    [SqlServerFact]
    public async Task SignIn_WithoutTheDevice_ThenItsCookieFromAnotherCountry_BlocksTheDevice()
    {
        Guid tenant = NewTenant("sneakco", "Sneak Co");
        (CookieClient browser, string key) = await OwnerAsync(tenant, "sneakco");
        using CookieClient owner = browser;
        owner.Header("CF-IPCountry", "US");
        (HttpResponseMessage _, string enrolPage) = await owner.GetAsync("/devices/enrol");
        await owner.PostAsync("/devices/enrol", enrolPage, ("name", "Desk"), ("kind", "desktop"));
        string deviceCookie = owner.Cookie(OperationsCookies.Device)!;

        // No country header at all (not through Cloudflare) tells nothing: the session goes on.
        owner.Header("CF-IPCountry", null);
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/staff/devices")).Response.StatusCode);

        using CookieClient abroad = _host.Browser("sneakco.techcrafters.ltd");
        abroad.Header("CF-IPCountry", "FR");
        (HttpResponseMessage _, string signIn) = await abroad.GetAsync("/staff");
        (HttpResponseMessage password, string _) = await abroad.PostAsync("/staff/sign-in", signIn, ("email", "grace@sneakco.example"), ("password", Password));
        (HttpResponseMessage _, string verify) = await abroad.GetAsync(password.Headers.Location!.OriginalString);
        await abroad.PostAsync("/staff/sign-in/verify", verify, ("code", Code(key, DateTime.UtcNow.AddSeconds(30))));
        Assert.NotNull(abroad.Cookie(OperationsCookies.Session));

        abroad.Cookies.Add(new Uri("https://sneakco.techcrafters.ltd/"), new System.Net.Cookie(OperationsCookies.Device, deviceCookie) { Secure = true, Path = "/" });
        (HttpResponseMessage ended, string _) = await abroad.GetAsync("/staff/devices");

        Assert.Equal("/staff?blocked=1", ended.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string why) = await abroad.GetAsync("/staff?blocked=1");
        Assert.Contains("This device is blocked because it was used from another country.", why, StringComparison.Ordinal);

        // The device's own session (back home) ends too at its next check: the device is blocked for everyone.
        owner.Header("CF-IPCountry", "US");
        (HttpResponseMessage _, string activity) = await abroad.GetAsync("/staff/activity");
        Assert.DoesNotContain("Still signed in", activity, StringComparison.Ordinal);
        await DrainAsync(tenant, "ops.devices.blocked.v1");
        Assert.Single(_host.Mailer.Blocked, mail => mail.ToAddress == "grace@sneakco.example");
    }

    // What the outbox worker does: runs the messages of one type for one company.
    private async Task DrainAsync(Guid tenant, string type)
    {
        await using Microsoft.Extensions.DependencyInjection.AsyncServiceScope scope = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.CreateAsyncScope(_host.Services);
        IServiceProvider services = scope.ServiceProvider;
        Vixly.Operations.Infrastructure.Persistence.OperationsDbContext context = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<Vixly.Operations.Infrastructure.Persistence.OperationsDbContext>(services);
        List<Vixly.Operations.Domain.Messaging.OperationsOutboxMessage> messages = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(
            context.OutboxMessages.Where(message => message.Type == type && message.TenantId == tenant));
        Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<Vixly.Operations.Application.Ports.IOperationsTenantScope>(services).Enter(tenant);

        foreach (Vixly.Operations.Domain.Messaging.OperationsOutboxMessage message in messages)
        {
            await Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetServices<Vixly.Operations.Application.Messaging.IOperationsOutboxHandler>(services)
                .Single(handler => handler.MessageType == type).HandleAsync(message, CancellationToken.None);
        }
    }

    [SqlServerFact]
    public async Task PostWithoutTheFormToken_IsRefused_EvenWithNoOtherField()
    {
        Guid tenant = NewTenant("tokenco", "Token Co");
        (CookieClient browser, string _) = await OwnerAsync(tenant, "tokenco");
        using CookieClient owner = browser;

        (HttpResponseMessage refused, string _) = await owner.PostAsync("/staff/account/recovery-codes", string.Empty);
        (HttpResponseMessage pay, string _) = await owner.PostAsync($"/staff/billing/invoices/{FakeCompanyClient.InvoiceId}/pay", string.Empty);

        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, pay.StatusCode);
    }

    [SqlServerFact]
    public async Task ConfirmPage_NeverSendsAnywhereElse()
    {
        Guid tenant = NewTenant("redirco", "Redir Co");
        (CookieClient browser, string key) = await OwnerAsync(tenant, "redirco");
        using CookieClient owner = browser;

        (HttpResponseMessage _, string confirm) = await owner.GetAsync("/staff/confirm?returnUrl=https://evil.example/");
        Assert.Contains("value=\"/staff\"", confirm, StringComparison.Ordinal);
        (HttpResponseMessage confirmed, string _) = await owner.PostAsync("/staff/confirm", confirm, ("code", Code(key, DateTime.UtcNow.AddSeconds(30))), ("returnUrl", "//evil.example/"));
        Assert.Equal("/staff", confirmed.Headers.Location?.OriginalString);
    }

    [SqlServerFact]
    public async Task Ownership_GoesToAnAdministratorWithAnAuthenticatorApp()
    {
        Guid tenant = NewTenant("handco", "Hand Co");
        (CookieClient browser, string _) = await OwnerAsync(tenant, "handco");
        using CookieClient owner = browser;

        (HttpResponseMessage _, string people) = await owner.GetAsync("/staff/people");
        string administrator = Regex.Match(people, "<option value=\"(?<id>[0-9a-f-]{36})\">Administrator</option>").Groups["id"].Value;
        (HttpResponseMessage invited, string _) = await owner.PostAsync("/staff/people/invite", people,
            ("fullName", "Katherine Johnson"), ("email", "katherine@handco.example"), ("language", "en"), ("roleId", administrator), ("scope", "tenant"));
        string member = invited.Headers.Location!.OriginalString.Split('?')[0];

        // No authenticator app yet: no transfer offered, and a forced post is refused
        (HttpResponseMessage _, string page) = await owner.GetAsync(member);
        Assert.DoesNotContain("/transfer", page, StringComparison.Ordinal);
        (HttpResponseMessage _, string refused) = await owner.PostAsync(member + "/transfer", page, ("confirm", "true"));
        Assert.Contains("Ownership can go only to an active Administrator", refused, StringComparison.Ordinal);

        // An Administrator must enrol an authenticator app at the first sign-in
        string link = _host.Mailer.Invitations.Last().Link;
        using CookieClient katherine = _host.Browser("handco.techcrafters.ltd");
        (HttpResponseMessage _, string invitation) = await katherine.GetAsync(new Uri(link).PathAndQuery);
        (HttpResponseMessage accepted, string _) = await katherine.PostAsync("/invitation", invitation, ("token", Uri.UnescapeDataString(link.Split("token=")[1])), ("password", Password));
        Assert.StartsWith("/staff/sign-in/enrol", accepted.Headers.Location!.OriginalString, StringComparison.Ordinal);
        (HttpResponseMessage _, string enrol) = await katherine.GetAsync(accepted.Headers.Location!.OriginalString);
        await katherine.PostAsync("/staff/sign-in/enrol", enrol, ("code", Code(ManualKey.Match(enrol).Groups["key"].Value, DateTime.UtcNow)));
        Assert.NotNull(katherine.Cookie(OperationsCookies.Session));

        (HttpResponseMessage _, string ready) = await owner.GetAsync(member);
        Assert.Contains(member + "/transfer", ready, StringComparison.Ordinal);
        (HttpResponseMessage moved, string _) = await owner.PostAsync(member + "/transfer", ready, ("confirm", "true"));
        Assert.Equal(member + "?done=transferred", moved.Headers.Location?.OriginalString);

        // The former Owner is now an Administrator and cannot change the new Owner
        (HttpResponseMessage _, string after) = await owner.GetAsync(member);
        Assert.Contains("<strong>Owner</strong>", after, StringComparison.Ordinal);
        Assert.DoesNotContain(member + "/status", after, StringComparison.Ordinal);
        (HttpResponseMessage _, string list) = await owner.GetAsync("/staff/people");
        Assert.Contains("Katherine Johnson", list, StringComparison.Ordinal);
    }

    private static string Code(string manualKey, DateTime at) => new Totp(Base32Encoding.ToBytes(manualKey)).ComputeTotp(at);

    private Guid NewTenant(string slug, string company)
    {
        Guid tenant = Guid.NewGuid();
        _host.Platform.Tenant(slug, tenant, "active");
        _host.Platform.Accounts[tenant] = new OperationsTenantAccount(tenant, slug, company + " LLC", company, "en", "Grace Hopper", "grace@" + slug + ".example");
        return tenant;
    }

    // The sign-in code is older than the step-up window (5 minutes).
    private async Task AgeSecondFactorAsync(Guid tenant)
    {
        await using SqlConnection connection = new(_database.ConnectionString);
        await connection.OpenAsync();
        await using SqlCommand command = new("UPDATE ops.UserSessions SET SecondFactorUtc = DATEADD(MINUTE, -10, SecondFactorUtc) WHERE TenantId = @tenant", connection);
        command.Parameters.AddWithValue("@tenant", tenant);
        Assert.True(await command.ExecuteNonQueryAsync() > 0);
    }

    private static async Task EnrolAsync(CookieClient browser)
    {
        (HttpResponseMessage _, string page) = await browser.GetAsync("/devices/enrol");
        await browser.PostAsync("/devices/enrol", page, ("name", "Laptop"), ("kind", "pc"));
        Assert.NotNull(browser.Cookie(OperationsCookies.Device));
    }

    // The Owner accepts the invitation, enrols an authenticator app and a computer.
    private async Task<(CookieClient Browser, string Key)> OwnerAsync(Guid tenant, string slug)
    {
        await _host.InviteOwnerAsync(tenant);
        CookieClient browser = _host.Browser(slug + ".techcrafters.ltd");
        string link = _host.Mailer.Invitations.Last(invitation => invitation.Link.Contains(slug, StringComparison.Ordinal)).Link;
        (HttpResponseMessage _, string invitation) = await browser.GetAsync(new Uri(link).PathAndQuery);
        (HttpResponseMessage accepted, string _) = await browser.PostAsync("/invitation", invitation, ("token", Uri.UnescapeDataString(link.Split("token=")[1])), ("password", Password));
        (HttpResponseMessage _, string enrol) = await browser.GetAsync(accepted.Headers.Location!.OriginalString);
        string key = ManualKey.Match(enrol).Groups["key"].Value;
        await browser.PostAsync("/staff/sign-in/enrol", enrol, ("code", Code(key, DateTime.UtcNow)));
        Assert.NotNull(browser.Cookie(OperationsCookies.Session));
        await EnrolAsync(browser);
        return (browser, key);
    }
}
