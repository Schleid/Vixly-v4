using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using OtpNet;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Web.Hosting;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsSettingsHttpTests.cs
//
// PURPOSE:
// Proves settings, company, billing, the payment gate and the audit log end to end (Slice 1E).
//
// RESPONSIBILITIES:
// - Settings are saved and the setup checklist moves; the audit log shows the change
// - Company contacts and a change request with proof go to Platform with the step-up
// - Billing shows the invoice, sends to the pay link and serves the PDF; only the Owner and Administrators see it
// - While a payment is due, the Owner lands on billing and other staff on the limited page
//
// IMPORTANT NOTES:
// - Real pipeline, real database (VIXLY_TEST_SQL_SERVER); Platform and mail are stood in
// =========================================================
public sealed class OperationsSettingsHttpTests : IClassFixture<OperationsWebDatabase>, IAsyncLifetime
{
    private const string Password = "harbour lights at dawn";

    private static readonly Regex ManualKey = new("<code>(?<key>[A-Z2-7]{16,})</code>", RegexOptions.CultureInvariant);

    private readonly OperationsWebDatabase _database;

    private OperationsWebTestHost _host = null!;

    // The authenticator key of the last owner signed in (owner, 2026-11-19: plan changes ask for a code).
    private string _ownerKey = string.Empty;

    public OperationsSettingsHttpTests(OperationsWebDatabase database)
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
    public async Task Settings_AreSaved_TheChecklistMoves_AndTheHistoryShowsIt()
    {
        NewTenant("setco", "Set Co");
        using CookieClient owner = await OwnerAsync("setco");

        (HttpResponseMessage _, string home) = await owner.GetAsync("/staff");
        Assert.Matches("<a href=\"/staff/settings\"[^>]*>(?:(?!</a>).)*Choose the currency and units", home);

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/settings");
        (HttpResponseMessage _, string same) = await owner.PostAsync("/staff/settings", page, Fields("A", "A"));
        Assert.Contains("Each prefix must be different.", same, StringComparison.Ordinal);
        (HttpResponseMessage saved, string _) = await owner.PostAsync("/staff/settings", page, Fields("ENV", "RC"));
        Assert.Equal("/staff/settings?done=1", saved.Headers.Location?.OriginalString);

        (HttpResponseMessage _, string after) = await owner.GetAsync("/staff/settings");
        Assert.Matches("<option value=\"HTG\" selected", after);
        Assert.Matches("<option value=\"Pound\" selected", after);
        Assert.Contains("value=\"ENV\"", after, StringComparison.Ordinal);
        (HttpResponseMessage _, string done) = await owner.GetAsync("/staff");
        Assert.Matches("✓</span> Choose the currency and units", done);

        (HttpResponseMessage _, string history) = await owner.GetAsync("/staff/audit?area=settings");
        Assert.Contains("ops.settings.changed", history, StringComparison.Ordinal);
        Assert.Contains("Grace Hopper", history, StringComparison.Ordinal);
        (HttpResponseMessage _, string roles) = await owner.GetAsync("/staff/audit?area=roles");
        Assert.DoesNotContain("ops.settings.changed", roles, StringComparison.Ordinal);
    }

