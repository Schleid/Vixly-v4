using System.Globalization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Localization;
using Vixly.Contracts.Operations.Pickups;
using Vixly.Customer.Resources;
using Vixly.Customer.Web.Components.Portal;
using Vixly.Customer.Web.Operations;
using Vixly.Customer.Web.Tenancy;

namespace Vixly.Customer.Web.Portal;

// =========================================================
// FILE: CustomerPickupEndpoints.cs
//
// PURPOSE:
// The customer’s door pickups (door pickup design 2026-12-01, step 2): the list, the booking form, cancelling.
//
// RESPONSIBILITIES:
// - /customer/pickups (list), /customer/pickups/new (a postal code, then the date, the shipment and what is picked up), /customer/pickups/{id}/cancel
//
// IMPORTANT NOTES:
// - Antiforgery on every form; never cached
// - Operations checks the plan, the setting, the calendar, the cut-off and ownership again
// =========================================================
public static class CustomerPickupEndpoints
{
    public static IEndpointRouteBuilder MapCustomerPickupEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder portal = endpoints.MapGroup("/pickups");
        portal.WithMetadata(new RequireAntiforgeryTokenAttribute());
        portal.AddEndpointFilter(async (context, next) =>
        {
            context.HttpContext.Response.Headers.CacheControl = "no-store";
            return context.HttpContext.Features.Get<IAntiforgeryValidationFeature>() is { IsValid: false } ? Results.BadRequest() : await next(context);
        });

