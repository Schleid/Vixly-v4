using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;

namespace Vixly.Platform.Application.UseCases.Legal.GetPublicLegalVersions;

// =========================================================
// FILE: GetPublicLegalVersionsUseCase.cs
//
// PURPOSE:
// Lists the published and earlier versions of the Terms for the public legal page (owner, 2026-12-03, audit A1).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Public: no permission; drafts are never listed
// =========================================================
public sealed class GetPublicLegalVersionsUseCase
{
    private readonly IPlatformComplianceQueries _queries;

    public GetPublicLegalVersionsUseCase(IPlatformComplianceQueries queries)
    {
        _queries = queries ?? throw new ArgumentNullException(nameof(queries));
    }

    public async Task<GetPublicLegalVersionsResponse> ExecuteAsync(
        PlatformAnonymousAuthorizationContext context,
        GetPublicLegalVersionsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        IReadOnlyList<PlatformLegalVersionItem> versions = await _queries.ListTermsVersionsAsync(cancellationToken);
        return GetPublicLegalVersionsResponse.Success(versions.Take(Math.Clamp(request.Take, 1, 200)).ToArray());
    }
}
