using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.UseCases.Legal.AddOperationsDataRequestStep;
using Vixly.Operations.Application.UseCases.Legal.AnonymiseOperationsPerson;
using Vixly.Operations.Application.UseCases.Legal.ExportOperationsPersonData;
using Vixly.Operations.Application.UseCases.Legal.GetOperationsDataRequest;
using Vixly.Operations.Application.UseCases.Legal.GetOperationsLegalSettings;
using Vixly.Operations.Application.UseCases.Legal.GetOperationsRetention;
using Vixly.Operations.Application.UseCases.Legal.ListOperationsDataRequests;
using Vixly.Operations.Application.UseCases.Legal.LogOperationsDataRequest;
using Vixly.Operations.Application.UseCases.Legal.SaveOperationsLegalSettings;
using Vixly.Operations.Application.UseCases.Legal.SaveOperationsRetention;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.Legal;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Legal;
using Vixly.Operations.Web.Hosting;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsLegalEndpoints.cs
//
// PURPOSE:
// The company's legal pages (owner, 2026-12-03): data requests, one request, the legal settings and the email catalogue.
//
// RESPONSIBILITIES:
// - GET and POST /staff/legal/requests (list, log); /staff/legal/requests/{id} (record, step, export, anonymise)
// - GET and POST /staff/legal/settings; GET /staff/legal/emails
// - GET and POST /staff/legal/retention (keeping data: periods, counts to confirm, last runs)
//
// IMPORTANT NOTES:
// - The use cases check the rights; export, anonymise and the settings ask for the second factor (redirect to step up)
// - Tenant surface: text from OperationsText, never "Vixly"
// =========================================================
public static class OperationsLegalEndpoints
{
    private const string Root = "/staff/legal";

