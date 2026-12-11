using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.UseCases.Exports.DownloadOperationsDataExport;
using Vixly.Operations.Application.UseCases.Exports.DownloadOperationsDataExportLink;
using Vixly.Operations.Application.UseCases.Exports.GetOperationsDataExport;
using Vixly.Operations.Application.UseCases.Exports.StartOperationsDataExport;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Settings;
using Vixly.Operations.Web.Hosting;
using Vixly.Operations.Web.Security;
using Vixly.Operations.Web.Tenancy;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsDataExportEndpoints.cs
//
// PURPOSE:
// Company → Export your data (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - GET the page; POST start an export; GET download the ready file
// - GET /data-export/{token}: the emailed link of a closed company (owner, 2026-11-26)
//
// IMPORTANT NOTES:
// - The Owner only, with the authenticator asked again to start and to download (the use cases check it)
// - The file is sent with no-store and nosniff, named with the company and the date
// =========================================================
public static class OperationsDataExportEndpoints
{
    private const string Page = "/staff/company/export";

    public static IEndpointRouteBuilder MapOperationsDataExportEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/company/export", async (HttpContext http, string? done, GetOperationsDataExportUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await PageAsync(http, null, done == "asked" ? texts["ui.exports.asked"].Value : null, get, brand, errors));

        staff.MapPost("/company/export", async (HttpContext http, StartOperationsDataExportUseCase start, GetOperationsDataExportUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            StartOperationsDataExportResponse response = await start.ExecuteAsync(OperationsCurrentUser.Context(http), new StartOperationsDataExportRequest(), http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect(Page + "?done=asked")
                : OperationsStaffEndpoints.StepUp(response.Error, Page) ?? await PageAsync(http, response.Error, null, get, brand, errors);
        });

        staff.MapGet("/company/export/{exportId:guid}/download", async (HttpContext http, Guid exportId, DownloadOperationsDataExportUseCase download,
            GetOperationsDataExportUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            DownloadOperationsDataExportResponse response = await download.ExecuteAsync(OperationsCurrentUser.Context(http),
                new DownloadOperationsDataExportRequest { ExportId = exportId }, http.RequestAborted);

            if (!response.Succeeded)
            {
                return OperationsStaffEndpoints.StepUp(response.Error, Page) ?? await PageAsync(http, response.Error, null, get, brand, errors);
            }

            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            string slug = OperationsTenantMiddleware.Host(http)?.CanonicalSlug is { Length: > 0 } name ? name : "company";
            return Results.File(response.Content, "application/zip", slug + "-data-" + response.ReadyUtc.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + ".zip");
        });

        // Owner, 2026-11-26: a closed company's Owner downloads with the emailed link, without signing in (the account is closed).
        endpoints.MapGet("/data-export/{token}", async (HttpContext http, string token, DownloadOperationsDataExportLinkUseCase download, IStringLocalizer<OperationsText> texts) =>
        {
            http.Response.Headers.CacheControl = "private, no-store";
            http.Response.Headers.XContentTypeOptions = "nosniff";
            http.Response.Headers["Referrer-Policy"] = "no-referrer";
            DownloadOperationsDataExportLinkResponse response = await download.ExecuteAsync(OperationsAuthorizationContext.Host,
                new DownloadOperationsDataExportLinkRequest { Token = token }, http.RequestAborted);

            return response.Succeeded
                ? Results.File(response.Content, "application/zip", "data-" + response.ReadyUtc.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + ".zip")
                : Results.Text(texts["ops.exports.link_gone"].Value, "text/plain; charset=utf-8", statusCode: StatusCodes.Status404NotFound);
        }).RequireRateLimiting(OperationsRateLimits.DataExportLink);

        return endpoints;
    }

    private static async Task<IResult> PageAsync(HttpContext http, Error? error, string? info, GetOperationsDataExportUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsDataExportResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsDataExportRequest(), http.RequestAborted);
        return OperationsStaffResults.Page<DataExportPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Succeeded,
            response.Export,
            response.Allowance,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }
}
