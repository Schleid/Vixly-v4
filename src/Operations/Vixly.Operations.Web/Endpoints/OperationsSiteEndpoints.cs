using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Http.HttpResults;
using Vixly.Operations.Application.Site;
using Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPricing;
using Vixly.Operations.Application.UseCases.Site.GetOperationsPublicSite;
using Vixly.Operations.Application.UseCases.Site.GetOperationsSiteImage;
using Vixly.Operations.Application.UseCases.Site.TrackOperationsShipmentPublicly;
using Vixly.Operations.Web.Components.Site;
using Vixly.Operations.Web.Hosting;
using Vixly.Operations.Web.Security;
using Vixly.Operations.Web.Site;
using Vixly.Operations.Web.Tenancy;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsSiteEndpoints.cs
//
// PURPOSE:
// The tenant public site: home, locations, contact, tracking, images, robots and sitemap (Slice 1B).
//
// RESPONSIBILITIES:
// - / goes to the visitor language; /{language} pages in that language
// - Serve published images with long caching
// - Answer robots.txt and sitemap.xml for the tenant only
//
// IMPORTANT NOTES:
// - Everything describes the tenant, never Vixly
// - The draft shows only to the signed-in Owner with ?preview=1, never cached; &theme=horizon (or classic, airsea) shows it in another theme without saving
// - Tracking shows milestones only (ADR-0021) and is rate limited
// =========================================================
public static class OperationsSiteEndpoints
{
    private const string Language = "{language:regex(^(en|fr|es)$)}";

    public static IEndpointRouteBuilder MapOperationsSiteEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        endpoints.MapGet("/", () =>
        {
            string language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return Results.Redirect("/" + (OperationsSiteLanguages.IsSiteLanguage(language) ? language : OperationsSiteLanguages.All[0]));
        });

        // Landing page rates (owner, 2026-10-30): the estimate form sends service, destination and weight to the home page itself (works without script).
        endpoints.MapGet("/" + Language, async (HttpContext http, string language, bool? preview, string? theme, string? service, Guid? destination, decimal? weight,
            GetOperationsPublicSiteUseCase useCase, GetOperationsPublicPricingUseCase pricing,
            Vixly.Operations.Application.UseCases.Site.EstimateOperationsPublicShipment.EstimateOperationsPublicShipmentUseCase estimator) =>
        {
            OperationsSiteEstimate? estimate = null;

            if (weight is not null)
            {
                Vixly.Operations.Application.UseCases.Site.EstimateOperationsPublicShipment.EstimateOperationsPublicShipmentResponse answer = await estimator.ExecuteAsync(
                    OperationsCurrentUser.Context(http),
                    new Vixly.Operations.Application.UseCases.Site.EstimateOperationsPublicShipment.EstimateOperationsPublicShipmentRequest { Service = service, DestinationId = destination, Weight = weight },
                    http.RequestAborted);
                estimate = new OperationsSiteEstimate(service, destination, weight, answer.Estimate);
            }

            return await RenderAsync<SiteHomePage>(http, language, string.Empty, preview == true, useCase, pricing, null, theme: theme, home: true, estimate: estimate);
        });

        endpoints.MapGet("/" + Language + "/locations", (HttpContext http, string language, bool? preview, string? theme, GetOperationsPublicSiteUseCase useCase, GetOperationsPublicPricingUseCase pricing) =>
            RenderAsync<SiteLocationsPage>(http, language, "/locations", preview == true, useCase, pricing, null, theme: theme));

        // The prices the company publishes (owner, 2026-10-21); not found while it does not.
        // Contact page (owner, 2026-11-19): ?country= picks the country; without it, the visitor's country when the company is there.
        // The choice and the opening status differ per visitor, so only the browser keeps the page.
        endpoints.MapGet("/" + Language + "/contact", async (HttpContext http, string language, bool? preview, string? country, GetOperationsPublicSiteUseCase useCase,
            GetOperationsPublicPricingUseCase pricing, TimeProvider clock) =>
        {
            IResult result = await RenderAsync<SiteContactPage>(http, language, "/contact", preview == true, useCase, pricing, new Dictionary<string, object?>
            {
                ["Country"] = country,
                ["Visitor"] = Vixly.Shared.Hosting.VixlyClientCountry.Of(http),
                ["UtcNow"] = clock.GetUtcNow()
            });

            if (preview != true)
            {
                http.Response.Headers.CacheControl = "private, max-age=60";
            }

            return result;
        });

        // Owner, 2026-11-25: the company's terms and privacy notice, once published; not found before.
        endpoints.MapGet("/" + Language + "/terms", (HttpContext http, string language, GetOperationsPublicSiteUseCase useCase, GetOperationsPublicPricingUseCase pricing,
            Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsUseCase terms) =>
            TermsAsync(http, language, Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.Terms, useCase, pricing, terms));

