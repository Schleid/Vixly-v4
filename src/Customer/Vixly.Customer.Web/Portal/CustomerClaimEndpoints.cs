using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Localization;
using Vixly.Contracts.Operations.Claims;
using Vixly.Customer.Resources;
using Vixly.Customer.Web.Components.Portal;
using Vixly.Customer.Web.Operations;
using Vixly.Customer.Web.Tenancy;

namespace Vixly.Customer.Web.Portal;

// =========================================================
// FILE: CustomerClaimEndpoints.cs
//
// PURPOSE:
// The customer's claims on the portal (claims step 3; design approved by the owner, 2026-10-19; portal and emails agreed 2026-11-08).
//
// RESPONSIBILITIES:
// - /customer/claims: the list; /customer/claims/new?shipment={id}: open one on a shipment, with a first file
// - /customer/claims/{id}: the claim, its messages, its files, the decision; write back and add files
//
// IMPORTANT NOTES:
// - Signed-in pages; Operations checks the session, the ownership and the company setting on every call (S-3)
// - Nothing is cached (no-store); forms carry antiforgery and a form key (ADR-0019)
// - Files: PDF, PNG or JPEG up to 10 MB, checked again by Operations
// - Operations down: the "Please try again" page, and the customer stays signed in
// =========================================================
public static class CustomerClaimEndpoints
{
    private const int MaxFileBytes = 10 * 1024 * 1024;

    public static IEndpointRouteBuilder MapCustomerClaimEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder portal = endpoints.MapGroup("/claims");
        portal.WithMetadata(new RequireAntiforgeryTokenAttribute());
        portal.AddEndpointFilter(async (context, next) =>
        {
            context.HttpContext.Response.Headers.CacheControl = "no-store";
            return context.HttpContext.Features.Get<IAntiforgeryValidationFeature>() is { IsValid: false } ? Results.BadRequest() : await next(context);
        });

        portal.MapGet("/", async (HttpContext http, string? done, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (Signed(http) is not { } signedIn)
            {
                return Results.Redirect("/customer/sign-in");
            }

            CustomerCall<CustomerClaimsDto> call = await api.ListClaimsAsync(signedIn.Tenant, signedIn.Session, http, http.RequestAborted);

            if (Ended(http, call) is { } ended)
            {
                return ended;
            }

            return new RazorComponentResult<ClaimsPage>(new { Brand = await api.GetBrandAsync(signedIn.Tenant, http.RequestAborted), Claims = call.Value, Error = call.Value is null ? CustomerPortalEndpoints.Describe(text, call) : null });
        });