    public static IEndpointRouteBuilder MapOperationsLegalEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/legal/requests", async (HttpContext http, string? status, int? page, string? done, ListOperationsDataRequestsUseCase list, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors, IStringLocalizer<OperationsText> texts) =>
            await ListAsync(http, Status(status), page ?? 1, null, done is "logged" ? texts["ui.legal_tools.done.logged"].Value : null, list, brand, errors));

        staff.MapPost("/legal/requests", async (HttpContext http, [FromForm] string? customer, [FromForm] string? kind, [FromForm] string? received, [FromForm] string? details,
            LogOperationsDataRequestUseCase log, ListOperationsDataRequestsUseCase list, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            LogOperationsDataRequestResponse response = await log.ExecuteAsync(OperationsCurrentUser.Context(http), new LogOperationsDataRequestRequest
            {
                Customer = customer,
                Kind = Enum.TryParse(kind, false, out OperationsDataRequestKind parsed) && Enum.IsDefined(parsed) ? parsed : OperationsDataRequestKind.See,
                ReceivedOn = DateOnly.TryParse(received, CultureInfo.InvariantCulture, out DateOnly day) ? day : DateOnly.FromDateTime(DateTime.UtcNow),
                Details = details
            }, http.RequestAborted);
            return response.Succeeded ? Results.Redirect(Root + "/requests/" + response.RequestId + "?done=logged") : await ListAsync(http, null, 1, response.Error, null, list, brand, errors);
        });

        staff.MapGet("/legal/requests/{requestId:guid}", async (HttpContext http, Guid requestId, string? done, GetOperationsDataRequestUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors, IStringLocalizer<OperationsText> texts) =>
            await RequestAsync(http, requestId, null, done is "logged" or "step" or "anonymised" ? texts["ui.legal_tools.done." + done].Value : null, get, brand, errors));

        staff.MapPost("/legal/requests/{requestId:guid}/step", async (HttpContext http, Guid requestId, [FromForm] string? step, [FromForm] string? note,
            AddOperationsDataRequestStepUseCase add, GetOperationsDataRequestUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            AddOperationsDataRequestStepResponse response = await add.ExecuteAsync(OperationsCurrentUser.Context(http), new AddOperationsDataRequestStepRequest
            {
                RequestId = requestId,
                Step = Enum.TryParse(step, false, out OperationsDataRequestStep parsed) && Enum.IsDefined(parsed) ? parsed : OperationsDataRequestStep.Note,
                Note = note
            }, http.RequestAborted);
            return response.Succeeded ? Results.Redirect(Root + "/requests/" + requestId + "?done=step") : await RequestAsync(http, requestId, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/legal/requests/{requestId:guid}/export", async (HttpContext http, Guid requestId, ExportOperationsPersonDataUseCase export, GetOperationsDataRequestUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            ExportOperationsPersonDataResponse response = await export.ExecuteAsync(OperationsCurrentUser.Context(http), new ExportOperationsPersonDataRequest
            {
                RequestId = requestId,
                Language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,
                CompanyName = await OperationsStaffResults.CompanyAsync(http, brand)
            }, http.RequestAborted);
            return response.Succeeded
                ? OperationsStaffResults.File(http, response.Content, "application/zip", response.FileName)
                : OperationsStaffEndpoints.StepUp(response.Error, Root + "/requests/" + requestId) ?? await RequestAsync(http, requestId, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/legal/requests/{requestId:guid}/anonymise", async (HttpContext http, Guid requestId, [FromForm] string? confirm, AnonymiseOperationsPersonUseCase anonymise,
            GetOperationsDataRequestUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            if (confirm != "yes")
            {
                return await RequestAsync(http, requestId, OperationsPrivacyErrors.StepInvalid, null, get, brand, errors);
            }

            AnonymiseOperationsPersonResponse response = await anonymise.ExecuteAsync(OperationsCurrentUser.Context(http), new AnonymiseOperationsPersonRequest { RequestId = requestId },
                http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Root + "/requests/" + requestId + "?done=anonymised")
                : OperationsStaffEndpoints.StepUp(response.Error, Root + "/requests/" + requestId) ?? await RequestAsync(http, requestId, response.Error, null, get, brand, errors);
        });

        staff.MapGet("/legal/settings", async (HttpContext http, string? done, GetOperationsLegalSettingsUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await SettingsAsync(http, null, done is "saved" ? texts["ui.legal_tools.done.saved"].Value : null, get, brand, errors));

        staff.MapPost("/legal/settings", async (HttpContext http, [FromForm] bool? privacyFirst, [FromForm] string? days, SaveOperationsLegalSettingsUseCase save,
            GetOperationsLegalSettingsUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            SaveOperationsLegalSettingsResponse response = await save.ExecuteAsync(OperationsCurrentUser.Context(http), new SaveOperationsLegalSettingsRequest
            {
                PrivacyBeforeSignUp = privacyFirst == true,
                DataRequestDays = int.TryParse(days, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) ? number : 0
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Root + "/settings?done=saved")
                : OperationsStaffEndpoints.StepUp(response.Error, Root + "/settings") ?? await SettingsAsync(http, response.Error, null, get, brand, errors);
        });

        staff.MapGet("/legal/retention", async (HttpContext http, string? done, GetOperationsRetentionUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await RetentionAsync(http, null, null, null, done is "saved" ? texts["ui.legal_tools.done.kept"].Value : null, get, brand, errors));

        staff.MapPost("/legal/retention", async (HttpContext http, [FromForm] string? closedAccounts, [FromForm] string? photos, [FromForm] string? conversations,
            [FromForm] string? textLog, [FromForm] bool? confirmed, SaveOperationsRetentionUseCase save, GetOperationsRetentionUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            SaveOperationsRetentionRequest request = new()
            {
                ClosedAccounts = Months(closedAccounts),
                Photos = Months(photos),
                Conversations = Months(conversations),
                TextLog = Months(textLog),
                Confirmed = confirmed == true
            };
            SaveOperationsRetentionResponse response = await save.ExecuteAsync(OperationsCurrentUser.Context(http), request, http.RequestAborted);

            if (response.Succeeded)
            {
                return response.Saved
                    ? Results.Redirect(Root + "/retention?done=saved")
                    : await RetentionAsync(http, null, new(request.ClosedAccounts, request.Photos, request.Conversations, request.TextLog), response.Preview, null, get, brand, errors);
            }

            return OperationsStaffEndpoints.StepUp(response.Error, Root + "/retention")
                ?? await RetentionAsync(http, response.Error, new(request.ClosedAccounts, request.Photos, request.Conversations, request.TextLog), null, null, get, brand, errors);
        });

        staff.MapGet("/legal/emails", async (HttpContext http, GetOperationsLegalSettingsUseCase get, IOperationsEmailCatalogue catalogue, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            // The same rights as the legal settings page (terms right or legal view): the wording the company sends in its name.
            GetOperationsLegalSettingsResponse access = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsLegalSettingsRequest(), http.RequestAborted);
            return OperationsStaffResults.Page<LegalEmailsPage>(http, new
            {
                Company = await OperationsStaffResults.CompanyAsync(http, brand),
                Entries = access.Succeeded ? catalogue.List() : Array.Empty<Vixly.Operations.Application.Legal.OperationsEmailCatalogueEntry>(),
                Error = errors.Describe(access.Error)
            });
        });

        return endpoints;
    }

    // Empty means kept; anything not a whole number is refused by the domain (0).
    private static int? Months(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int months) ? months : 0;

    private static async Task<IResult> RetentionAsync(HttpContext http, Error? error, Vixly.Operations.Application.Legal.OperationsRetentionPeriods? typed,
        Vixly.Operations.Application.Legal.OperationsRetentionCounts? preview, string? info, GetOperationsRetentionUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        GetOperationsRetentionResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsRetentionRequest(), http.RequestAborted);
        return OperationsStaffResults.Page<RetentionPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            Periods = typed ?? response.Periods,
            Preview = preview,
            response.Runs,
            response.DriverPositionDays,
            response.CanEdit,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }

    private static OperationsDataRequestStatus? Status(string? value) =>
        Enum.TryParse(value, false, out OperationsDataRequestStatus parsed) && Enum.IsDefined(parsed) ? parsed : null;

    private static async Task<IResult> ListAsync(HttpContext http, OperationsDataRequestStatus? status, int page, Error? error, string? info, ListOperationsDataRequestsUseCase list,
        GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        ListOperationsDataRequestsResponse response = await list.ExecuteAsync(OperationsCurrentUser.Context(http), new ListOperationsDataRequestsRequest { Status = status, Page = page },
            http.RequestAborted);
        return OperationsStaffResults.Page<DataRequestsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Items,
            response.Total,
            response.Today,
            response.AnswerDays,
            response.CanHandle,
            Status = status,
            Page = page,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }

    private static async Task<IResult> RequestAsync(HttpContext http, Guid requestId, Error? error, string? info, GetOperationsDataRequestUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsDataRequestResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsDataRequestRequest { RequestId = requestId }, http.RequestAborted);
        return OperationsStaffResults.Page<DataRequestPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            Request = response.Request,
            response.Lines,
            Blockers = response.Blockers.Select(blocker => errors.Describe(blocker) ?? blocker.Code).ToArray(),
            response.Today,
            response.CanHandle,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }

    private static async Task<IResult> SettingsAsync(HttpContext http, Error? error, string? info, GetOperationsLegalSettingsUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsLegalSettingsResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsLegalSettingsRequest(), http.RequestAborted);
        return OperationsStaffResults.Page<LegalSettingsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.PrivacyBeforeSignUp,
            response.DataRequestDays,
            response.PrivacyPublished,
            response.CanEdit,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }
}