        endpoints.MapGet("/" + Language + "/privacy", (HttpContext http, string language, GetOperationsPublicSiteUseCase useCase, GetOperationsPublicPricingUseCase pricing,
            Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsUseCase terms) =>
            TermsAsync(http, language, Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.Privacy, useCase, pricing, terms));

        // Door pickup (owner, 2026-12-01): the pickup areas and, for a postal code, the next dates; not found while not offered.
        endpoints.MapGet("/" + Language + "/pickup", async (HttpContext http, string language, string? postal, Guid? area, GetOperationsPublicSiteUseCase useCase,
            GetOperationsPublicPricingUseCase pricing,
            Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPickupCalendar.GetOperationsPublicPickupCalendarUseCase calendar) =>
        {
            Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPickupCalendar.GetOperationsPublicPickupCalendarResponse found = await calendar.ExecuteAsync(
                OperationsCurrentUser.Context(http),
                new Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPickupCalendar.GetOperationsPublicPickupCalendarRequest { PostalCode = postal, AreaId = area },
                http.RequestAborted);

            if (!found.Succeeded)
            {
                return Results.NotFound();
            }

            return await RenderAsync<SitePickupPage>(http, language, "/pickup", false, useCase, pricing, new Dictionary<string, object?>
            {
                ["PostalCode"] = postal?.Trim(),
                ["Areas"] = found.Areas,
                ["Area"] = found.Area,
                ["Dates"] = found.Dates,
                ["NotCovered"] = found.NotCovered,
                ["CurrencyCode"] = found.CurrencyCode
            });
        });

        endpoints.MapGet("/" + Language + "/pricing", (HttpContext http, string language, bool? preview, GetOperationsPublicSiteUseCase useCase, GetOperationsPublicPricingUseCase pricing) =>
            RenderAsync<SitePricingPage>(http, language, "/pricing", preview == true, useCase, pricing, null, true));

        endpoints.MapGet("/" + Language + "/track", async (HttpContext http, string language, string? number, GetOperationsPublicSiteUseCase useCase, GetOperationsPublicPricingUseCase pricing,
            TrackOperationsShipmentPubliclyUseCase track) =>
        {
            TrackOperationsShipmentPubliclyResponse? result = string.IsNullOrWhiteSpace(number)
                ? null
                : await track.ExecuteAsync(OperationsCurrentUser.Context(http), new TrackOperationsShipmentPubliclyRequest { Number = number.Trim() }, http.RequestAborted);

            return await RenderAsync<SiteTrackPage>(http, language, "/track", false, useCase, pricing, new Dictionary<string, object?>
            {
                ["Number"] = number?.Trim(),
                ["Milestones"] = result is { Succeeded: true } ? result.Milestones : null,
                ["NotFound"] = result is { Succeeded: false }
            });
        }).RequireRateLimiting(OperationsRateLimits.Tracking);