        portal.MapGet("/new", async (HttpContext http, Guid? shipment, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
            await FormAsync(http, shipment ?? Guid.Empty, api, text, null, null));

        portal.MapPost("/new", async (HttpContext http, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (Signed(http) is not { } signedIn)
            {
                return Results.Redirect("/customer/sign-in");
            }

            IFormCollection form;

            // A file above the form limit fails while the form is read: the customer sees the file rule, not an error page.
            try
            {
                form = await http.Request.ReadFormAsync(http.RequestAborted);
            }
            catch (Exception exception) when (exception is InvalidDataException or BadHttpRequestException)
            {
                return await FormAsync(http, Guid.TryParse(http.Request.Query["shipment"], out Guid asked) ? asked : Guid.Empty, api, text, null, text["ops.claims.file_invalid"].Value);
            }

            CustomerClaimBody body = Entered(form);

            if (await FileAsync(form, http) is not { } file)
            {
                return await FormAsync(http, body.ShipmentId, api, text, body, text["ops.claims.file_invalid"].Value);
            }

            if (!string.IsNullOrWhiteSpace(form["amount"]) && body.AmountClaimed is null)
            {
                return await FormAsync(http, body.ShipmentId, api, text, body, text["ops.claims.amount_invalid"].Value);
            }

            body = body with { File = file.Content, FileName = file.Name };
            CustomerCall<CustomerClaimCreatedDto> call = await api.OpenClaimAsync(signedIn.Tenant, signedIn.Session, body, http, http.RequestAborted);

            if (Ended(http, call) is { } ended && !call.Unavailable)
            {
                return ended;
            }

            return call.Value is { } created
                ? Results.Redirect("/customer/claims/" + created.ClaimId + "?done=opened")
                : await FormAsync(http, body.ShipmentId, api, text, body with { File = null }, CustomerPortalEndpoints.Describe(text, call));
        }).WithFormOptions(multipartBodyLengthLimit: MaxFileBytes + (1024 * 1024));

        portal.MapGet("/{claimId:guid}", async (HttpContext http, Guid claimId, string? done, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
            await ClaimAsync(http, claimId, api, null, done is "opened" or "sent" or "added" ? text["ui.claims.done." + done].Value : null));

        portal.MapPost("/{claimId:guid}/messages", async (HttpContext http, Guid claimId, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (Signed(http) is not { } signedIn)
            {
                return Results.Redirect("/customer/sign-in");
            }

            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            CustomerCall<object> call = await api.WriteClaimAsync(signedIn.Tenant, signedIn.Session, claimId, new CustomerClaimReplyBody(form["message"].ToString(), form["key"].ToString()), http, http.RequestAborted);

            if (Ended(http, call) is { } ended && !call.Unavailable)
            {
                return ended;
            }

            return call.Succeeded
                ? Results.Redirect("/customer/claims/" + claimId + "?done=sent")
                : await ClaimAsync(http, claimId, api, CustomerPortalEndpoints.Describe(text, call), null);
        });

        portal.MapPost("/{claimId:guid}/files", async (HttpContext http, Guid claimId, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (Signed(http) is not { } signedIn)
            {
                return Results.Redirect("/customer/sign-in");
            }

            IFormCollection form;

            try
            {
                form = await http.Request.ReadFormAsync(http.RequestAborted);
            }
            catch (Exception exception) when (exception is InvalidDataException or BadHttpRequestException)
            {
                return await ClaimAsync(http, claimId, api, text["ops.claims.file_invalid"].Value, null);
            }

            if (await FileAsync(form, http) is not { Content: not null } file)
            {
                return await ClaimAsync(http, claimId, api, text["ops.claims.file_invalid"].Value, null);
            }

            CustomerCall<object> call = await api.AddClaimFileAsync(signedIn.Tenant, signedIn.Session, claimId, new CustomerClaimFileBody(file.Content, file.Name, form["key"].ToString()), http, http.RequestAborted);

            if (Ended(http, call) is { } ended && !call.Unavailable)
            {
                return ended;
            }

            return call.Succeeded
                ? Results.Redirect("/customer/claims/" + claimId + "?done=added")
                : await ClaimAsync(http, claimId, api, CustomerPortalEndpoints.Describe(text, call), null);
        }).WithFormOptions(multipartBodyLengthLimit: MaxFileBytes + (1024 * 1024));

        return endpoints;
    }

    private static CustomerClaimBody Entered(IFormCollection form) => new(
        Guid.TryParse(form["shipment"], out Guid shipment) ? shipment : Guid.Empty,
        Guid.TryParse(form["parcel"], out Guid parcel) ? parcel : null,
        form["kind"].ToString(),
        DateOnly.TryParseExact(form["found"].ToString(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateOnly day) ? day : null,
        form["description"].ToString(),
        Amount(form["amount"].ToString()),
        null,
        null,
        form["key"].ToString());

    // An amount as typed: 120.50 or 120,50; nothing else.
    private static decimal? Amount(string typed)
    {
        string value = typed.Trim().Replace(" ", string.Empty, StringComparison.Ordinal);

        if (value.Contains(',', StringComparison.Ordinal) && !value.Contains('.', StringComparison.Ordinal))
        {
            value = value.Replace(',', '.');
        }

        return decimal.TryParse(value, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out decimal amount) ? amount : null;
    }

    // The file, if one was chosen; null when it is too large. No file: an empty answer.
    private static async Task<(byte[]? Content, string? Name)?> FileAsync(IFormCollection form, HttpContext http)
    {
        if (form.Files.GetFile("file") is not { Length: > 0 } file)
        {
            return (null, null);
        }

        if (file.Length > MaxFileBytes)
        {
            return null;
        }

        using MemoryStream buffer = new((int)file.Length);
        await file.CopyToAsync(buffer, http.RequestAborted);
        return (buffer.ToArray(), file.FileName);
    }

    private static async Task<IResult> FormAsync(HttpContext http, Guid shipmentId, CustomerOperationsApi api, IStringLocalizer<CustomerText> text, CustomerClaimBody? entered, string? error)
    {
        if (Signed(http) is not { } signedIn)
        {
            return Results.Redirect("/customer/sign-in");
        }

        CustomerCall<CustomerClaimFormDto> call = await api.PrepareClaimAsync(signedIn.Tenant, signedIn.Session, shipmentId, http, http.RequestAborted);

        if (Ended(http, call) is { } ended)
        {
            return ended;
        }

        return call.Value is { } form
            ? new RazorComponentResult<ClaimFormPage>(new { Brand = await api.GetBrandAsync(signedIn.Tenant, http.RequestAborted), Form = form, Entered = entered, Error = error })
            : Results.NotFound();
    }

    private static async Task<IResult> ClaimAsync(HttpContext http, Guid claimId, CustomerOperationsApi api, string? error, string? info)
    {
        if (Signed(http) is not { } signedIn)
        {
            return Results.Redirect("/customer/sign-in");
        }

        CustomerCall<CustomerClaimDto> call = await api.GetClaimAsync(signedIn.Tenant, signedIn.Session, claimId, http, http.RequestAborted);

        if (Ended(http, call) is { } ended)
        {
            return ended;
        }

        return call.Value is { } claim
            ? new RazorComponentResult<ClaimPage>(new { Brand = await api.GetBrandAsync(signedIn.Tenant, http.RequestAborted), Claim = claim, Error = error, Info = info })
            : Results.NotFound();
    }

    // The session ended: sign in again. Operations down: "Please try again", still signed in.
    private static IResult? Ended<T>(HttpContext http, CustomerCall<T> call)
    {
        if (call.ErrorCode == "ops.customers.session_required")
        {
            CustomerSessionCookie.Delete(http.Response);
            return Results.Redirect("/customer/sign-in");
        }

        return call.Unavailable ? CustomerUnavailable.Page() : null;
    }

    private static (Guid Tenant, string Session)? Signed(HttpContext http) =>
        CustomerTenantMiddleware.Host(http)?.TenantId is { } tenant && CustomerSessionCookie.Read(http.Request) is { } session ? (tenant, session) : null;
}
