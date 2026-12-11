using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Settings;
using Vixly.Operations.Web.Hosting.Training;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsTrainingEndpoints.cs
//
// PURPOSE:
// Settings → Training data (owner, 2026-11-06): the page, the load and the reset.
//
// RESPONSIBILITIES:
// - GET /staff/settings/training-data; POST .../load and .../reset; GET .../progress (owner, 2026-12-10: the progress bar, as JSON)
//
// IMPORTANT NOTES:
// - Mapped everywhere (help knows the address), but only a staging site has the desk: anywhere else, and for a company not tagged `training`, "not found"
// - The company's administrators only (OperationsTrainingDesk checks); static forms with antiforgery and the form guard (ADR-0019)
// =========================================================
public static class OperationsTrainingEndpoints
{
    private const string Path = "/staff/settings/training-data";

    public static IEndpointRouteBuilder MapOperationsTrainingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/settings/training-data", async (HttpContext http, string? done, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            Desk(http) is { } desk ? await PageAsync(http, null, done == "1" ? texts["ui.training.started"].Value : null, desk, brand, errors) : Results.NotFound());

        // Owner, 2026-12-10: the progress bar asks every 2 seconds; only those who may open the page get an answer.
        staff.MapGet("/settings/training-data/progress", async (HttpContext http, IStringLocalizer<OperationsText> texts) =>
        {
            if (Desk(http) is not { } desk)
            {
                return Results.NotFound();
            }

            Vixly.Operations.Application.Security.OperationsAuthorizationContext context = OperationsCurrentUser.Context(http);

            if ((await desk.OpenAsync(context, http.RequestAborted)).Refused is not null || context.TenantId is not { } tenantId || desk.Last(tenantId) is not { } run)
            {
                return Results.NotFound();
            }

            http.Response.Headers.CacheControl = "no-store";
            return Results.Json(new
            {
                running = run.Running,
                percent = (int)Math.Floor(run.Done * 100),
                label = TrainingProgressText.Label(texts, run),
                left = TrainingProgressText.Left(texts, run.Left(DateTimeOffset.UtcNow))
            });
        });

        staff.MapPost("/settings/training-data/load", async (HttpContext http, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
            Desk(http) is { } desk ? await StartAsync(http, false, null, desk, brand, errors) : Results.NotFound());

        staff.MapPost("/settings/training-data/reset", async (HttpContext http, [FromForm] string? slug, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
            Desk(http) is { } desk ? await StartAsync(http, true, slug, desk, brand, errors) : Results.NotFound());

        return endpoints;
    }

    // Only a staging site registers the desk (OperationsTrainingRegistration).
    private static OperationsTrainingDesk? Desk(HttpContext http) => http.RequestServices.GetService<OperationsTrainingDesk>();

    private static async Task<IResult> StartAsync(HttpContext http, bool reset, string? slug, OperationsTrainingDesk desk, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        Error? refused = await desk.StartAsync(OperationsCurrentUser.Context(http), reset, slug, http.RequestAborted, "https://" + http.Request.Host.Value);
        return refused is null ? Results.Redirect(Path + "?done=1")
            : refused == OperationsTrainingErrors.Closed ? Results.NotFound()
            : await PageAsync(http, refused, null, desk, brand, errors);
    }

    private static async Task<IResult> PageAsync(HttpContext http, Error? error, string? info, OperationsTrainingDesk desk, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        Vixly.Operations.Application.Security.OperationsAuthorizationContext context = OperationsCurrentUser.Context(http);
        (Error? refused, string slug, bool empty) = await desk.OpenAsync(context, http.RequestAborted);

        if (refused == OperationsTrainingErrors.Closed)
        {
            return Results.NotFound();
        }

        OperationsTrainingRun? run = context.TenantId is { } tenantId ? desk.Last(tenantId) : null;
        return OperationsStaffResults.Page<TrainingDataPage>(http, new
        {
            Missing = refused is null && run is not { Running: true } ? await desk.MissingAsync(context.RequiredTenantId, http.RequestAborted) : (IReadOnlyList<string>)Array.Empty<string>(),
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            Run = refused is null ? run : null,
            Logins = refused is null && run is { Running: false } ? run.TakeLogins(context.UserId ?? Guid.Empty) : (IReadOnlyList<OperationsTrainingLogin>)Array.Empty<OperationsTrainingLogin>(),
            Empty = refused is null && empty,
            Slug = slug,
            Error = errors.Describe(error ?? refused),
            Info = info
        });
    }
}