    // Owner, 2026-10-22: "Require MFA: Yes/No". With No, someone without an authenticator confirms with the password.
    [SqlServerFact]
    public async Task RequireMfaNo_IsSavedByTheOwner_AndStaffWithoutAnAppConfirmWithThePassword()
    {
        NewTenant("mfaco", "Mfa Co");
        using CookieClient owner = await OwnerAsync("mfaco");
        using CookieClient ada = await StaffAsync(owner, "mfaco");

        (HttpResponseMessage _, string before) = await ada.GetAsync("/staff/confirm?returnUrl=/staff/account");
        Assert.DoesNotContain("type=\"password\"", before, StringComparison.Ordinal);

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/settings");
        Assert.Matches("name=\"requireMfa\" value=\"true\" checked", page);
        (HttpResponseMessage saved, string _) = await owner.PostAsync("/staff/settings", page, Fields("SH", "RC").Append(("requireMfa", "false")).ToArray());
        Assert.Equal("/staff/settings?done=1", saved.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string after) = await owner.GetAsync("/staff/settings");
        Assert.Matches("name=\"requireMfa\" value=\"false\" checked", after);

        (HttpResponseMessage _, string confirm) = await ada.GetAsync("/staff/confirm?returnUrl=/staff/account");
        Assert.Contains("type=\"password\"", confirm, StringComparison.Ordinal);
        (HttpResponseMessage wrong, string refused) = await ada.PostAsync("/staff/confirm", confirm, ("code", "not the password at all"), ("returnUrl", "/staff/account"));
        Assert.Null(wrong.Headers.Location);
        (HttpResponseMessage right, string _) = await ada.PostAsync("/staff/confirm", refused, ("code", Password), ("returnUrl", "/staff/account"));
        Assert.Equal("/staff/account", right.Headers.Location?.OriginalString);
    }

    // Owner, 2026-10-27: the inactivity sign-out is a setting the company's security administrator manages, no longer fixed in the code.
    [SqlServerFact]
    public async Task IdleTimes_AreSetInSettings_AndThePagesFollowThem()
    {
        NewTenant("idleco", "Idle Co");
        using CookieClient owner = await OwnerAsync("idleco");

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/settings");
        Assert.Contains("data-idle-warn=\"780\" data-idle-end=\"900\"", page, StringComparison.Ordinal);
        Assert.Matches("name=\"staffIdle\"[^>]*value=\"15\"", page);
        Assert.Matches("name=\"customerIdle\"[^>]*value=\"60\"", page);

        (HttpResponseMessage refused, string tooShort) = await owner.PostAsync("/staff/settings", page,
            Fields("SH", "RC").Concat(new[] { ("staffIdle", "3"), ("customerIdle", "60"), ("idleWarn", "2") }).ToArray());
        Assert.Null(refused.Headers.Location);
        Assert.Contains("Staff sign-out after inactivity must be between 5 and 60 minutes.", tooShort, StringComparison.Ordinal);

        (HttpResponseMessage saved, string _) = await owner.PostAsync("/staff/settings", page,
            Fields("SH", "RC").Concat(new[] { ("staffIdle", "20"), ("customerIdle", "90"), ("idleWarn", "3") }).ToArray());
        Assert.Equal("/staff/settings?done=1", saved.Headers.Location?.OriginalString);

        (HttpResponseMessage _, string after) = await owner.GetAsync("/staff/settings");
        Assert.Contains("data-idle-warn=\"1020\" data-idle-end=\"1200\"", after, StringComparison.Ordinal);
        Assert.Matches("name=\"customerIdle\"[^>]*value=\"90\"", after);
    }

