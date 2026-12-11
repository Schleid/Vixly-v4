using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Legal.ListPlatformTermsAcceptances;

// =========================================================
// FILE: ListPlatformTermsAcceptancesUseCase.cs
//
// PURPOSE:
// Pages every company's acceptances of Vixly's Terms, with the companies Missing one (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only; the Missing list is the alert for a sign-up whose acceptance was not recorded (audit A2.1)
// =========================================================
public sealed class ListPlatformTermsAcceptancesUseCase
{
    private const int MissingShown = 50;

    private readonly PlatformLegalAdministration _legal;

    private readonly IPlatformComplianceQueries _queries;

    public ListPlatformTermsAcceptancesUseCase(PlatformLegalAdministration legal, IPlatformComplianceQueries queries)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
        _queries = queries ?? throw new ArgumentNullException(nameof(queries));
    }

    public async Task<ListPlatformTermsAcceptancesResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        ListPlatformTermsAcceptancesRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _legal.AuthorizeAsync(context, PlatformPermissions.LegalView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return ListPlatformTermsAcceptancesResponse.Failure(refused);
        }

        PlatformAcceptanceFilter filter = PlatformAcceptanceFilters.From(request.Version, request.Source, request.Search);

        return ListPlatformTermsAcceptancesResponse.Success(
            await _queries.ListAcceptancesAsync(filter, PagedRequest.Create(request.Page, request.PageSize), cancellationToken),
            await _queries.ListMissingAsync(MissingShown, cancellationToken),
            await _queries.ListAcceptedVersionsAsync(cancellationToken));
    }
}
