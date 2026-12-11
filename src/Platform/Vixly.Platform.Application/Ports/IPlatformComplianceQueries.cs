using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformComplianceQueries.cs
//
// PURPOSE:
// Read side of the legal and compliance workspace (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Page and export every company's Terms acceptances
// - List companies active with no acceptance on record (Missing)
// - Read the latest review of each email, and the Terms versions for the public page
//
// IMPORTANT NOTES:
// - Read only; no tracking
// =========================================================
public interface IPlatformComplianceQueries
{
    Task<PagedResult<PlatformAcceptanceRow>> ListAcceptancesAsync(PlatformAcceptanceFilter filter, PagedRequest page, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlatformAcceptanceRow>> ExportAcceptancesAsync(PlatformAcceptanceFilter filter, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> ListAcceptedVersionsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PlatformMissingAcceptanceItem>> ListMissingAsync(int take, CancellationToken cancellationToken);

    Task<int> CountMissingAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PlatformEmailReviewItem>> LatestReviewsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PlatformLegalVersionItem>> ListTermsVersionsAsync(CancellationToken cancellationToken);
}