    [SqlServerFact]
    public async Task ShippingServices_ChosenByTheTenant_AreSavedAndShown()
    {
        NewTenant("shipco", "Ship Co");
        using CookieClient owner = await OwnerAsync("shipco");

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/services");
        Assert.Contains("Ocean full container", page, StringComparison.Ordinal);
        Assert.Contains("Priced by container", page, StringComparison.Ordinal);
        Assert.Contains("value=\"6000\"", page, StringComparison.Ordinal);
        // Owner, 2026-10-31: the label codes start from the catalogue's defaults; both ocean services share VXS.
        Assert.Contains("name=\"code_air_express\" value=\"VXE\"", page, StringComparison.Ordinal);
        Assert.Contains("name=\"code_ocean_full_container\" value=\"VXS\"", page, StringComparison.Ordinal);

        (HttpResponseMessage refused, string refusedPage) = await owner.PostAsync("/staff/services", page,
            ("offered", "air_standard"), ("code_air_standard", "VX1"), ("min_air_standard", "3"), ("max_air_standard", "5"), ("divisor_air_standard", "5000"),
            ("min_air_express", "2"), ("max_air_express", "3"), ("divisor_air_express", "6000"),
            ("min_ocean_consolidated", "14"), ("max_ocean_consolidated", "28"), ("divisor_ocean_consolidated", "1000"),
            ("min_ocean_full_container", "14"), ("max_ocean_full_container", "35"),
            ("min_ground", "1"), ("max_ground", "2"), ("divisor_ground", "5000"));
        Assert.Null(refused.Headers.Location);
        Assert.Contains("exactly 3 letters", refusedPage, StringComparison.Ordinal);

        (HttpResponseMessage saved, string _) = await owner.PostAsync("/staff/services", page,
            ("offered", "air_standard"), ("offered", "ground"), ("code_air_standard", "gla"),
            ("label_air_standard", "Air Miami"), ("min_air_standard", "3"), ("max_air_standard", "5"), ("divisor_air_standard", "5000"),
            ("min_air_express", "2"), ("max_air_express", "3"), ("divisor_air_express", "6000"),
            ("min_ocean_consolidated", "14"), ("max_ocean_consolidated", "28"), ("divisor_ocean_consolidated", "1000"),
            ("min_ocean_full_container", "14"), ("max_ocean_full_container", "35"),
            ("min_ground", "1"), ("max_ground", "2"), ("divisor_ground", "5000"));
        Assert.Equal("/staff/services?done=1", saved.Headers.Location?.OriginalString);

        (HttpResponseMessage _, string after) = await owner.GetAsync("/staff/services");
        Assert.Contains("value=\"Air Miami\"", after, StringComparison.Ordinal);
        Assert.Contains("name=\"code_air_standard\" value=\"GLA\"", after, StringComparison.Ordinal);
        Assert.Contains("name=\"code_ground\" value=\"VXG\"", after, StringComparison.Ordinal);
        Assert.Matches("value=\"ground\" checked", after);
        Assert.DoesNotMatch("value=\"air_express\" checked", after);
        (HttpResponseMessage _, string home) = await owner.GetAsync("/staff");
        Assert.Matches("✓</span> Choose your shipping services", home);
    }

    [SqlServerFact]
    public async Task Company_ContactsAndChangeRequest_GoToPlatform_WithStepUp()
    {
        NewTenant("compco", "Comp Co");
        using CookieClient owner = await OwnerAsync("compco");

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/company");
        Assert.Contains("Acme Freight SA", page, StringComparison.Ordinal);
        (HttpResponseMessage saved, string _) = await owner.PostAsync("/staff/company/contacts", page,
            ("billingName", "Ada Lovelace"), ("billingEmail", "ada@compco.example"), ("billingPhone", "+50922224444"), ("language", "fr"), ("timeZone", "America/Port-au-Prince"));
        Assert.Equal("/staff/company?done=saved", saved.Headers.Location?.OriginalString);
        var update = Assert.Single(_host.Company.Updates);
        Assert.True(update.Actor.StepUp);
        Assert.Equal("owner", update.Actor.Role);
        Assert.Equal("billing", Assert.Single(update.Contacts).Role);
        Assert.Equal("fr", update.Language);

        // 2026-10-25: the profile is saved directly; only the legal name goes through a request with proof.
        (HttpResponseMessage profile, string _) = await owner.PostAsync("/staff/company/profile", page,
            ("tradingName", "Acme Express"), ("email", "billing@acme.example"), ("phone", "+50922223333"), ("line1", "12 Rue Capois"), ("city", "Port-au-Prince"), ("country", "ht"));
        Assert.Equal("/staff/company?done=saved", profile.Headers.Location?.OriginalString);
        var saved2 = Assert.Single(_host.Company.Profiles);
        Assert.True(saved2.Actor.StepUp);
        Assert.Equal("HT", saved2.Input.CountryCode);
        Assert.Equal("Acme Express", saved2.Input.TradingName);

        (HttpResponseMessage sent, string _) = await owner.PostFormWithFileAsync("/staff/company/change", page, "proof", "proof.pdf", "application/pdf", Encoding.ASCII.GetBytes("%PDF-1.7 proof"),
            ("legalName", "Acme Freight Haiti SA"), ("reason", "New legal name"));
        Assert.Equal("/staff/company?done=change", sent.Headers.Location?.OriginalString);
        var change = Assert.Single(_host.Company.Changes);
        Assert.Equal("proof.pdf", change.Input.ProofFileName);
        Assert.Equal("Acme Freight Haiti SA", change.Input.LegalName);

        (HttpResponseMessage _, string waiting) = await owner.GetAsync("/staff/company");
        Assert.Contains("Waiting for support", waiting, StringComparison.Ordinal);
        Assert.Contains("/staff/company/change/withdraw", waiting, StringComparison.Ordinal);
    }

