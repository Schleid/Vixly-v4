using System.Globalization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Contracts.Operations.Billing;
using Vixly.Customer.Resources;
using Vixly.Customer.Web.Components.Portal;
using Vixly.Customer.Web.Operations;
using Vixly.Customer.Web.Tenancy;

namespace Vixly.Customer.Web.Portal;

// =========================================================
// FILE: CustomerAccountEndpoints.cs
//
// PURPOSE:
// Pay my account on the portal (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - /customer/account/pay: how much (the balance, what is overdue or another amount) and how
// - Card: Stripe's page, then the card page; Zelle or bank transfer: the details, then "I have sent the payment"
// - /customer/account/payments/{id}/pdf: a receipt
//
// IMPORTANT NOTES:
// - Signed-in pages; Operations checks the session, the account and the amount on every call (S-3)
// - Nothing is cached (no-store)
// =========================================================
public static class CustomerAccountEndpoints
{
    public static IEndpointRouteBuilder MapCustomerAccountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder portal = endpoints.MapGroup("/account");
        portal.WithMetadata(new RequireAntiforgeryTokenAttribute());
        portal.AddEndpointFilter(async (context, next) =>
        {
            context.HttpContext.Response.Headers.CacheControl = "no-store";
            return context.HttpContext.Features.Get<IAntiforgeryValidationFeature>() is { IsValid: false } ? Results.BadRequest() : await next(context);
        });

        portal.MapGet("/pay", async (HttpContext http, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
            await ChoiceAsync(http, api, text, null, null));

        // The amount chosen, then the way: the card goes to Stripe's page; Zelle and bank transfer show the details to pay with.
        portal.MapPost("/pay", async (HttpContext http, [FromForm] string? amount, [FromForm] string? other, [FromForm] string? method, CustomerOperationsApi api,
            IStringLocalizer<CustomerText> text) =>
        {
            if (CustomerTenantMiddleware.Host(http)?.TenantId is not { } tenant || CustomerSessionCookie.Read(http.Request) is not { } session)
            {
                return Results.Redirect("/customer/sign-in");
            }

            if (Amount(amount == "other" ? other : amount) is not { } chosen)
            {
                return await ChoiceAsync(http, api, text, text["ui.account_pay.err_amount"].Value, other);
            }

            if (method == CustomerPayMethods.Card)
            {
                CustomerCall<CustomerCardStartDto> started = await api.StartAccountCardAsync(tenant, session, chosen, "https://" + http.Request.Host.Value + "/customer/invoices/card/", http,
                    http.RequestAborted);
                return started.Value is { } card
                    ? Results.Redirect("/customer/invoices/card/" + card.ChargeId)
                    : await ChoiceAsync(http, api, text, CustomerPortalEndpoints.Describe(text, started), other);
            }

            return method is CustomerPayMethods.Zelle or CustomerPayMethods.BankTransfer
                ? Results.Redirect("/customer/account/pay/" + method + "?amount=" + chosen.ToString("0.00", CultureInfo.InvariantCulture))
                : Results.Redirect("/customer/account/pay");
        });

        portal.MapGet("/pay/{method}", async (HttpContext http, string method, string? amount, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (CustomerTenantMiddleware.Host(http)?.TenantId is not { } tenant || CustomerSessionCookie.Read(http.Request) is not { } session)
            {
                return Results.Redirect("/customer/sign-in");
            }

            if (method is not (CustomerPayMethods.Zelle or CustomerPayMethods.BankTransfer) || Amount(amount) is not { } chosen)
            {
                return Results.Redirect("/customer/account/pay");
            }

            CustomerCall<CustomerPayDto> call = await api.GetAccountPayAsync(tenant, session, method, chosen, http, http.RequestAborted);
            return MethodPage(await api.GetBrandAsync(tenant, http.RequestAborted), method, chosen, call.Value, call.Value is null ? CustomerPortalEndpoints.Describe(text, call) : null);
        });

        portal.MapPost("/pay/{method}", async (HttpContext http, string method, [FromForm] string? amount, [FromForm] string? reference, [FromForm] string? terms, [FromForm] string? key,
            CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (CustomerTenantMiddleware.Host(http)?.TenantId is not { } tenant || CustomerSessionCookie.Read(http.Request) is not { } session)
            {
                return Results.Redirect("/customer/sign-in");
            }

            if (method is not (CustomerPayMethods.Zelle or CustomerPayMethods.BankTransfer) || Amount(amount) is not { } chosen)
            {
                return Results.Redirect("/customer/account/pay");
            }

            Guid requestKey = Guid.TryParseExact(key, "N", out Guid parsed) ? parsed : Guid.NewGuid();
            CustomerCall<CustomerPayReportDto> sent = await api.ReportAccountPayAsync(tenant, session, method, new CustomerAccountPayBody(chosen, reference, terms == "true", requestKey), http,
                http.RequestAborted);

            if (sent.Value is { } reported)
            {
                return Results.Redirect("/customer/invoices?done=account_reported&number=" + Uri.EscapeDataString(reported.PaymentNumber) + "#account");
            }

            CustomerCall<CustomerPayDto> details = await api.GetAccountPayAsync(tenant, session, method, chosen, http, http.RequestAborted);
            return MethodPage(await api.GetBrandAsync(tenant, http.RequestAborted), method, chosen, details.Value, CustomerPortalEndpoints.Describe(text, sent), requestKey.ToString("N"), reference);
        });

        // The credit contract (owner, 2026-11-11, section 8): sign on the phone; the contract to read; the signed copy.
        portal.MapGet("/sign", async (HttpContext http, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) => await SignPageAsync(http, api, text, null, null));

        portal.MapPost("/sign", async (HttpContext http, [FromForm] string? agreed, [FromForm] string? name, CustomerOperationsApi api, IStringLocalizer<CustomerText> text) =>
        {
            if (CustomerTenantMiddleware.Host(http)?.TenantId is not { } tenant || CustomerSessionCookie.Read(http.Request) is not { } session)
            {
                return Results.Redirect("/customer/sign-in");
            }

            CustomerCall<object> signed = await api.SignCreditAsync(tenant, session, new CustomerCreditSignBody(agreed == "true", name), http, http.RequestAborted);
            return signed.ErrorCode is null && !signed.Unavailable
                ? Results.Redirect("/customer/invoices?done=signed#account")
                : await SignPageAsync(http, api, text, CustomerPortalEndpoints.Describe(text, signed), name);
        });

        portal.MapGet("/contract", async (HttpContext http, string? copy, CustomerOperationsApi api) =>
        {
            if (CustomerTenantMiddleware.Host(http)?.TenantId is not { } tenant || CustomerSessionCookie.Read(http.Request) is not { } session
                || await api.GetCreditContractAsync(tenant, session, copy == "signed", http, http.RequestAborted) is not { } document)
            {
                return Results.NotFound();
            }

            http.Response.Headers.XContentTypeOptions = "nosniff";
            http.Response.Headers.ContentSecurityPolicy = "default-src 'none'; sandbox";
            return Results.File(document.Content, "application/pdf", document.FileName);
        });

        portal.MapGet("/payments/{accountPaymentId:guid}/pdf", async (HttpContext http, Guid accountPaymentId, CustomerOperationsApi api) =>
        {
            if (CustomerTenantMiddleware.Host(http)?.TenantId is not { } tenant || CustomerSessionCookie.Read(http.Request) is not { } session
                || await api.GetAccountReceiptAsync(tenant, session, accountPaymentId, http, http.RequestAborted) is not { } document)
            {
                return Results.NotFound();
            }

            http.Response.Headers.XContentTypeOptions = "nosniff";
            http.Response.Headers.ContentSecurityPolicy = "default-src 'none'; sandbox";
            return Results.File(document.Content, "application/pdf", document.FileName);
        });

        return endpoints;
    }

