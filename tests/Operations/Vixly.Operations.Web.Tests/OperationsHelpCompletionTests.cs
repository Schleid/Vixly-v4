using Vixly.Operations.Domain.Access;
using Vixly.Shared.Help;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsHelpCompletionTests.cs
// PURPOSE:
// Verifies the remaining Operations chapters publish safely.
// RESPONSIBILITIES:
// - Check coverage, translations and denied reader discovery.
// IMPORTANT NOTES:
// - This does not replace native review or live transaction checks.
// =========================================================
public sealed class OperationsHelpCompletionTests
{
    private static readonly string[] Conditions =
        ["partner_agents", "text_messages", "tenant_api", "website_theme", "website_content", "training_data"];

    public static TheoryData<string> Topics => new(
        "take-a-payment", "cash-drawers", "confirm-zelle-and-transfers", "refunds", "invoices",
        "credit-notes-and-voids", "credit-accounts", "supplies-stock", "supply-discounts", "bills-and-vendors", "profit",
        "bundles", "fill-a-bundle", "repack-boxes", "dispatches", "dispatch-documents", "events",
        "receive-an-arrival", "customs", "arrival-discrepancies", "pickup-counter", "plan-deliveries", "drive-a-route",
        "partner-agents-at-a-glance", "invite-staff", "invite-a-partner-agent", "manage-a-staff-account",
        "roles-and-warehouses", "licences-and-devices", "company-profile", "subscription-invoices", "terms",
        "audit-and-activity", "company-website", "website-look-and-content", "text-messages", "api-and-webhooks",
        "reports", "scheduled-reports", "report-rules");

    [Theory]
    [MemberData(nameof(Topics))]
    public void RemainingTopicsPublishInEveryLanguageAndHideFromDeniedReaders(string slug)
    {
        var help = OperationsHelpTestCatalogue.Create();
        foreach (string language in new[] { "en", "fr", "es" })
        {
            HelpArticle article = Assert.IsType<HelpArticle>(help.Catalogue.Find(language, slug,
                new(OperationsPermissions.All, Conditions)));
            Assert.NotEmpty(article.Metadata.Sources);
            Assert.Contains("/help/media/operations-v2/" + language + "-" + slug + ".png", article.Body);
            Assert.Null(help.Catalogue.Find(language, slug, new([], Conditions)));
            Assert.DoesNotContain(help.Catalogue.Visible(language, new([], Conditions)), a => a.Metadata.Slug == slug);
            foreach (string permission in article.Metadata.Permissions)
                Assert.NotNull(help.Catalogue.Find(language, slug, new([permission], Conditions)));
            foreach (string condition in article.Metadata.Conditions)
                Assert.Null(help.Catalogue.Find(language, slug,
                    new(OperationsPermissions.All, Conditions.Where(c => c != condition))));
            foreach (string route in article.Metadata.Routes)
            {
                Assert.Equal("/staff/help/" + slug, help.ContextAddress(language, route,
                    new(OperationsPermissions.All, Conditions)));
                Assert.Equal("/staff/help", help.ContextAddress(language, route, new([], Conditions)));
            }
        }
    }
}
