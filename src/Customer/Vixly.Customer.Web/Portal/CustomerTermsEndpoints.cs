using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Contracts.Operations.Customers;
using Vixly.Customer.Resources;
using Vixly.Customer.Web.Components.Portal;
using Vixly.Customer.Web.Operations;
using Vixly.Customer.Web.Tenancy;

namespace Vixly.Customer.Web.Portal;

// =========================================================
// FILE: CustomerTermsEndpoints.cs
//
// PURPOSE:
// The company's terms, accepted before anything else once they change (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - GET /customer/terms: read the terms in effect; POST: accept them
// - GET /customer/terms/accepted: read again the last version the customer accepted (owner, 2026-11-26)
// - Turn a call refused for terms not yet accepted into this page
//
// IMPORTANT NOTES:
// - Signed-in pages; Operations checks the session and records the acceptance (address and browser) on every call
// - Nothing is cached (no-store); forms carry antiforgery (ADR-0019)
// =========================================================
public static class CustomerTermsEndpoints
{
    public static IEndpointRouteBuilder MapCustomerTermsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder portal = endpoints.MapGroup("/terms");
        portal.WithMetadata(new RequireAntiforgeryTokenAttribute());
        portal.AddEndpointFilter(async (context, next) =>
        {
            context.HttpContext.Response.Headers.CacheControl = "no-store";
            return context.HttpContext.Features.Get<IAntiforgeryValidationFeature>() is { IsValid: false } ? Results.BadRequest() : await next(context);
        });

        portal.MapGet("/", (HttpContext http, CustomerOperationsApi api) => PageAsync(http, api, null));

        portal.MapPost("/", async (HttpContext http, [FromForm] Guid? documentId, [FromForm] string? language, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (Signed(http) is not { } signedIn)
            {
                return Results.Redirect("/customer/sign-in");
            }

            CustomerCall<object> call = await api.AcceptMyTermsAsync(signedIn.Tenant, signedIn.Session, new CustomerTermsAcceptBody(documentId ?? Guid.Empty, language), http, http.RequestAborted);
            return call.Succeeded ? Results.Redirect("/customer/") : await PageAsync(http, api, CustomerPortalEndpoints.Describe(text, call));
        });

        portal.MapGet("/accepted", async (HttpContext http, CustomerOperationsApi api) =>
        {
            if (Signed(http) is not { } signedIn)
            {
                return Results.Redirect("/customer/sign-in");
            }

            CustomerCall<CustomerTermsAcceptedDto> call = await api.GetMyAcceptedTermsAsync(signedIn.Tenant, signedIn.Session, true, http, http.RequestAborted);

            if (call.Unavailable)
            {
                return CustomerUnavailable.Page();
            }

            if (call.ErrorCode == "ops.customers.session_required")
            {
                CustomerSessionCookie.Delete(http.Response);
                return Results.Redirect("/customer/sign-in");
            }

            return call.Value is { Body: not null } accepted
                ? new RazorComponentResult<TermsAcceptedPage>(new { Brand = await api.GetBrandAsync(signedIn.Tenant, http.RequestAborted), Accepted = accepted })
                : Results.Redirect("/customer/profile");
        });

        return endpoints;
    }

    // Every page: a call refused for terms not yet accepted shows the terms instead (see CustomerOperationsApi).
    public static IApplicationBuilder UseCustomerTermsFirst(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        return app.Use(async (http, next) =>
        {
            try
            {
                await next(http);
            }
            catch (CustomerTermsDueException) when (!http.Response.HasStarted)
            {
                http.Response.Clear();
                http.Response.Headers.CacheControl = "no-store";
                http.Response.StatusCode = StatusCodes.Status303SeeOther;
                http.Response.Headers.Location = "/customer/terms";
            }
        });
    }

    private static async Task<IResult> PageAsync(HttpContext http, CustomerOperationsApi api, string? error)
    {
        if (Signed(http) is not { } signedIn)
        {
            return Results.Redirect("/customer/sign-in");
        }

        string language = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName is "fr" or "es" ? System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName : "en";
        CustomerCall<CustomerTermsDto> call = await api.GetMyTermsAsync(signedIn.Tenant, signedIn.Session, language, http, http.RequestAborted);

        if (call.Unavailable)
        {
            return CustomerUnavailable.Page();
        }

        if (call.ErrorCode == "ops.customers.session_required")
        {
            CustomerSessionCookie.Delete(http.Response);
            return Results.Redirect("/customer/sign-in");
        }

        // No terms in effect, or nothing left to accept: the portal.
        if (call.Value is not { } terms || (!terms.Due && error is null))
        {
            return Results.Redirect("/customer/");
        }

        return new RazorComponentResult<TermsPage>(new
        {
            Brand = await api.GetBrandAsync(signedIn.Tenant, http.RequestAborted),
            Terms = terms,
            Error = error
        });
    }

    private static (Guid Tenant, string Session)? Signed(HttpContext http) =>
        CustomerTenantMiddleware.Host(http)?.TenantId is { } tenant && CustomerSessionCookie.Read(http.Request) is { } session ? (tenant, session) : null;
}
