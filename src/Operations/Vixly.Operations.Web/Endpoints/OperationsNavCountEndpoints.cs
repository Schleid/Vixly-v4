using Vixly.Operations.Application.UseCases.Staff.GetOperationsMenu;
using Vixly.Operations.Web.Security;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsNavCountEndpoints.cs
//
// PURPOSE:
// The menu's counts for an open page to ask again every 30 seconds, so a new item shows without a click (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Answer the signed-in person's menu counts as JSON, never kept by the browser
//
// IMPORTANT NOTES:
// - The same counts as the menu (GetOperationsMenu): only what the person's rights let them see
// - Signed-in staff only; the device and company checks apply as for every staff page
// =========================================================
public static class OperationsNavCountEndpoints
{
    public static IEndpointRouteBuilder MapOperationsNavCountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        endpoints.MapGet("/staff/nav/counts", async (HttpContext http, OperationsAllowed allowed) =>
        {
            GetOperationsMenuResponse menu = await allowed.GetAsync();
            http.Response.Headers.CacheControl = "no-store";
            return Results.Json(menu.Counts);
        }).RequireAuthorization();

        return endpoints;
    }
}
