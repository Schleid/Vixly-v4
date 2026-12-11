using Vixly.Platform.Application.Queries;
using Vixly.Platform.Infrastructure.Legal;

namespace Vixly.Platform.Infrastructure.Tests;

// =========================================================
// FILE: PlatformEmailCatalogueTests.cs
//
// PURPOSE:
// Proves the email catalogue reads both apps' released wording (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Every email of Control and Operations is listed with its subject, in three languages
// - Customer emails go through the company's server; staff sign-in and plan notices through Vixly's
// - Text messages and shared lines are their own entries; the fingerprint follows the wording
//
// IMPORTANT NOTES:
// - No database needed
// =========================================================
public sealed class PlatformEmailCatalogueTests
{
    private readonly PlatformEmailCatalogue _catalogue = new();

    [Fact]
    public void BothApps_AreListed_WithTheirWordingInThreeLanguages()
    {
        IReadOnlyList<PlatformEmailEntry> all = _catalogue.List();

        Assert.True(all.Count(entry => entry.App == "control" && entry.Channel == "email") >= 45);
        Assert.True(all.Count(entry => entry.App == "operations" && entry.Channel == "email") >= 50);
        Assert.All(all, entry => Assert.Matches("^[0-9a-f]{64}$", entry.Fingerprint));
        Assert.All(all.SelectMany(entry => entry.Parts), part => Assert.False(string.IsNullOrWhiteSpace(part.English) || string.IsNullOrWhiteSpace(part.French)
            || string.IsNullOrWhiteSpace(part.Spanish), part.Key));

        PlatformEmailEntry invoice = _catalogue.Find("control", "email.invoice")!;
        Assert.Contains(invoice.Parts, part => part.Key == "email.invoice.subject");
        Assert.DoesNotContain(invoice.Parts, part => part.Key.StartsWith("email.invoice.trial_reminder", StringComparison.Ordinal));
        Assert.NotNull(_catalogue.Find("control", "email.invoice.trial_reminder"));
        Assert.Equal(("company", "vixly"), (invoice.Audience, invoice.Server));
        Assert.Equal("control_staff", _catalogue.Find("control", "email.reset")!.Audience);
    }

    [Fact]
    public void Operations_EmailsGoThroughTheRightServer()
    {
        PlatformEmailEntry quote = _catalogue.Find("operations", "email.customer.quote")!;
        Assert.Equal(("customers", "company"), (quote.Audience, quote.Server));
        Assert.Equal(("company_staff", "vixly"), Route("email.password_reset"));
        Assert.Equal(("company_admins", "vixly"), Route("email.shipment_cap_near"));
        Assert.Equal(("company_admins", "vixly"), Route("email.mail_problem"));
        Assert.Equal(("company_staff", "company"), Route("email.report"));

        PlatformEmailEntry layout = _catalogue.Find("operations", "email.layout")!;
        Assert.Equal("shared", layout.Audience);
        Assert.Contains(layout.Parts, part => part.Key == "email.layout.footer_privacy");

        PlatformEmailEntry text = Assert.Single(_catalogue.List(), entry => entry.Key == "text.notice.PickupCode");
        Assert.Equal(("text", "customers", "text"), (text.Channel, text.Audience, text.Server));
        Assert.Null(_catalogue.Find("operations", "email.nothing"));
    }

    [Fact]
    public void Fingerprint_ChangesWithAnyWord()
    {
        PlatformEmailPart[] parts = { new("email.x.subject", "Hello", "Bonjour", "Hola") };
        string first = PlatformEmailCatalogue.Fingerprint(parts);

        Assert.Equal(first, PlatformEmailCatalogue.Fingerprint(new[] { new PlatformEmailPart("email.x.subject", "Hello", "Bonjour", "Hola") }));
        Assert.NotEqual(first, PlatformEmailCatalogue.Fingerprint(new[] { new PlatformEmailPart("email.x.subject", "Hello", "Bonjour", "Hola!") }));
    }

    private (string, string) Route(string key)
    {
        PlatformEmailEntry entry = _catalogue.Find("operations", key)!;
        return (entry.Audience, entry.Server);
    }
}
