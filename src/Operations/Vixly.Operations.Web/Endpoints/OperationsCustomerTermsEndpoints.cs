using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.UseCases.CustomerTerms.DeleteOperationsCustomerTermsDraft;
using Vixly.Operations.Application.UseCases.CustomerTerms.ExportOperationsCustomerTermsAcceptances;
using Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsProof;
using Vixly.Operations.Application.UseCases.CustomerTerms.ListOperationsCustomerTermsAcceptances;
using Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsDocument;
using Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsList;
using Vixly.Operations.Application.UseCases.CustomerTerms.PublishOperationsCustomerTermsDocument;
using Vixly.Operations.Application.UseCases.CustomerTerms.SaveOperationsCustomerTermsDraft;
using Vixly.Operations.Application.UseCases.CustomerTerms.StartOperationsCustomerTermsDraft;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Settings;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsCustomerTermsEndpoints.cs
//
// PURPOSE:
// Settings → Terms and privacy (owner, 2026-11-25): the company's terms of service and privacy notice for its customers.
//
// RESPONSIBILITIES:
// - GET the list and one version; POST start, save, publish and delete
// - GET the Acceptances tab, its CSV and the proof of an acceptance recorded at the counter (owner, 2026-11-26)
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide; the use cases check it
// - Static forms with antiforgery and the form guard (ADR-0019)
// - A refused save shows the page again with what was typed, so nothing is lost
// - The CSV and the proof are sent with no-store and nosniff
// =========================================================
public static class OperationsCustomerTermsEndpoints
{
    private const string Root = "/staff/settings/terms";

    public static IEndpointRouteBuilder MapOperationsCustomerTermsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/settings/terms", async (HttpContext http, string? done, GetOperationsCustomerTermsListUseCase list, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await ListAsync(http, null, Done(texts, done), list, brand, errors));

        staff.MapPost("/settings/terms/new", async (HttpContext http, [FromForm] string? kind, [FromForm] string? version, [FromForm] string? from,
            StartOperationsCustomerTermsDraftUseCase start, GetOperationsCustomerTermsListUseCase list, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            StartOperationsCustomerTermsDraftResponse response = await start.ExecuteAsync(OperationsCurrentUser.Context(http), new StartOperationsCustomerTermsDraftRequest
            {
                Kind = Enum.TryParse(kind, false, out OperationsCustomerTermsKind parsed) && Enum.IsDefined(parsed) ? parsed : 0,
                Version = version,
                From = Enum.TryParse(from, false, out OperationsCustomerTermsStart origin) && Enum.IsDefined(origin) ? origin : 0,
                Website = "https://" + http.Request.Host.Value
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Root + "/" + response.DocumentId + "?done=started")
                : await ListAsync(http, response.Error, null, list, brand, errors);
        });

        staff.MapGet("/settings/terms/{documentId:guid}", async (HttpContext http, Guid documentId, string? language, string? done, GetOperationsCustomerTermsDocumentUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors, IStringLocalizer<OperationsText> texts) =>
            await DocumentAsync(http, documentId, Language(language), null, Done(texts, done), null, get, brand, errors));

        staff.MapPost("/settings/terms/{documentId:guid}/save", async (HttpContext http, Guid documentId, [FromForm] string? version, [FromForm] string? acceptance,
            [FromForm] string? effective, [FromForm] string? language, [FromForm] string? body, [FromForm] string? summary, SaveOperationsCustomerTermsDraftUseCase save,
            GetOperationsCustomerTermsDocumentUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            string chosen = Language(language);
            bool dated = DateOnly.TryParseExact(effective, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day);
            SaveOperationsCustomerTermsDraftResponse response = string.IsNullOrWhiteSpace(effective) || dated
                ? await save.ExecuteAsync(OperationsCurrentUser.Context(http), new SaveOperationsCustomerTermsDraftRequest
                {
                    DocumentId = documentId,
                    Version = version,
                    AcceptanceRequired = acceptance == "true",
                    EffectiveDate = dated ? day : null,
                    Language = chosen,
                    Body = body,
                    Summary = summary
                }, http.RequestAborted)
                : SaveOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.EffectiveInvalid);

            return response.Succeeded
                ? Results.Redirect(Root + "/" + documentId + "?language=" + chosen + "&done=saved")
                : await DocumentAsync(http, documentId, chosen, response.Error, null, new CustomerTermsTyped(version, acceptance == "true", effective, body, summary), get, brand, errors);
        });

        staff.MapPost("/settings/terms/{documentId:guid}/publish", async (HttpContext http, Guid documentId, [FromForm] string? email, PublishOperationsCustomerTermsDocumentUseCase publish,
            GetOperationsCustomerTermsDocumentUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            PublishOperationsCustomerTermsDocumentResponse response = await publish.ExecuteAsync(OperationsCurrentUser.Context(http),
                new PublishOperationsCustomerTermsDocumentRequest { DocumentId = documentId, EmailCustomers = email == "true" }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Root + "?done=published")
                : await DocumentAsync(http, documentId, "en", response.Error, null, null, get, brand, errors);
        });

