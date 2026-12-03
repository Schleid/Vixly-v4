using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.FileProviders;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Web.Components.Charges;
using Vixly.Operations.Web.Components.Counter;
using Vixly.Operations.Web.Components.Customers;
using Vixly.Operations.Web.Components.Help;
using Vixly.Operations.Web.Components.Inspection;
using Vixly.Operations.Web.Components.Parcels;
using Vixly.Operations.Web.Components.Screens;
using Vixly.Operations.Web.Components.Shipments;
using Vixly.Operations.Web.Components.Tickets;
using Vixly.Operations.Web.Features.Help;
using Vixly.Shared.Help;
using Vixly.Shared.Hosting.Assets;
using Vixly.Shared.Hosting.Maintenance;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureProgram.cs
// PURPOSE:
// Serves actual Operations components with empty fictional data.
// RESPONSIBILITIES:
// - Offer loopback-only, read-only task and help capture pages.
// IMPORTANT NOTES:
// - No authentication, database, service API or business writes.
// - Captures replace only the outer workspace shell, not controls.
// =========================================================
public static class CaptureProgram
{
    public static async Task Main(string[] args)
    {
        string root = Directory.GetCurrentDirectory();
        while (!File.Exists(Path.Combine(root, "AGENTS.md"))) root = Directory.GetParent(root)!.FullName;
        WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ContentRootPath = root,
            WebRootPath = Path.Combine(root, "src/Operations/Vixly.Operations.Web/wwwroot")
        });
        builder.WebHost.UseUrls("http://127.0.0.1:7445");
        builder.Services.AddRazorComponents();
        builder.Services.AddLocalization().AddHttpContextAccessor();
        builder.Services.AddSingleton<IDataProtectionProvider>(new EphemeralDataProtectionProvider());
        foreach (ServiceDescriptor service in builder.Services.Where(item => item.ServiceType == typeof(IHostedService)
            && item.ImplementationType?.Name == "DataProtectionHostedService").ToArray()) builder.Services.Remove(service);
        builder.Services.AddSingleton<IComponentActivator, CaptureComponentActivator>();
        builder.Services.AddScoped(services => CaptureAllowance.Create(services.GetRequiredService<IHttpContextAccessor>()));
        builder.Services.AddSingleton<VixlyAssetUrls>();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.Configure<VixlyMaintenanceOptions>(options => options.Enabled = false);
        builder.Services.AddSingleton<VixlyMaintenanceMonitor>();
        HelpDocument[] documents = HelpArticleSource.Read(typeof(Vixly.Operations.Resources.OperationsText).Assembly).ToArray();
        HashSet<string> routes = documents.SelectMany(document => Regex.Matches(document.Markdown, @"(?m)^routes: \[([^\]]*)\]")
            .SelectMany(match => match.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))).ToHashSet();
        OperationsHelpCatalogue help = new(routes);
        builder.Services.AddSingleton(help);
        builder.Services.AddScoped<IOperationsHelpReaderSource, CaptureHelpReader>();
        if (args.Contains("--export"))
        {
            CaptureReviewExport.Write(root, help);
            return;
        }
        WebApplication app = builder.Build();
        app.Use(async (context, next) =>
        {
            try { await next(); }
            catch (Exception error) when (!context.Response.HasStarted)
            {
                context.Response.Clear();
                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync("<!doctype html><main data-capture-error><h1>Capture sample error</h1><pre>"
                    + System.Net.WebUtility.HtmlEncode(error.GetType().Name + ": " + error.Message) + "</pre></main>");
            }
        });
        app.UseStaticFiles();
        app.MapGet("/licensing/{language}/{scene}", (string language, string scene) =>
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(language);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
            var sample = CaptureLicenceScenes.Build(scene);
            return new RazorComponentResult(sample.Component, sample.Parameters!);
        });
        app.UseStaticFiles(new StaticFileOptions { RequestPath = "/review",
            FileProvider = new PhysicalFileProvider(Path.Combine(root, "docs/help/operations-preview")) });
        app.UseStaticFiles(new StaticFileOptions { RequestPath = "/src/Operations/Vixly.Operations.Web/wwwroot",
            FileProvider = new PhysicalFileProvider(Path.Combine(root, "src/Operations/Vixly.Operations.Web/wwwroot")) });
        app.UseStaticFiles(new StaticFileOptions { RequestPath = "/_content/Vixly.Shared.UI",
            FileProvider = new PhysicalFileProvider(Path.Combine(root, "src/Shared/Vixly.Shared.UI/wwwroot")) });
        Dictionary<string, Type> scenes = new()
        {
            ["reception"] = typeof(ReceivingPage), ["parcel-views"] = typeof(ParcelListPage),
            ["inspection-entry"] = typeof(InspectionPage), ["counter-find"] = typeof(CounterPage),
            ["shipment-filters"] = typeof(ShipmentsPage), ["customer-search"] = typeof(CustomerListPage),
            ["inspection-queue"] = typeof(InspectionQueuePage), ["quote-price"] = typeof(QuotesPage), ["screen-add"] = typeof(ScreensPage),
            ["holds"] = typeof(HoldsPage), ["stock-counts"] = typeof(StockCountsPage), ["ticket-desk"] = typeof(TicketsPage)
        };
        foreach ((string name, Type component) in CaptureCompletionScenes.Types) scenes.Add(name, component);
        app.MapGet("/workflow/{language}/{slug}", (HttpContext http, string language, string slug, IServiceProvider services) =>
        {
            if (language is not ("en" or "fr" or "es")) return Results.NotFound();
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
            var scene = CaptureWorkflowScenes.Build(root, slug, language, services);
            if (scene is null) return Results.NotFound();
            var item = scene.Value;
            http.Response.Headers.CacheControl = "no-store";
            return item.Bare ? (IResult)new RazorComponentResult<CaptureTaskFrame>(new { item.Component, item.Parameters, item.Title })
                : new RazorComponentResult(item.Component, item.Parameters);
        });
        app.MapGet("/capture/{language}/{scene}", (HttpContext http, string language, string scene) =>
        {
            if (language is not ("en" or "fr" or "es") || !scenes.TryGetValue(scene, out Type? component)) return Results.NotFound();
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
            http.Response.Headers.CacheControl = "no-store";
            Dictionary<string, object?> parameters = new() { ["Company"] = "Bluewater Shipping" };
            if (scene is "screen-add" or "stock-counts") parameters["Warehouses"] = CaptureWarehouseData.Create();
            if (scene == "ticket-desk") parameters["Topics"] = new[] { Vixly.Operations.Domain.Tickets.OperationsTicketTopic.Package };
            CaptureCompletionScenes.Configure(scene, parameters);
            return (IResult)new RazorComponentResult(component, parameters);
        });
        app.MapGet("/capture/{language}/help/{slug}", (string language, string slug) =>
        {
            if (language is not ("en" or "fr" or "es")) return Results.NotFound();
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
            HelpReader reader = new(OperationsPermissions.All, ["partner_agents", "text_messages", "tenant_api", "website_theme", "website_content", "training_data", "owner_or_admin"]);
            HelpArticle? article = help.Catalogue.Find(language, slug, reader);
            if (article is null) return Results.NotFound();
            string html = HelpRenderer.ReplaceTokens(article.Html, new Dictionary<string, string> { ["brandName"] = "Bluewater Shipping", ["portalAddress"] = "https://bluewater-shipping.example/customer" });
            OperationsHelpState state = new("Bluewater Shipping", article, html, [], [], "", false, false);
            return (IResult)new RazorComponentResult<OperationsHelpPage>(new { State = state });
        });
        await app.RunAsync();
    }
}