    // Owner, 2026-10-28: a document logo, shown on the company page once saved, with its black and white copy for labels and sample PDFs.
    [SqlServerFact]
    public async Task Company_DocumentLogo_IsShownOnceSaved_PrintsOnSamples_AndCanBeRemoved()
    {
        NewTenant("logoco", "Logo Co");
        using CookieClient owner = await OwnerAsync("logoco");

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/company");
        Assert.Contains("No document logo yet", page, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/company/document-logo")).Response.StatusCode);

        // A JPEG is refused: the label copy is made from a PNG.
        byte[] jpeg = { 0xFF, 0xD8, 0xFF, 0xE0, 0, 16, (byte)'J', (byte)'F', (byte)'I', (byte)'F', 0, 1, 1, 0, 0, 1, 0, 1, 0, 0, 0xFF, 0xD9 };
        Assert.Contains("must be a PNG", (await owner.PostFormWithFileAsync("/staff/company/document-logo", page, "logo", "logo.jpg", "image/jpeg", jpeg)).Html, StringComparison.Ordinal);

        byte[] png = Png(120, 40);
        (HttpResponseMessage saved, string _) = await owner.PostFormWithFileAsync("/staff/company/document-logo", page, "logo", "logo.png", "image/png", png);
        Assert.Equal("/staff/company?done=logo_saved#document-logo", saved.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string shown) = await owner.GetAsync("/staff/company?done=logo_saved");
        Assert.Contains("Document logo saved", shown, StringComparison.Ordinal);
        Assert.Contains("Logo saved and in use", shown, StringComparison.Ordinal);
        Assert.Contains("120 × 40 px", shown, StringComparison.Ordinal);
        Assert.Matches("src=\"/staff/company/document-logo\\?v=\\d+\"", shown);

        HttpResponseMessage logo = (await owner.GetAsync("/staff/company/document-logo")).Response;
        Assert.Equal("image/png", logo.Content.Headers.ContentType?.MediaType);
        Assert.Equal(png, await logo.Content.ReadAsByteArrayAsync());
        byte[] label = await (await owner.GetAsync("/staff/company/document-logo?label=true")).Response.Content.ReadAsByteArrayAsync();
        Assert.Equal((byte)1, label[24]);

        foreach (string sample in new[] { "/staff/company/document-logo/sample", "/staff/company/document-logo/sample-label" })
        {
            Assert.Equal("application/pdf", (await owner.GetAsync(sample)).Response.Content.Headers.ContentType?.MediaType);
        }

        (HttpResponseMessage removed, string _) = await owner.PostAsync("/staff/company/document-logo/remove", shown);
        Assert.Equal("/staff/company?done=logo_removed#document-logo", removed.Headers.Location?.OriginalString);
        Assert.Contains("No document logo yet", (await owner.GetAsync("/staff/company")).Html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAsync("/staff/company/document-logo")).Response.StatusCode);
    }