        staff.MapPost("/settings/terms/{documentId:guid}/delete", async (HttpContext http, Guid documentId, DeleteOperationsCustomerTermsDraftUseCase delete,
            GetOperationsCustomerTermsDocumentUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            DeleteOperationsCustomerTermsDraftResponse response = await delete.ExecuteAsync(OperationsCurrentUser.Context(http),
                new DeleteOperationsCustomerTermsDraftRequest { DocumentId = documentId }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Root + "?done=deleted")
                : await DocumentAsync(http, documentId, "en", response.Error, null, null, get, brand, errors);
        });

        // Owner, 2026-11-26: who accepted, filtered by version and searched by customer.
        staff.MapGet("/settings/terms/acceptances", async (HttpContext http, Guid? version, string? search, int? page, ListOperationsCustomerTermsAcceptancesUseCase list,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            ListOperationsCustomerTermsAcceptancesResponse response = await list.ExecuteAsync(OperationsCurrentUser.Context(http), new ListOperationsCustomerTermsAcceptancesRequest
            {
                DocumentId = version,
                Search = search,
                Page = page ?? 1
            }, http.RequestAborted);
            return OperationsStaffResults.Page<CustomerTermsAcceptancesPage>(http, new
            {
                Company = await OperationsStaffResults.CompanyAsync(http, brand),
                response.Succeeded,
                response.Lines,
                response.Total,
                response.Page,
                response.Versions,
                response.TimeZone,
                Version = version,
                Search = search,
                Error = errors.Describe(response.Error)
            });
        });

        staff.MapGet("/settings/terms/acceptances/export", async (HttpContext http, Guid? version, string? search, ExportOperationsCustomerTermsAcceptancesUseCase export,
            IStringLocalizer<OperationsText> texts) =>
        {
            ExportOperationsCustomerTermsAcceptancesResponse response = await export.ExecuteAsync(OperationsCurrentUser.Context(http),
                new ExportOperationsCustomerTermsAcceptancesRequest { DocumentId = version, Search = search }, http.RequestAborted);

            if (!response.Succeeded)
            {
                return Results.NotFound();
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            byte[] csv = OperationsCustomerTermsAcceptanceCsv.Write(response.Lines,
                OperationsCustomerTermsAcceptanceCsv.Columns.Select(key => texts["ui.customer_terms.acceptances.column." + key].Value).ToList(),
                source => texts["ui.customer_terms.how." + source].Value);
            return Results.File(csv, "text/csv; charset=utf-8", "terms-acceptances-" + DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv");
        });

        staff.MapGet("/settings/terms/acceptances/{acceptanceId:guid}/proof", async (HttpContext http, Guid acceptanceId, GetOperationsCustomerTermsProofUseCase proof) =>
        {
            GetOperationsCustomerTermsProofResponse response = await proof.ExecuteAsync(OperationsCurrentUser.Context(http),
                new GetOperationsCustomerTermsProofRequest { AcceptanceId = acceptanceId }, http.RequestAborted);

            if (!response.Succeeded)
            {
                return Results.NotFound();
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(response.Content, response.ContentType, "terms-" + acceptanceId.ToString("N")[..8] + (response.ContentType switch
            {
                "application/pdf" => ".pdf",
                "image/jpeg" => ".jpg",
                _ => ".png"
            }));
        });

        return endpoints;
    }

    private static string Language(string? language) => language is "fr" or "es" ? language : "en";

    private static string? Done(IStringLocalizer<OperationsText> texts, string? done) => done switch
    {
        "started" => texts["ui.customer_terms.started"].Value,
        "saved" => texts["ui.customer_terms.saved"].Value,
        "published" => texts["ui.customer_terms.published"].Value,
        "deleted" => texts["ui.customer_terms.deleted"].Value,
        _ => null
    };

    private static async Task<IResult> ListAsync(HttpContext http, Error? error, string? info, GetOperationsCustomerTermsListUseCase list, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsCustomerTermsListResponse response = await list.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsCustomerTermsListRequest(), http.RequestAborted);
        return OperationsStaffResults.Page<CustomerTermsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Succeeded,
            response.Documents,
            response.TimeZone,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }

    private static async Task<IResult> DocumentAsync(HttpContext http, Guid documentId, string language, Error? error, string? info, CustomerTermsTyped? typed,
        GetOperationsCustomerTermsDocumentUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        GetOperationsCustomerTermsDocumentResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http),
            new GetOperationsCustomerTermsDocumentRequest { DocumentId = documentId }, http.RequestAborted);

        if (response.Document is null && response.Error?.Code == OperationsCustomerTermsErrors.NotFound.Code)
        {
            return Results.NotFound();
        }

        return OperationsStaffResults.Page<CustomerTermsDocumentPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Succeeded,
            response.Document,
            response.State,
            response.Accepted,
            response.CustomersToAsk,
            response.TimeZone,
            Language = language,
            Typed = typed,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }
}
