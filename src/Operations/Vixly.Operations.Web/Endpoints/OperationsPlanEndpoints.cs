using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.Platform;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.UseCases.Company.CancelOperationsScheduledChange;
using Vixly.Operations.Application.UseCases.Company.RemoveOperationsSavedCard;
using Vixly.Operations.Application.UseCases.Company.TurnOffOperationsAutoCharge;
using Vixly.Operations.Application.UseCases.Company.ResumeOperationsSubscription;
using Vixly.Operations.Application.UseCases.Company.CancelOperationsSubscription;
using Vixly.Operations.Application.UseCases.Company.ChangeOperationsPlan;
using Vixly.Operations.Application.UseCases.Company.GetOperationsBilling;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Editor;
using Vixly.Operations.Web.Components.Settings;
using Vixly.Operations.Web.Hosting;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsPlanEndpoints.cs
//
// PURPOSE:
// The plan and licences on the company's billing tab (owner, 2026-11-19, design P-2 to P-9).
//
// RESPONSIBILITIES:
// - Preview a licence purchase or a plan change, then confirm it with a fresh second-factor code
// - Cancel the change scheduled for the renewal
// - Owner, 2026-12-03 (Terms 9.1): cancel at the end of the period or keep the subscription, turn off automatic charging, remove a saved card
// - Render the billing tab (plan, licences, invoices) for these and for /staff/billing
//
// IMPORTANT NOTES:
// - Static forms with antiforgery (ADR-0019); Platform checks the role, the limit and the step-up again
// - A preview changes nothing; a change charged now applies once its invoice is paid
// =========================================================
public static class OperationsPlanEndpoints
{
    public static IEndpointRouteBuilder MapOperationsPlanEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff/billing/plan").RequireAuthorization().RequireFormToken();

        staff.MapPost("/preview", async (HttpContext http, [FromForm] Guid? plan, [FromForm] string? term, [FromForm] int? licences,
            ChangeOperationsPlanUseCase change, GetOperationsBillingUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText text) =>
        {
            ChangeOperationsPlanRequest request = Request(plan, term, licences, false, null);
            ChangeOperationsPlanResponse response = await Unavailable(() => change.ExecuteAsync(OperationsCurrentUser.Context(http), request, http.RequestAborted));
            return await BillingPageAsync(http, get, brand, text, 1, response.Error, null,
                response.Quote is { } quote ? new OperationsPlanPreview(request.PlanId, request.Term, request.Licences, quote) : null);
        });

        staff.MapPost(string.Empty, async (HttpContext http, [FromForm] Guid? plan, [FromForm] string? term, [FromForm] int? licences, [FromForm] string? code,
            ChangeOperationsPlanUseCase change, GetOperationsBillingUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText text) =>
        {
            ChangeOperationsPlanResponse response = await Unavailable(() => change.ExecuteAsync(OperationsCurrentUser.Context(http), Request(plan, term, licences, true, code), http.RequestAborted));

            return response.Quote is { } quote
                ? Results.Redirect("/staff/billing?done=" + Done(quote))
                : await BillingPageAsync(http, get, brand, text, 1, response.Error, null, null);
        }).RequireRateLimiting(OperationsRateLimits.SecondFactor);

        staff.MapPost("/cancel-scheduled", async (HttpContext http, [FromForm] string? code,
            CancelOperationsScheduledChangeUseCase cancel, GetOperationsBillingUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText text) =>
        {
            CancelOperationsScheduledChangeResponse response = await Unavailable(() => cancel.ExecuteAsync(OperationsCurrentUser.Context(http),
                new CancelOperationsScheduledChangeRequest { Code = code ?? string.Empty }, http.RequestAborted));

            return response.Succeeded
                ? Results.Redirect("/staff/billing?done=scheduled_cancelled")
                : await BillingPageAsync(http, get, brand, text, 1, response.Error, null, null);
        }).RequireRateLimiting(OperationsRateLimits.SecondFactor);

        staff.MapPost("/cancel", async (HttpContext http, [FromForm] string? reason, [FromForm] string? code,
            CancelOperationsSubscriptionUseCase cancel, GetOperationsBillingUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText text) =>
        {
            CancelOperationsSubscriptionResponse response = await Unavailable(() => cancel.ExecuteAsync(OperationsCurrentUser.Context(http),
                new CancelOperationsSubscriptionRequest { Code = code ?? string.Empty, Reason = reason }, http.RequestAborted));

            return response.Succeeded
                ? Results.Redirect("/staff/billing?done=" + (response.EndedNow ? "cancel_ended" : "cancel_requested"))
                : await BillingPageAsync(http, get, brand, text, 1, response.Error, null, null);
        }).RequireRateLimiting(OperationsRateLimits.SecondFactor);

