using Microsoft.AspNetCore.Authentication;
using Vixly.Shared.Hosting.Security;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Localization;
using Vixly.Platform.Application.DependencyInjection;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Infrastructure.DependencyInjection;
using Vixly.Platform.Web.Components;
using Vixly.Platform.Web.Endpoints;
using Vixly.Platform.Web.Security;
using Vixly.Shared.Hosting;
using Vixly.Shared.Localization;

namespace Vixly.Platform.Web.Hosting;

// =========================================================
// FILE: PlatformWebHost.cs
//
// PURPOSE:
// Builds the Platform console host: services and pipeline.
//
// RESPONSIBILITIES:
// - Register Application, Infrastructure, localization
//   (en, fr, es), session authentication, rate limits,
//   antiforgery and Blazor
// - Order the middleware: forwarded headers, security
//   headers, authentication, localization (the signed-in
//   user's language first), rate limiting, antiforgery,
//   endpoints
//
// IMPORTANT NOTES:
// - Composition root: the only Web file that touches
//   Infrastructure (Global Standard 3)
// - Data Protection application name differs from V3's
//   (ADR-0010 M-1)
// - configure runs last, before Build: the HTTP tests use it
//   to swap in a test server; production passes nothing
// =========================================================
public static class PlatformWebHost
{
    public static WebApplication Build(string[] args)
    {
        return Build(args, null);
    }

    public static WebApplication Build(string[] args, Action<WebApplicationBuilder>? configure)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // A missing setting names itself on a setup page instead of failing the start (owner, 2026-10-23).
        // The console commands (first SuperUser, demo companies) need only the database; they skip the check.
        bool command = args.Contains(PlatformFirstSuperUserCommand.Switch, StringComparer.OrdinalIgnoreCase)
            || args.Contains(PlatformDemoTenantsCommand.Switch, StringComparer.OrdinalIgnoreCase);

        if (!command && Vixly.Shared.Hosting.Settings.VixlySettingsCheck.Run(builder, PlatformWebSettings.Site, PlatformWebSettings.All, configure) is { } setup)
        {
            return setup;
        }

        builder.Services.AddPlatformInfrastructure(builder.Configuration, "Vixly.V4.Platform.Web");
        builder.Services.AddVixlyKeyRingEncryption(builder.Configuration);
        // Performance plan P-1 (owner, 2026-11-04): SQL commands and outgoing calls per request; slow requests logged.
        Vixly.Shared.Hosting.Diagnostics.VixlyRequestTiming.AddVixlyRequestTiming(builder.Services, builder.Configuration);

        // Performance plan P-5: the background jobs start one after another.
        Vixly.Shared.Hosting.Jobs.VixlyJobStagger.Add(builder.Services);
        builder.Services.AddPlatformApplication();
        builder.Services.AddVixlyForwardedHeaders(builder.Configuration);
        // Owner, 2026-11-07: addresses outside the Blazor router (the sign-in pages) carry a fingerprint of their content too.
        Vixly.Shared.Hosting.Assets.VixlyAssetUrlsServiceCollectionExtensions.AddVixlyAssetUrls(builder.Services);

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<PlatformInteractiveRequest>();
        builder.Services.AddScoped<IPlatformRequestMetadata, PlatformHttpRequestMetadata>();

        builder.Services.AddAuthentication(PlatformSessionAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, PlatformSessionAuthenticationHandler>(
                PlatformSessionAuthenticationHandler.SchemeName,
                _ => { });
        builder.Services.AddAuthorization();
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddScoped<AuthenticationStateProvider, PlatformRevalidatingAuthenticationStateProvider>();
        builder.Services.AddScoped<PlatformCurrentUser>();
        builder.Services.AddScoped<PlatformErrorText>();
        builder.Services.AddPlatformPresenters();
        builder.Services.AddSingleton<Vixly.Platform.Web.Features.Help.PlatformHelpCatalogue>();
        builder.Services.AddScoped<Vixly.Platform.Web.Features.Help.PlatformHelpPresenter>();
        builder.Services.AddHostedService<PlatformSystemRoleStartup>();
        builder.Services.AddOptions<PlatformOutboxOptions>().Bind(builder.Configuration.GetSection(PlatformOutboxOptions.SectionName));
        builder.Services.AddHostedService<PlatformOutboxWorker>();
        builder.Services.AddOptions<PlatformSubscriptionClockOptions>().Bind(builder.Configuration.GetSection(PlatformSubscriptionClockOptions.SectionName));
        builder.Services.AddHostedService<PlatformSubscriptionClockWorker>();
        builder.Services.AddHostedService<PlatformSalesFeedWorker>();

        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddOptions<PlatformDemoDataOptions>().Bind(builder.Configuration.GetSection(PlatformDemoDataOptions.SectionName));
            builder.Services.AddHostedService<PlatformDemoDataWorker>();
        }

        builder.Services.AddPlatformRateLimits();
        builder.Services.AddAntiforgery(options =>
        {
            options.Cookie.Name = PlatformCookies.Antiforgery;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

        builder.Services.AddRazorComponents().AddInteractiveServerComponents();

        // Back links return to the page they were opened from (owner, 2026-11-19).
        Vixly.Shared.Hosting.Navigation.VixlyReturnSetup.AddVixlyReturn<Vixly.Platform.Web.Navigation.PlatformReturnPages>(builder.Services);

        configure?.Invoke(builder);

        WebApplication app = builder.Build();

        // Before the forwarded headers: the country is read only from a trusted proxy (owner, 2026-10-21).
        app.UseVixlyClientCountry();
        app.UseVixlyForwardedHeaders();
        Vixly.Shared.Hosting.Diagnostics.VixlyRequestTiming.UseVixlyRequestTiming(app, http => Task.FromResult(http.User.Identity?.IsAuthenticated == true));
        app.UseVixlySecurityHeaders();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/error", createScopeForErrors: true);
        }

        app.UseVixlyClientDisconnects();

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseRequestLocalization(options =>
        {
            options.DefaultRequestCulture = new RequestCulture(VixlyCultures.Default);
            options.SupportedCultures = VixlyCultures.Supported.ToList();
            options.SupportedUICultures = VixlyCultures.Supported.ToList();
            options.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider { CookieName = PlatformCookies.Culture });
            options.RequestCultureProviders.Insert(0, new PlatformAccountCultureProvider());
        });

        app.UseAuthorization();
        app.UseWhen(http => http.Request.Path.StartsWithSegments("/help"), branch =>
            branch.UseStatusCodePagesWithReExecute("/help-not-found", createScopeForStatusCodePages: true));
        app.UseRateLimiter();
        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapVixlyHealth();
        app.MapPlatformAuthEndpoints();
        app.MapPlatformBillingEndpoints();
        app.MapPlatformLegalEndpoints();
        app.MapPlatformUsageEndpoints();
        app.MapPlatformTenantChangeEndpoints();
        // Any method: a failed form post comes back here as a post (2026-10-18).
        app.MapVixlyErrorPage(
            http =>
            {
                Microsoft.Extensions.Localization.IStringLocalizer<Vixly.Platform.Resources.PlatformText> text = http.RequestServices.GetRequiredService<Microsoft.Extensions.Localization.IStringLocalizer<Vixly.Platform.Resources.PlatformText>>();
                return new VixlyErrorPageText(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, text["ui.error.title"], text["ui.error.body"], text["ui.error.back"], "/");
            },
            "/css/vixly.css");
        app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

        _ = app.Services.GetRequiredService<Vixly.Platform.Web.Features.Help.PlatformHelpCatalogue>();

        return app;
    }
}
