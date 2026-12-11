using System.Globalization;
using Microsoft.Extensions.Localization;
using Vixly.Platform.Application.Legal;
using Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceFile;
using Vixly.Platform.Application.UseCases.Legal.ExportPlatformTermsAcceptances;
using Vixly.Platform.Application.UseCases.Legal.GetPlatformLegalFile;
using Vixly.Platform.Domain.Legal;
using Vixly.Platform.Resources;
using Vixly.Platform.Web.Security;

namespace Vixly.Platform.Web.Endpoints;

// =========================================================
// FILE: PlatformLegalEndpoints.cs
//
// PURPOSE:
// Staff download of a legal document file (Slice 8).
//
// RESPONSIBILITIES:
// - Serve the PDF of one document version in one language to staff with legal view
// - Export every company's Terms acceptances as CSV (owner, 2026-12-03)
// - Download a file kept in a data request or incident record (owner, 2026-12-03)
//
// IMPORTANT NOTES:
// - Signed-in staff only; drafts included (for review before publishing)
// - Sent as a download, never rendered inline
// =========================================================
public static class PlatformLegalEndpoints
{
    public static IEndpointRouteBuilder MapPlatformLegalEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        endpoints.MapGet("/legal/files/{documentId:guid}/{language}", async (
            Guid documentId,
            string language,
            HttpContext http,
            GetPlatformLegalFileUseCase files,
            CancellationToken cancellationToken) =>
        {
            try
            {
                GetPlatformLegalFileResponse response = await files.ExecuteAsync(
                    PlatformCurrentUser.FromPrincipal(http.User),
                    new GetPlatformLegalFileRequest { DocumentId = documentId, Language = language },
                    cancellationToken);

                if (!response.Succeeded)
                {
                    return Results.NotFound();
                }

                http.Response.Headers.CacheControl = "no-store, private";
                http.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(response.File!.Content, "application/pdf", $"{response.File.Kind}-{response.File.Version}-{response.File.Language}.pdf");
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

        // Owner, 2026-12-03: a file kept in a data request or incident record, as a download.
        endpoints.MapGet("/legal/files/compliance/{entryId:guid}", async (
            Guid entryId,
            HttpContext http,
            GetPlatformComplianceFileUseCase files,
            CancellationToken cancellationToken) =>
        {
            try
            {
                GetPlatformComplianceFileResponse response = await files.ExecuteAsync(PlatformCurrentUser.FromPrincipal(http.User), new GetPlatformComplianceFileRequest { EntryId = entryId },
                    cancellationToken);

                if (!response.Succeeded)
                {
                    return Results.NotFound();
                }

                http.Response.Headers.CacheControl = "no-store, private";
                http.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(response.File!.Content, response.File.ContentType, response.File.Name);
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

        // Owner, 2026-12-03: every company's Terms acceptances as a CSV file, with the same filters as the list.
        endpoints.MapGet("/legal/acceptances.csv", async (
            string? version,
            string? source,
            string? search,
            HttpContext http,
            ExportPlatformTermsAcceptancesUseCase export,
            IStringLocalizer<PlatformText> text,
            CancellationToken cancellationToken) =>
        {
            try
            {
                ExportPlatformTermsAcceptancesResponse response = await export.ExecuteAsync(
                    PlatformCurrentUser.FromPrincipal(http.User),
                    new ExportPlatformTermsAcceptancesRequest
                    {
                        Version = version,
                        Source = Enum.TryParse(source, true, out PlatformTermsAcceptanceSource parsed) && Enum.IsDefined(parsed) ? parsed : null,
                        Search = search
                    },
                    cancellationToken);

                if (!response.Succeeded)
                {
                    return Results.NotFound();
                }

                http.Response.Headers.CacheControl = "no-store, private";
                http.Response.Headers.XContentTypeOptions = "nosniff";
                byte[] csv = PlatformAcceptanceCsv.Write(response.Rows, PlatformAcceptanceCsv.Columns.Select(key => text["ui.acceptances.column." + key].Value).ToList(),
                    item => text[Vixly.Platform.Web.Features.Legal.LegalDisplay.SourceKey(item)].Value, text["ui.common.yes"].Value);
                return Results.File(csv, "text/csv; charset=utf-8", "terms-acceptances-" + DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv");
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
}
