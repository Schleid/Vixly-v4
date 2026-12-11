using System.Globalization;
using Microsoft.Extensions.Localization;
using Vixly.Platform.Application.Usage;
using Vixly.Platform.Application.UseCases.Usage.ExportPlatformUsage;
using Vixly.Platform.Resources;
using Vixly.Platform.Web.Features;
using Vixly.Platform.Web.Security;

namespace Vixly.Platform.Web.Endpoints;

// =========================================================
// FILE: PlatformUsageEndpoints.cs
//
// PURPOSE:
// The Usage page's CSV export (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Export the overall figures and one line per company for the page's range and filters
//
// IMPORTANT NOTES:
// - Signed-in staff with platform.usage.view only (the use case checks it); every export is audited
// - Sent as a download, never rendered inline
// =========================================================
public static class PlatformUsageEndpoints
{
    public static IEndpointRouteBuilder MapPlatformUsageEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        endpoints.MapGet("/usage.csv", async (
            string? from,
            string? to,
            bool? trial,
            bool? soon,
            Guid? plan,
            string? status,
            string? country,
            string? q,
            HttpContext http,
            ExportPlatformUsageUseCase export,
            IStringLocalizer<PlatformText> text,
            CancellationToken cancellationToken) =>
        {
            try
            {
                ExportPlatformUsageResponse response = await export.ExecuteAsync(
                    PlatformCurrentUser.FromPrincipal(http.User),
                    new ExportPlatformUsageRequest
                    {
                        From = Day(from),
                        To = Day(to),
                        TrialOnly = trial ?? false,
                        TrialEndingSoon = soon ?? false,
                        PlatformPlanId = plan,
                        Status = status,
                        Country = country,
                        Search = q,
                        Language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
                    },
                    cancellationToken);

                if (!response.Succeeded)
                {
                    return Results.BadRequest();
                }

                http.Response.Headers.CacheControl = "no-store, private";
                http.Response.Headers.XContentTypeOptions = "nosniff";
                byte[] csv = PlatformUsageCsv.Write(response.Filter!, response.Today, response.Rows, response.Totals!,
                    PlatformUsageCsv.Columns.Select(key => text["ui.usage.csv." + key].Value).ToList(),
                    text["ui.usage.all_companies"].Value,
                    status => status is { } value ? text[SubscriptionDisplay.StatusKey(value)].Value : string.Empty);
                string name = "usage-" + response.Filter!.From.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "-" + response.Filter.To.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv";
                return Results.File(csv, "text/csv; charset=utf-8", name);
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Forbid();
            }
            catch (InvalidOperationException)
            {
                return Results.Unauthorized();
            }
        }).RequireAuthorization();

        return endpoints;
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day) ? day : null;
}