        staff.MapPost("/resume", async (HttpContext http, [FromForm] string? code,
            ResumeOperationsSubscriptionUseCase resume, GetOperationsBillingUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText text) =>
        {
            ResumeOperationsSubscriptionResponse response = await Unavailable(() => resume.ExecuteAsync(OperationsCurrentUser.Context(http),
                new ResumeOperationsSubscriptionRequest { Code = code ?? string.Empty }, http.RequestAborted));

            return response.Succeeded ? Results.Redirect("/staff/billing?done=resumed") : await BillingPageAsync(http, get, brand, text, 1, response.Error, null, null);
        }).RequireRateLimiting(OperationsRateLimits.SecondFactor);

        staff.MapPost("/auto-charge-off", async (HttpContext http, [FromForm] string? code,
            TurnOffOperationsAutoChargeUseCase turnOff, GetOperationsBillingUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText text) =>
        {
            TurnOffOperationsAutoChargeResponse response = await Unavailable(() => turnOff.ExecuteAsync(OperationsCurrentUser.Context(http),
                new TurnOffOperationsAutoChargeRequest { Code = code ?? string.Empty }, http.RequestAborted));

            return response.Succeeded ? Results.Redirect("/staff/billing?done=auto_charge_off") : await BillingPageAsync(http, get, brand, text, 1, response.Error, null, null);
        }).RequireRateLimiting(OperationsRateLimits.SecondFactor);

        staff.MapPost("/cards/{cardId:guid}/remove", async (HttpContext http, Guid cardId, [FromForm] string? code,
            RemoveOperationsSavedCardUseCase remove, GetOperationsBillingUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText text) =>
        {
            RemoveOperationsSavedCardResponse response = await Unavailable(() => remove.ExecuteAsync(OperationsCurrentUser.Context(http),
                new RemoveOperationsSavedCardRequest { Code = code ?? string.Empty, CardId = cardId }, http.RequestAborted));

            return response.Succeeded ? Results.Redirect("/staff/billing?done=card_removed") : await BillingPageAsync(http, get, brand, text, 1, response.Error, null, null);
        }).RequireRateLimiting(OperationsRateLimits.SecondFactor);

        return endpoints;
    }

    // The message after a confirmed change: waiting for payment, scheduled for the renewal, or in force.
    public static string Done(OperationsPlanQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);

        return quote.Timing == "at_period_end" ? "plan_scheduled" : quote.ChargeNow > 0m ? "plan_waiting" : "plan_changed";
    }

    // Only known messages are shown; anything else is ignored.
    public static string? DoneKey(string? done) => done switch
    {
        "plan_scheduled" or "plan_waiting" or "plan_changed" or "scheduled_cancelled" or "cancel_requested" or "cancel_ended" or "resumed" or "auto_charge_off"
            or "card_removed" => "ui.billing.done." + done,
        _ => null
    };

    public static async Task<IResult> BillingPageAsync(HttpContext http, GetOperationsBillingUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText text,
        int page, Error? error, string? info, OperationsPlanPreview? preview, Uri? payUrl = null)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(get);
        ArgumentNullException.ThrowIfNull(brand);
        ArgumentNullException.ThrowIfNull(text);

        string language = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        GetOperationsBillingResponse billing = await Unavailable(() => get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsBillingRequest { Language = language, Page = Math.Max(page, 1) }, http.RequestAborted));
        string? name = (await brand.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsSignInBrandRequest(), http.RequestAborted)).DisplayName;
        http.Response.Headers.CacheControl = "no-store";

        return billing.View is null
            ? new RazorComponentResult<EditorMessagePage>(new { Title = Text(http, "ui.billing.title"), Company = name, Section = "billing", Error = text.Describe(billing.Error) })
            : new RazorComponentResult<BillingPage>(new { Company = name, View = billing.View, Error = text.Describe(error), Info = info, Preview = preview, PayUrl = payUrl });
    }

    private static ChangeOperationsPlanRequest Request(Guid? plan, string? term, int? licences, bool confirm, string? code) => new()
    {
        PlanId = plan ?? Guid.Empty,
        Term = term ?? string.Empty,
        Licences = licences ?? 0,
        Confirm = confirm,
        Code = code ?? string.Empty
    };

    private static string Text(HttpContext http, string key) => http.RequestServices.GetRequiredService<IStringLocalizer<OperationsText>>()[key].Value;

    private static async Task<T> Unavailable<T>(Func<Task<T>> call)
    {
        try
        {
            return await call();
        }
        catch (OperationsPlatformUnavailableException exception)
        {
            throw new BadHttpRequestException("Platform is not available.", StatusCodes.Status503ServiceUnavailable, exception);
        }
    }
}
