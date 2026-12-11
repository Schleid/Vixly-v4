using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;

namespace Vixly.Platform.Application.UseCases.Legal.GetPlatformEmailCatalogue;

// =========================================================
// FILE: GetPlatformEmailCatalogueUseCase.cs
//
// PURPOSE:
// Lists every email and text message Vixly sends, with its wording and review state (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only: the wording lives in the resource files and changes with a release
// =========================================================
public sealed class GetPlatformEmailCatalogueUseCase
{
    private readonly PlatformLegalAdministration _legal;

    private readonly IPlatformComplianceQueries _queries;

    private readonly IPlatformEmailCatalogue _catalogue;

    public GetPlatformEmailCatalogueUseCase(PlatformLegalAdministration legal, IPlatformComplianceQueries queries, IPlatformEmailCatalogue catalogue)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
        _queries = queries ?? throw new ArgumentNullException(nameof(queries));
        _catalogue = catalogue ?? throw new ArgumentNullException(nameof(catalogue));
    }

    public async Task<GetPlatformEmailCatalogueResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        GetPlatformEmailCatalogueRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _legal.AuthorizeAsync(context, PlatformPermissions.ComplianceView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return GetPlatformEmailCatalogueResponse.Failure(refused);
        }

        Dictionary<(string, string), PlatformEmailReviewItem> reviews = (await _queries.LatestReviewsAsync(cancellationToken))
            .ToDictionary(review => (review.App, review.EmailKey));
        string? search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim();
        string? app = string.IsNullOrWhiteSpace(request.App) ? null : request.App.Trim();

        List<PlatformEmailCatalogueRow> rows = _catalogue.List()
            .Where(email => app is null || email.App == app)
            .Where(email => search is null || email.Key.Contains(search, StringComparison.OrdinalIgnoreCase)
                || email.Parts.Any(part => part.English.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .Select(email => new PlatformEmailCatalogueRow(email, reviews.GetValueOrDefault((email.App, email.Key))))
            .Where(row => request.State switch
            {
                "not_reviewed" => row.Review is null,
                "reviewed" => row.Review is not null && !row.ChangedSinceReview,
                "changed" => row.ChangedSinceReview,
                _ => true
            })
            .ToList();

        return GetPlatformEmailCatalogueResponse.Success(rows, await _legal.HoldsAsync(context, PlatformPermissions.ComplianceManage, cancellationToken));
    }
}
