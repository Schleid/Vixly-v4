using Microsoft.Extensions.Caching.Memory;
using Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsStaffDocument;
using Vixly.Operations.Application.Tenancy;
using Vixly.Operations.Web.Tenancy;

namespace Vixly.Operations.Web.Security;

// =========================================================
// FILE: OperationsStaffDocumentGate.cs
//
// PURPOSE:
// Sends a signed-in staff member to the staff notice or partner agreement they must read or accept before going further (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - On a staff page, ask once whether something is due; when it is, send the person to /staff/notice
// - Remember "nothing due" for two minutes per person, so pages stay fast
//
// IMPORTANT NOTES:
// - Pages only (GET asking for HTML): a form or a background call is never redirected
// - Sign-in, sign-out, the notice page itself and the second-factor pages stay open
// - The cache is cleared for the person when they accept (OperationsStaffDocumentEndpoints)
// =========================================================
public sealed class OperationsStaffDocumentGate
{
    public static readonly TimeSpan NothingDueFor = TimeSpan.FromMinutes(2);

    private static readonly string[] OpenPaths = { "/staff/notice", "/staff/sign-in", "/staff/sign-out", "/staff/forgot-password", "/staff/reset-password", "/staff/confirm", "/staff/limited" };

    private readonly RequestDelegate _next;

    public OperationsStaffDocumentGate(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    public static string CacheKey(Guid tenantId, string userId) => "ops.staff_document:" + tenantId.ToString("N") + ":" + userId;

    public async Task InvokeAsync(HttpContext http, IMemoryCache cache)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(cache);

        PathString path = http.Request.Path;

        if (HttpMethods.IsGet(http.Request.Method)
            && path.StartsWithSegments("/staff")
            && !OpenPaths.Any(open => path.StartsWithSegments(open))
            && http.User.Identity?.IsAuthenticated == true
            && http.Request.Headers.Accept.ToString().Contains("text/html", StringComparison.OrdinalIgnoreCase)
            && OperationsTenantMiddleware.Host(http) is { State: OperationsTenantState.Live, TenantId: Guid tenantId }
            && http.User.FindFirst(OperationsClaimTypes.UserId)?.Value is { Length: > 0 } userId
            && !cache.TryGetValue(CacheKey(tenantId, userId), out _))
        {
            GetMyOperationsStaffDocumentResponse due = await http.RequestServices.GetRequiredService<GetMyOperationsStaffDocumentUseCase>()
                .ExecuteAsync(OperationsCurrentUser.Context(http), new GetMyOperationsStaffDocumentRequest(), http.RequestAborted);

            if (due is { Succeeded: true, Document: not null })
            {
                http.Response.Redirect("/staff/notice?returnUrl=" + Uri.EscapeDataString(path.Value + http.Request.QueryString.Value), false, false);
                http.Response.StatusCode = StatusCodes.Status303SeeOther;
                return;
            }

            cache.Set(CacheKey(tenantId, userId), true, NothingDueFor);
        }

        await _next(http);
    }
}
