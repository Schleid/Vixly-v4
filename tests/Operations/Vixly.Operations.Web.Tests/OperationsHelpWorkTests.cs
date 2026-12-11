using Microsoft.Extensions.Logging.Abstractions;
using Vixly.Operations.Web.Features.Help;
using Vixly.Shared.Help;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsHelpWorkTests.cs
// PURPOSE:
// Verifies H4b task guidance respects each reader group.
// RESPONSIBILITIES:
// - Hide denied articles from direct, search and context discovery.
// IMPORTANT NOTES:
// - Workflow writes and native translation review are separate.
// =========================================================
public sealed class OperationsHelpWorkTests
{
    [Theory]
    [InlineData("ops.receiving.receive", "receive-packages-at-the-dock")]
    [InlineData("ops.parcels.view", "print-labels")]
    [InlineData("ops.parcels.assign", "unidentified-packages")]
    [InlineData("ops.inspection.check", "inspection-station")]
    [InlineData("ops.inspection.perform", "inspection-queue")]
    [InlineData("ops.holds.manage", "holds")]
    [InlineData("ops.parcels.view", "parcels")]
    [InlineData("ops.parcels.view", "incoming-packages")]
    [InlineData("ops.parcels.assign", "stock-counts")]
    [InlineData("ops.parcels.view", "missing-package-reports")]
    [InlineData("ops.counter.serve", "counter-drop-off")]
    [InlineData("ops.counter.serve", "customer-screens")]
    [InlineData("ops.quotes.create", "quotes")]
    [InlineData("ops.customers.view", "customers")]
    [InlineData("ops.shipments.view", "shipments-desk")]
    [InlineData("ops.shipments.manage", "change-a-shipment-service")]
    public async Task TaskArticlesRequireTheirReaderPermission(string permission, string slug)
    {
        OperationsHelpCatalogue help = OperationsHelpTestCatalogue.Create();
        OperationsHelpTestReader source = new();
        using OperationsHelpPresenter presenter = new(help, source, NullLogger<OperationsHelpPresenter>.Instance);
        foreach (string language in new[] { "en", "fr", "es" })
        {
            HelpReader allowed = new([permission], []);
            HelpArticle article = Assert.IsType<HelpArticle>(help.Catalogue.Find(language, slug, allowed));
            source.Context = source.Context with { Reader = new([], []) };
            await presenter.LoadAsync(language, slug, null);
            Assert.True(presenter.State.NotFound);
            await presenter.LoadAsync(language, null, article.Metadata.Title);
            Assert.DoesNotContain(presenter.State.Articles, item => item.Metadata.Slug == slug);
            foreach (string route in article.Metadata.Routes)
                Assert.Equal("/staff/help", help.ContextAddress(language, route, source.Context.Reader));
            source.Context = source.Context with { Reader = allowed };
            await presenter.LoadAsync(language, slug, null);
            Assert.Equal(slug, presenter.State.Article?.Metadata.Slug);
            foreach (string route in article.Metadata.Routes)
                Assert.Equal("/staff/help/" + slug, help.ContextAddress(language, route, allowed));
        }
    }
}