    private static async Task<IResult> SignPageAsync(HttpContext http, CustomerOperationsApi api, IStringLocalizer<CustomerText> text, string? error, string? name)
    {
        if (CustomerTenantMiddleware.Host(http)?.TenantId is not { } tenant || CustomerSessionCookie.Read(http.Request) is not { } session)
        {
            return Results.Redirect("/customer/sign-in");
        }

        CustomerCall<CustomerCreditSigningDto> call = await api.GetCreditSigningAsync(tenant, session, http, http.RequestAborted);

        if (call.ErrorCode == "ops.customers.session_required")
        {
            CustomerSessionCookie.Delete(http.Response);
            return Results.Redirect("/customer/sign-in");
        }

        if (call.Value is not { } signing)
        {
            return Results.Redirect("/customer/invoices");
        }

        return new RazorComponentResult<CreditSignPage>(new
        {
            Brand = await api.GetBrandAsync(tenant, http.RequestAborted),
            Signing = signing,
            Name = name,
            Error = error
        });
    }

    private static async Task<IResult> ChoiceAsync(HttpContext http, CustomerOperationsApi api, IStringLocalizer<CustomerText> text, string? error, string? other)
    {
        if (CustomerTenantMiddleware.Host(http)?.TenantId is not { } tenant || CustomerSessionCookie.Read(http.Request) is not { } session)
        {
            return Results.Redirect("/customer/sign-in");
        }

        CustomerCall<CustomerCreditAccountDto> credit = await api.GetCreditAccountAsync(tenant, session, http, http.RequestAborted);

        if (credit.ErrorCode == "ops.customers.session_required")
        {
            CustomerSessionCookie.Delete(http.Response);
            return Results.Redirect("/customer/sign-in");
        }

        if (credit.Value is not { HasAccount: true } account)
        {
            return Results.Redirect("/customer/invoices");
        }

        return new RazorComponentResult<AccountPayPage>(new
        {
            Brand = await api.GetBrandAsync(tenant, http.RequestAborted),
            Credit = account,
            Other = other,
            Error = error ?? (credit.Value is null ? CustomerPortalEndpoints.Describe(text, credit) : null)
        });
    }

    private static IResult MethodPage(Vixly.Contracts.Operations.Customers.CustomerPortalBrandDto? brand, string method, decimal amount, CustomerPayDto? pay, string? error,
        string? key = null, string? reference = null) =>
        new RazorComponentResult<PayMethodPage>(new Dictionary<string, object?>
        {
            ["Brand"] = brand,
            ["Method"] = method,
            ["Pay"] = pay,
            ["Error"] = error,
            ["Key"] = key ?? Guid.NewGuid().ToString("N"),
            ["Reference"] = reference,
            ["Action"] = "/customer/account/pay/" + method,
            ["Amount"] = amount.ToString("0.00", CultureInfo.InvariantCulture),
            ["Back"] = "/customer/invoices#account"
        });

    // An amount typed by the customer: up to two decimals, above zero.
    internal static decimal? Amount(string? typed) =>
        decimal.TryParse(typed?.Trim().Replace(",", string.Empty, StringComparison.Ordinal), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
            && value > 0m && decimal.Round(value, 2) == value && value <= 100_000_000m
            ? value
            : null;
}