        portal.MapGet("/", async (HttpContext http, string? done, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
            await ListAsync(http, api, text, null, done is "booked" or "cancelled" ? text["ui.pickups.done." + done].Value : null));

        portal.MapGet("/new", async (HttpContext http, string? postal, string? city, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
            await FormAsync(http, api, text, postal, city, null, null));

        portal.MapPost("/new", async (HttpContext http, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (Signed(http) is not { } signedIn)
            {
                return SignIn(http);
            }

            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            CustomerPickupBody body = new(
                Guid.TryParse(form["shipment"], out Guid shipment) ? shipment : Guid.Empty,
                form["line1"].ToString(), form["line2"].ToString(), form["city"].ToString(), form["region"].ToString(), form["postalCode"].ToString(), null,
                DateOnly.TryParseExact(form["date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date) ? date : default,
                TimeOnly.TryParseExact(form["ready"].ToString(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly ready) ? ready : default,
                form["phone"].ToString(),
                int.TryParse(form["pieces"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int pieces) ? pieces : 0,
                decimal.TryParse(form["weight"].ToString(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal weight) ? weight : null,
                form["contents"].ToString(), form["note"].ToString(),
                Guid.TryParseExact(form["key"].ToString(), "N", out Guid key) ? key : null,
                Slug(http),
                Kinds(form));
            CustomerCall<CustomerPickupBookedDto> call = await api.BookPickupAsync(signedIn.Tenant, signedIn.Session, body, http, http.RequestAborted);

            if (Ended(http, call) is { } ended)
            {
                return ended;
            }

            return call.Value is not null
                ? Results.Redirect("/customer/pickups?done=booked")
                : await FormAsync(http, api, text, body.PostalCode, body.City, body, CustomerPortalEndpoints.Describe(text, call));
        });

        portal.MapPost("/{requestId:guid}/cancel", async (HttpContext http, Guid requestId, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (Signed(http) is not { } signedIn)
            {
                return SignIn(http);
            }

            CustomerCall<object> call = await api.CancelPickupAsync(signedIn.Tenant, signedIn.Session, requestId, new CustomerPickupCancelBody(Slug(http)), http, http.RequestAborted);
            if (Ended(http, call) is { } ended)
            {
                return ended;
            }

            return call.Succeeded ? Results.Redirect("/customer/pickups?done=cancelled") : await ListAsync(http, api, text, CustomerPortalEndpoints.Describe(text, call), null);
        });

        return endpoints;
    }

    private static async Task<IResult> ListAsync(HttpContext http, CustomerOperationsApi api, IStringLocalizer<CustomerText> text, string? error, string? info)
    {
        if (Signed(http) is not { } signedIn)
        {
            return SignIn(http);
        }

        CustomerCall<CustomerPickupsDto> call = await api.ListPickupsAsync(signedIn.Tenant, signedIn.Session, http, http.RequestAborted);

        if (Ended(http, call) is { } ended)
        {
            return ended;
        }

        if (call.ErrorCode == "ops.common.not_in_plan")
        {
            return Results.NotFound();
        }

        return new RazorComponentResult<PickupsPage>(new
        {
            Brand = await api.GetBrandAsync(signedIn.Tenant, http.RequestAborted),
            Pickups = call.Value,
            Error = error ?? (call.Value is null ? CustomerPortalEndpoints.Describe(text, call) : null),
            Info = info
        });
    }

    private static async Task<IResult> FormAsync(HttpContext http, CustomerOperationsApi api, IStringLocalizer<CustomerText> text, string? postal, string? city, CustomerPickupBody? entered,
        string? error)
    {
        if (Signed(http) is not { } signedIn)
        {
            return SignIn(http);
        }

        CustomerCall<CustomerPickupOptionsDto> call = await api.GetPickupOptionsAsync(signedIn.Tenant, signedIn.Session, postal, city, http, http.RequestAborted);

        if (Ended(http, call) is { } ended)
        {
            return ended;
        }

        if (call.ErrorCode is "ops.common.not_in_plan" or "ops.collections.not_offered")
        {
            return Results.NotFound();
        }

        return new RazorComponentResult<PickupFormPage>(new
        {
            Brand = await api.GetBrandAsync(signedIn.Tenant, http.RequestAborted),
            Options = call.Value,
            Entered = entered,
            Key = Guid.NewGuid().ToString("N"),
            Error = error ?? (call.Value is null ? CustomerPortalEndpoints.Describe(text, call) : null)
        });
    }

    private static IResult? Ended<T>(HttpContext http, CustomerCall<T> call)
    {
        if (call.ErrorCode == "ops.customers.session_required")
        {
            CustomerSessionCookie.Delete(http.Response);
            return SignIn(http);
        }

        return call.Unavailable ? CustomerUnavailable.Page() : null;
    }

    // Owner, 2026-12-02: the pieces by kind (optional), one count per item type ("kind.{id}").
    private static IReadOnlyList<CustomerPickupKindLineDto> Kinds(IFormCollection form) =>
        form.Keys.Where(name => name.StartsWith("kind.", StringComparison.Ordinal)).Take(50)
            .Select(name => (Id: Guid.TryParse(name[5..], out Guid id) ? id : Guid.Empty,
                Count: int.TryParse(form[name].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) ? count : 0))
            .Where(line => line.Id != Guid.Empty && line.Count > 0).Select(line => new CustomerPickupKindLineDto(line.Id, line.Count)).ToList();

    // Owner, 2026-12-02: not signed in: sign in, then come back to this page (a form posted comes back to the pickups).
    private static IResult SignIn(HttpContext http)
    {
        string here = HttpMethods.IsGet(http.Request.Method) ? http.Request.PathBase + http.Request.Path + http.Request.QueryString : "/customer/pickups";
        return Results.Redirect(CustomerPortalEndpoints.ReturnTo(here) is { } back ? "/customer/sign-in?return=" + Uri.EscapeDataString(back) : "/customer/sign-in");
    }

    private static string Slug(HttpContext http) => CustomerTenantMiddleware.Host(http)?.CanonicalSlug ?? string.Empty;

    private static (Guid Tenant, string Session)? Signed(HttpContext http) =>
        CustomerTenantMiddleware.Host(http)?.TenantId is { } tenant && CustomerSessionCookie.Read(http.Request) is { } session ? (tenant, session) : null;
}