    // A blue and orange RGBA logo on a transparent background.
    private static byte[] Png(int width, int height)
    {
        using MemoryStream raw = new();

        for (int y = 0; y < height; y++)
        {
            raw.WriteByte(0);

            for (int x = 0; x < width; x++)
            {
                raw.Write(x < width / 3 ? new byte[] { 20, 40, 200, 255 } : x < width * 2 / 3 ? new byte[] { 250, 160, 10, 255 } : new byte[] { 0, 0, 0, 0 });
            }
        }

        using MemoryStream packed = new();

        using (System.IO.Compression.ZLibStream deflate = new(packed, System.IO.Compression.CompressionLevel.Fastest, leaveOpen: true))
        {
            deflate.Write(raw.ToArray());
        }

        byte[] header = new byte[13];
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(header, width);
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        (header[8], header[9]) = (8, 6);
        using MemoryStream png = new();
        png.Write(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });

        foreach ((string type, byte[] content) in new[] { ("IHDR", header), ("IDAT", packed.ToArray()), ("IEND", Array.Empty<byte>()) })
        {
            byte[] length = new byte[4];
            System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(length, content.Length);
            png.Write(length);
            png.Write(Encoding.ASCII.GetBytes(type));
            png.Write(content);
            uint crc = 0xFFFFFFFFu;

            foreach (byte value in Encoding.ASCII.GetBytes(type).Concat(content))
            {
                crc ^= value;

                for (int bit = 0; bit < 8; bit++)
                {
                    crc = (crc & 1) != 0 ? 0xEDB88320u ^ (crc >> 1) : crc >> 1;
                }
            }

            byte[] check = new byte[4];
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(check, crc ^ 0xFFFFFFFFu);
            png.Write(check);
        }