        endpoints.MapGet("/site/image/{imageId:guid}", async (HttpContext http, Guid imageId, GetOperationsSiteImageUseCase useCase) =>
        {
            GetOperationsSiteImageResponse response = await useCase.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsSiteImageRequest { ImageId = imageId }, http.RequestAborted);

            if (!response.Succeeded)
            {
                return Results.NotFound();
            }

            http.Response.Headers.CacheControl = response.IsPublished ? "public, max-age=31536000, immutable" : "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            http.Response.Headers.ContentDisposition = "inline";
            return Results.Bytes(response.Content, response.ContentType, entityTag: new Microsoft.Net.Http.Headers.EntityTagHeaderValue("\"" + response.Sha256 + "\""));
        });

        endpoints.MapGet("/robots.txt", (HttpContext http) =>
        {
            bool live = OperationsTenantMiddlewareState.IsLive(http);
            string origin = Origin(http);
            string body = live
                ? $"User-agent: *\nAllow: /\nDisallow: /staff\nDisallow: /setup\nDisallow: /invitation\nDisallow: /customer\nDisallow: /site/\nSitemap: {origin}/sitemap.xml\n"
                : "User-agent: *\nDisallow: /\n";
            return Results.Text(body, "text/plain", Encoding.UTF8);
        });

        endpoints.MapGet("/sitemap.xml", async (HttpContext http, GetOperationsPublicPricingUseCase pricing,
            Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsUseCase terms,
            Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPickupCalendar.GetOperationsPublicPickupCalendarUseCase calendar) =>
        {
            GetOperationsPublicPricingResponse prices = await pricing.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsPublicPricingRequest(), http.RequestAborted);
            Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsResponse legal = await terms.ExecuteAsync(
                OperationsCurrentUser.Context(http), new Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsRequest(), http.RequestAborted);
            List<string> paths = new() { string.Empty, "/locations", "/contact" };

            if (prices.Shown)
            {
                paths.Add("/pricing");
            }

            if (legal.TermsShown)
            {
                paths.Add("/terms");
            }

            if (legal.PrivacyShown)
            {
                paths.Add("/privacy");
            }

            if ((await calendar.ExecuteAsync(OperationsCurrentUser.Context(http),
                new Vixly.Operations.Application.UseCases.Site.GetOperationsPublicPickupCalendar.GetOperationsPublicPickupCalendarRequest(), http.RequestAborted)).Succeeded)
            {
                paths.Add("/pickup");
            }

            string origin = Origin(http);
            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
            XNamespace xhtml = "http://www.w3.org/1999/xhtml";
            XElement urls = new(ns + "urlset", new XAttribute(XNamespace.Xmlns + "xhtml", xhtml));

            foreach (string path in paths)
            {
                foreach (string language in OperationsSiteLanguages.All)
                {
                    urls.Add(new XElement(ns + "url",
                        new XElement(ns + "loc", origin + "/" + language + path),
                        OperationsSiteLanguages.All.Select(alternate => new XElement(xhtml + "link",
                            new XAttribute("rel", "alternate"), new XAttribute("hreflang", alternate), new XAttribute("href", origin + "/" + alternate + path)))));
                }
            }

            return Results.Text(new XDocument(new XDeclaration("1.0", "utf-8", null), urls).Declaration + "\n" + urls, "application/xml", Encoding.UTF8);
        });

        return endpoints;
    }

    // The Pricing page reads the whole price list; every other page asks only whether the menu shows Pricing (review of 94e28f4).
    private static async Task<IResult> RenderAsync<TPage>(HttpContext http, string language, string path, bool preview, GetOperationsPublicSiteUseCase useCase,
        GetOperationsPublicPricingUseCase pricing, Dictionary<string, object?>? extra, bool pricingPage = false, string? theme = null, bool home = false,
        OperationsSiteEstimate? estimate = null)
        where TPage : Microsoft.AspNetCore.Components.IComponent
    {
        GetOperationsPublicSiteResponse response = await useCase.ExecuteAsync(
            OperationsCurrentUser.Context(http), new GetOperationsPublicSiteRequest { Language = language, Preview = preview, Theme = preview ? OperationsSiteLooks.Theme(theme) : null, Home = home }, http.RequestAborted);

        if (!response.Succeeded || response.Site is null)
        {
            return Results.NotFound();
        }

        // The Air & Sea home page shows the rates when the company chose to (owner, 2026-10-30).
        bool homeRates = home && response.Site.Settings is { Theme: Vixly.Operations.Domain.Branding.OperationsSiteTheme.AirSea, ShowRates: true };
        GetOperationsPublicPricingResponse prices = await pricing.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsPublicPricingRequest { Full = pricingPage || homeRates },
            http.RequestAborted);

        if (pricingPage && !prices.Shown)
        {
            return Results.NotFound();
        }

        // Owner, 2026-11-25: the footer links the terms and privacy notice once they are published.
        Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsResponse legal = await http.RequestServices
            .GetRequiredService<Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsUseCase>()
            .ExecuteAsync(OperationsCurrentUser.Context(http), new Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsRequest(),
                http.RequestAborted);
        http.Response.Headers.CacheControl = response.Site.IsPreview ? "private, no-store" : "public, max-age=60";
        Dictionary<string, object?> parameters = extra ?? new Dictionary<string, object?>();
        parameters["Page"] = new OperationsSitePage(response.Site with { PricingShown = prices.Shown, Pricing = prices.Pricing, TermsShown = legal.TermsShown, PrivacyShown = legal.PrivacyShown },
            language, Origin(http), path) { Estimate = estimate };

        return new RazorComponentResult<TPage>(parameters);
    }

    private static async Task<IResult> TermsAsync(HttpContext http, string language, Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind kind,
        GetOperationsPublicSiteUseCase useCase, GetOperationsPublicPricingUseCase pricing,
        Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsUseCase terms)
    {
        Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsResponse found = await terms.ExecuteAsync(OperationsCurrentUser.Context(http),
            new Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsPublicCustomerTerms.GetOperationsPublicCustomerTermsRequest { Kind = kind }, http.RequestAborted);

        if (found.Document is null)
        {
            return Results.NotFound();
        }

        return await RenderAsync<SiteCustomerTermsPage>(http, language, kind == Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.Terms ? "/terms" : "/privacy", false,
            useCase, pricing, new Dictionary<string, object?> { ["Document"] = found.Document });
    }

    private static string Origin(HttpContext http) => "https://" + http.Request.Host.Value;
}
