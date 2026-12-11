using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsStaffDocument;
using Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsStaffDocument;
using Vixly.Operations.Application.UseCases.CustomerTerms.ListOperationsStaffDocumentAcceptances;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Web.Components.Legal;
using Vixly.Operations.Web.Hosting;
using Vixly.Operations.Web.Security;
using Vixly.Operations.Web.Tenancy;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsStaffDocumentEndpoints.cs
//
// PURPOSE:
// The staff notice and partner agreement pages (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - GET /staff/notice: what the person must read or accept now; POST /staff/notice/accept records it
// - GET /staff/legal/staff-documents: who read or accepted each version, and who has not yet
//
// IMPORTANT NOTES:
// - The use cases check who may see what; the gate (OperationsStaffDocumentGate) sends people here
// - The way back is a staff page only
// =========================================================
public static class OperationsStaffDocumentEndpoints
{
    public static IEndpointRouteBuilder MapOperationsStaffDocumentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        endpoints.MapGet("/staff/notice", async (HttpContext http, string? returnUrl, GetMyOperationsStaffDocumentUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
            await NoticeAsync(http, returnUrl, null, get, brand, errors)).RequireAuthorization();

        endpoints.MapPost("/staff/notice/accept", async (HttpContext http, [FromForm] Guid documentId, [FromForm] string? language, [FromForm] string? returnUrl,
            AcceptMyOperationsStaffDocumentUseCase accept, GetMyOperationsStaffDocumentUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors, IMemoryCache cache) =>
        {
            AcceptMyOperationsStaffDocumentResponse response = await accept.ExecuteAsync(OperationsCurrentUser.Context(http), new AcceptMyOperationsStaffDocumentRequest
            {
                DocumentId = documentId,
                Language = language,
                ClientIp = http.Connection.RemoteIpAddress?.ToString(),
                UserAgent = http.Request.Headers.UserAgent.ToString()
            }, http.RequestAborted);

            if (!response.Succeeded)
            {
                return await NoticeAsync(http, returnUrl, response.Error, get, brand, errors);
            }

            if (OperationsTenantMiddleware.Host(http)?.TenantId is Guid tenantId && http.User.FindFirst(OperationsClaimTypes.UserId)?.Value is { Length: > 0 } userId)
            {
                cache.Remove(OperationsStaffDocumentGate.CacheKey(tenantId, userId));
            }

            // Another document may be due (the agreement, then the notice): the page asks again.
            return Results.Redirect("/staff/notice?returnUrl=" + Uri.EscapeDataString(Back(returnUrl)));
        }).RequireAuthorization();

        endpoints.MapGet("/staff/legal/staff-documents", async (HttpContext http, Guid? version, ListOperationsStaffDocumentAcceptancesUseCase list, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            ListOperationsStaffDocumentAcceptancesResponse response = await list.ExecuteAsync(OperationsCurrentUser.Context(http),
                new ListOperationsStaffDocumentAcceptancesRequest { DocumentId = version }, http.RequestAborted);
            return OperationsStaffResults.Page<StaffDocumentsPage>(http, new
            {
                Company = await OperationsStaffResults.CompanyAsync(http, brand),
                response.Succeeded,
                response.Versions,
                response.Selected,
                response.Accepted,
                response.Waiting,
                TimeZone = OperationsTenantMiddleware.Host(http)?.TimeZone,
                Error = errors.Describe(response.Error)
            });
        }).RequireAuthorization();

        return endpoints;
    }

    private static async Task<IResult> NoticeAsync(HttpContext http, string? returnUrl, Vixly.Shared.Kernel.Errors.Error? error, GetMyOperationsStaffDocumentUseCase get,
        GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        GetMyOperationsStaffDocumentResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http),
            new GetMyOperationsStaffDocumentRequest { Language = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName }, http.RequestAborted);

        // Nothing (left) to read: back where the person was going.
        if (response.Succeeded && response.Document is null && error is null)
        {
            return Results.Redirect(Back(returnUrl));
        }

        return OperationsStaffResults.Page<StaffNoticePage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Document,
            response.Language,
            ReturnUrl = Back(returnUrl),
            Error = errors.Describe(error ?? response.Error)
        });
    }

    // Only a staff page of this site; anything else goes to the workspace home.
    private static string Back(string? returnUrl) =>
        returnUrl is { Length: > 0 } url && url.StartsWith("/staff", StringComparison.Ordinal) && !url.StartsWith("/staff/notice", StringComparison.Ordinal) && !url.Contains("//", StringComparison.Ordinal)
            && !url.Contains('\\')
            ? url
            : "/staff";
}