        return png.ToArray();
    }

    [SqlServerFact]
    public async Task Billing_ShowsTheInvoice_SendsToThePayLink_AndServesThePdf_ForTheOwnerOnly()
    {
        NewTenant("billco", "Bill Co");
        using CookieClient owner = await OwnerAsync("billco");

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/billing");
        Assert.Contains("VX-2026-0042", page, StringComparison.Ordinal);
        Assert.Contains("Payment late", page, StringComparison.Ordinal);
        // Owner, 2026-12-01: no redirect from the form (the browser refuses one to another site); the page opens the payment page itself.
        (HttpResponseMessage pay, string opening) = await owner.PostAsync($"/staff/billing/invoices/{FakeCompanyClient.InvoiceId}/pay", page);
        Assert.Equal(HttpStatusCode.OK, pay.StatusCode);
        string link = "https://pay.example/link/" + FakeCompanyClient.InvoiceId.ToString("N");
        Assert.Contains("<meta http-equiv=\"refresh\" content=\"0;url=" + link + "\"", opening, StringComparison.Ordinal);
        Assert.Contains("href=\"" + link + "\"", opening, StringComparison.Ordinal);
        Assert.Contains("Continue to payment", opening, StringComparison.Ordinal);
        (HttpResponseMessage pdf, string _) = await owner.GetAsync($"/staff/billing/documents/invoice/{FakeCompanyClient.DocumentId}");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);

        using CookieClient ada = await StaffAsync(owner, "billco");
        (HttpResponseMessage _, string refused) = await ada.GetAsync("/staff/billing");
        Assert.Contains("Only the Owner and Administrators see billing.", refused, StringComparison.Ordinal);
        Assert.DoesNotContain("VX-2026-0042", refused, StringComparison.Ordinal);
    }

    // Owner, 2026-11-19 (plan and licences): buy licences up to the limit, preview first, confirm with the code.
    [SqlServerFact]
    public async Task PlanAndLicences_PreviewThenConfirm_WithTheCode_AndNeverAboveTheLimit()
    {
        NewTenant("planco", "Plan Co");
        using CookieClient owner = await OwnerAsync("planco");

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/billing");
        Assert.Contains("Plan and licences", page, StringComparison.Ordinal);
        Assert.Contains("Your plan allows up to 12 licences", page, StringComparison.Ordinal);
        Assert.Contains("Buy licences", page, StringComparison.Ordinal);
        Assert.Contains("Current plan", page, StringComparison.Ordinal);
        Assert.Contains("data-relation=\"current\"", page, StringComparison.Ordinal);
        Assert.Contains(">Billing, plan and licences<", page, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/staff/devices\"", page, StringComparison.Ordinal);

        string plan = FakeCompanyClient.GrowthPlanId.ToString();
        (HttpResponseMessage _, string above) = await owner.PostAsync("/staff/billing/plan/preview", page, ("plan", plan), ("term", "monthly"), ("licences", "15"));
        Assert.Contains("Your plan does not allow that many licences.", above, StringComparison.Ordinal);

        (HttpResponseMessage _, string preview) = await owner.PostAsync("/staff/billing/plan/preview", page, ("plan", plan), ("term", "monthly"), ("licences", "12"));
        Assert.Contains("Before you confirm", preview, StringComparison.Ordinal);
        Assert.Contains("The change applies as soon as this invoice is paid.", preview, StringComparison.Ordinal);
        Assert.Empty(_host.Company.PlanChanges);

        (HttpResponseMessage _, string noCode) = await owner.PostAsync("/staff/billing/plan", preview, ("plan", plan), ("term", "monthly"), ("licences", "12"), ("code", "000000"));
        Assert.Empty(_host.Company.PlanChanges);
        Assert.Contains("Before you confirm", preview, StringComparison.Ordinal);

        (HttpResponseMessage done, string _) = await owner.PostAsync("/staff/billing/plan", noCode, ("plan", plan), ("term", "monthly"), ("licences", "12"),
            ("code", Code(_ownerKey, DateTime.UtcNow.AddSeconds(30))));
        Assert.Equal("/staff/billing?done=plan_waiting", done.Headers.Location?.OriginalString);
        Assert.Single(_host.Company.PlanChanges);

        // A sign-in form from an old page, sent while signed in (another tab): back to the workspace, no error.
        (HttpResponseMessage stale, string _) = await owner.PostAsync("/staff/sign-in", string.Empty, ("email", "owner@planco.example"), ("password", "x"));
        Assert.Equal("/staff", stale.Headers.Location?.OriginalString);

        using CookieClient ada = await StaffAsync(owner, "planco");
        (HttpResponseMessage _, string staffPage) = await ada.GetAsync("/staff/company");
        Assert.DoesNotContain("href=\"/staff/billing\"", staffPage, StringComparison.Ordinal);
        (HttpResponseMessage _, string refused) = await ada.PostAsync("/staff/billing/plan/preview", staffPage, ("plan", plan), ("term", "monthly"), ("licences", "11"));
        Assert.Contains("Only the Owner and Administrators see billing.", refused, StringComparison.Ordinal);
    }

    // Owner, 2026-12-03 (Terms 9.1): the Owner cancels at the end of the period and keeps it again, turns off automatic charging and removes a card,
    // each with the code; other staff never see the forms.
    [SqlServerFact]
    public async Task SelfService_OwnerCancelsAndKeeps_TurnsOffAutoCharge_AndRemovesACard()
    {
        NewTenant("selfco", "Self Co");
        using CookieClient owner = await OwnerAsync("selfco");
        _host.Company.CancelRequested = false;
        _host.Company.AutoCharge = true;

        (HttpResponseMessage _, string page) = await owner.GetAsync("/staff/billing");
        Assert.Contains("data-subscription-controls", page, StringComparison.Ordinal);
        Assert.Contains("Cancel at the end of the period", page, StringComparison.Ordinal);
        Assert.Contains("data-auto-charge=\"on\"", page, StringComparison.Ordinal);
        Assert.Contains("visa ending in 4242, expires 12/2030", page, StringComparison.Ordinal);

        (HttpResponseMessage _, string noCode) = await owner.PostAsync("/staff/billing/plan/cancel", page, ("reason", "Moving to another tool"), ("code", "000000"));
        Assert.False(_host.Company.CancelRequested);

        Assert.Equal("/staff/billing?done=cancel_requested",
            (await owner.PostAsync("/staff/billing/plan/cancel", noCode, ("code", Code(_ownerKey, DateTime.UtcNow.AddSeconds(30))))).Response.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string cancelled) = await owner.GetAsync("/staff/billing?done=cancel_requested");
        Assert.Contains("data-cancel-requested", cancelled, StringComparison.Ordinal);
        Assert.Contains("data-resume", cancelled, StringComparison.Ordinal);

        // Each of the other actions refuses a wrong code and changes nothing (one authenticator code per 30 seconds in a test).
        Assert.Equal(HttpStatusCode.OK, (await owner.PostAsync("/staff/billing/plan/resume", cancelled, ("code", "000000"))).Response.StatusCode);
        Assert.True(_host.Company.CancelRequested);
        Assert.Equal(HttpStatusCode.OK, (await owner.PostAsync("/staff/billing/plan/auto-charge-off", page, ("code", "000000"))).Response.StatusCode);
        Assert.True(_host.Company.AutoCharge);
        Assert.Equal(HttpStatusCode.OK, (await owner.PostAsync($"/staff/billing/plan/cards/{FakeCompanyClient.CardId}/remove", page, ("code", "000000"))).Response.StatusCode);
        Assert.Single(_host.Company.Cards);

        // Other staff never see the forms.
        using CookieClient ada = await StaffAsync(owner, "selfco");
        (HttpResponseMessage _, string staffPage) = await ada.GetAsync("/staff/billing");
        Assert.DoesNotContain("data-subscription-controls", staffPage, StringComparison.Ordinal);
        _host.Company.CancelRequested = false;
    }

    [SqlServerFact]
    public async Task PaymentDue_SendsTheOwnerToBilling_AndOtherStaffToTheLimitedPage()
    {
        Guid tenant = NewTenant("dueco", "Due Co");
        using CookieClient owner = await OwnerAsync("dueco");
        using CookieClient ada = await StaffAsync(owner, "dueco");

        _host.Platform.Tenant("dueco", tenant, "active", access: "payment_required");
        await _host.ForgetTenantAsync(tenant);

        (HttpResponseMessage toBilling, string _) = await owner.GetAsync("/staff/people");
        Assert.Equal("/staff/billing", toBilling.Headers.Location?.OriginalString);
        (HttpResponseMessage billing, string page) = await owner.GetAsync("/staff/billing");
        Assert.Equal(HttpStatusCode.OK, billing.StatusCode);
        Assert.Contains("Open billing", page, StringComparison.Ordinal);
        (HttpResponseMessage pay, string opening) = await owner.PostAsync($"/staff/billing/invoices/{FakeCompanyClient.InvoiceId}/pay", page);
        Assert.Equal(HttpStatusCode.OK, pay.StatusCode);
        Assert.Contains("content=\"0;url=https://pay.example/", opening, StringComparison.Ordinal);

        (HttpResponseMessage limited, string _) = await ada.GetAsync("/staff/site");
        Assert.Equal("/staff/limited", limited.Headers.Location?.OriginalString);
        (HttpResponseMessage _, string why) = await ada.GetAsync("/staff/limited");
        Assert.Contains("The Owner or an Administrator can pay from the billing page.", why, StringComparison.Ordinal);
    }

    // Owner, 2026-11-08: read-only for an unpaid invoice says so, since when and until when; billing is linked for the Owner, others are told who can pay.
    [SqlServerFact]
    public async Task ReadOnlyForAnUnpaidInvoice_SaysWhyAndSinceWhen_AndLinksBillingForTheOwnerOnly()
    {
        Guid tenant = NewTenant("unpaidco", "Unpaid Co");
        using CookieClient owner = await OwnerAsync("unpaidco");
        using CookieClient ada = await StaffAsync(owner, "unpaidco");

        DateTimeOffset since = new(2026, 11, 3, 12, 0, 0, TimeSpan.Zero);
        DateTimeOffset from = new(2026, 11, 10, 12, 0, 0, TimeSpan.Zero);
        _host.Features.Tenants[tenant] = Vixly.Operations.Application.Ports.OperationsPlanFeatures.All with { UnpaidSinceUtc = since, PaymentRequiredFromUtc = from };
        _host.Platform.Tenant("unpaidco", tenant, "active", access: "read_only");
        await _host.ForgetTenantAsync(tenant);

        string Day(DateTimeOffset at) => at.ToLocalTime().ToString("d", System.Globalization.CultureInfo.GetCultureInfo("en"));
        (HttpResponseMessage _, string ownerPage) = await owner.GetAsync("/staff");
        ownerPage = System.Net.WebUtility.HtmlDecode(ownerPage);
        Assert.Contains("An invoice is unpaid: your company has been read-only since " + Day(since) + ".", ownerPage, StringComparison.Ordinal);
        Assert.Contains("From " + Day(from) + ", nothing else can be done until it is paid.", ownerPage, StringComparison.Ordinal);
        Assert.Contains("<a href=\"/staff/billing\">Open billing</a>", ownerPage, StringComparison.Ordinal);

        (HttpResponseMessage _, string adaPage) = await ada.GetAsync("/staff");
        adaPage = System.Net.WebUtility.HtmlDecode(adaPage);
        Assert.Contains("read-only since " + Day(since), adaPage, StringComparison.Ordinal);
        Assert.Contains("The Owner or an Administrator can pay from the billing page.", adaPage, StringComparison.Ordinal);
        Assert.DoesNotContain("Open billing", adaPage, StringComparison.Ordinal);

        // Without Platform's dates (not known yet): the reason alone.
        _host.Features.Tenants.Remove(tenant);
        (HttpResponseMessage _, string plain) = await owner.GetAsync("/staff");
        Assert.Contains("An invoice is unpaid: your company is read-only.", System.Net.WebUtility.HtmlDecode(plain), StringComparison.Ordinal);
    }

    private static (string, string)[] Fields(string shipment, string receiving) => new[]
    {
        ("currencyCode", "HTG"), ("weightUnit", "Pound"), ("dimensionUnit", "Inch"), ("allowCollect", "true"), ("pickup", "true"), ("homeDelivery", "true"),
        ("shipmentPrefix", shipment), ("receivingPrefix", receiving), ("invoicePrefix", "INV"), ("paymentPrefix", "PAY")
    };

    private static string Code(string manualKey, DateTime at) => new Totp(Base32Encoding.ToBytes(manualKey)).ComputeTotp(at);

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

    private async Task<CookieClient> OwnerAsync(string slug)
    {
        Guid tenant = _host.Platform.Portals[slug].TenantId!.Value;
        await _host.InviteOwnerAsync(tenant);
        CookieClient browser = _host.Browser(slug + ".techcrafters.ltd");
        string link = _host.Mailer.Invitations.Last(invitation => invitation.Link.Contains(slug, StringComparison.Ordinal)).Link;
        (HttpResponseMessage _, string invitation) = await browser.GetAsync(new Uri(link).PathAndQuery);
        (HttpResponseMessage accepted, string _) = await browser.PostAsync("/invitation", invitation, ("token", Uri.UnescapeDataString(link.Split("token=")[1])), ("password", Password));
        (HttpResponseMessage _, string enrol) = await browser.GetAsync(accepted.Headers.Location!.OriginalString);
        _ownerKey = ManualKey.Match(enrol).Groups["key"].Value;
        await browser.PostAsync("/staff/sign-in/enrol", enrol, ("code", Code(_ownerKey, DateTime.UtcNow)));
        Assert.NotNull(browser.Cookie(OperationsCookies.Session));
        await EnrolAsync(browser);
        return browser;
    }
}
