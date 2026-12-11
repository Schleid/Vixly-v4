using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.Mail.GetOperationsCompanyMail;
using Vixly.Operations.Application.UseCases.Mail.SaveOperationsCompanyMail;
using Vixly.Operations.Application.UseCases.Mail.TestOperationsCompanyMail;
using Vixly.Operations.Application.UseCases.Mail.TurnOffOperationsCompanyMail;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.Mail;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Mail;
using Vixly.Operations.Web.Hosting;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsEmailSettingsEndpoints.cs
//
// PURPOSE:
// Settings → Email (owner, 2026-12-03): the company's own mail server.
//
// RESPONSIBILITIES:
// - GET /staff/settings/email; POST to save, /test to send a test email, /off to stop using it
//
// IMPORTANT NOTES:
// - Static forms with antiforgery and the form guard (ADR-0019); the use cases check every permission
// - Saving and turning off need a fresh second factor (the confirm page, then back here)
// - A failed test shows the server's own answer
// =========================================================
public static class OperationsEmailSettingsEndpoints
{
    public static IEndpointRouteBuilder MapOperationsEmailSettingsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/settings/email", async (HttpContext http, string? done, GetOperationsCompanyMailUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await PageAsync(http, null, null, done is "saved" or "tested" or "off" ? texts["ui.email_settings.done." + done].Value : null, get, brand, errors));

        staff.MapPost("/settings/email", async (HttpContext http, [FromForm] string? fromAddress, [FromForm] string? fromName, [FromForm] string? replyTo, [FromForm] string? host,
            [FromForm] string? port, [FromForm] bool? useTls, [FromForm] string? userName, [FromForm] string? password, SaveOperationsCompanyMailUseCase save,
            GetOperationsCompanyMailUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            if (!int.TryParse(port, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
            {
                return await PageAsync(http, OperationsCompanyMailErrors.ServerInvalid, null, null, get, brand, errors);
            }

            SaveOperationsCompanyMailResponse response = await save.ExecuteAsync(OperationsCurrentUser.Context(http), new SaveOperationsCompanyMailRequest
            {
                FromAddress = fromAddress, FromName = fromName, ReplyTo = replyTo, Host = host, Port = number, UseTls = useTls == true, UserName = userName, Password = password
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/settings/email?done=saved")
                : OperationsStaffEndpoints.StepUp(response.Error, "/staff/settings/email") ?? await PageAsync(http, response.Error, null, null, get, brand, errors);
        });

        staff.MapPost("/settings/email/test", async (HttpContext http, TestOperationsCompanyMailUseCase test, GetOperationsCompanyMailUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            TestOperationsCompanyMailResponse response = await test.ExecuteAsync(OperationsCurrentUser.Context(http), new TestOperationsCompanyMailRequest(), http.RequestAborted);
            return response.Succeeded ? Results.Redirect("/staff/settings/email?done=tested") : await PageAsync(http, response.Error, response.Detail, null, get, brand, errors);
        });

        staff.MapPost("/settings/email/off", async (HttpContext http, TurnOffOperationsCompanyMailUseCase off, GetOperationsCompanyMailUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            TurnOffOperationsCompanyMailResponse response = await off.ExecuteAsync(OperationsCurrentUser.Context(http), new TurnOffOperationsCompanyMailRequest(), http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/settings/email?done=off")
                : OperationsStaffEndpoints.StepUp(response.Error, "/staff/settings/email") ?? await PageAsync(http, response.Error, null, null, get, brand, errors);
        });

        return endpoints;
    }

    private static async Task<IResult> PageAsync(HttpContext http, Error? error, string? detail, string? info, GetOperationsCompanyMailUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsCompanyMailResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsCompanyMailRequest(), http.RequestAborted);
        string? message = errors.Describe(error ?? response.Error);
        return OperationsStaffResults.Page<EmailSettingsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.State,
            response.FromAddress,
            response.FromName,
            response.ReplyTo,
            response.Host,
            response.Port,
            response.UseTls,
            response.UserName,
            response.PasswordSet,
            response.StateUtc,
            response.ProblemReason,
            response.Held,
            response.Dropped,
            response.Records,
            response.CanEdit,
            Error = message is not null && detail is not null ? message + " " + detail : message,
            Info = info
        });
    }
}
