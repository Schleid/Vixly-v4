using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Legal;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.Tests.Fakes;

// =========================================================
// FILE: FakeComplianceStore.cs
//
// PURPOSE:
// In-memory legal workspace for use case tests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold a small email catalogue, the reviews added, and canned acceptances and missing companies
//
// IMPORTANT NOTES:
// - Test-only; the SQL queries are proven in the infrastructure tests
// =========================================================
internal sealed class FakeComplianceStore : IPlatformComplianceQueries, IPlatformEmailReviewRepository, IPlatformEmailCatalogue
{
    public List<PlatformEmailEntry> Emails { get; } = new();

    public List<PlatformEmailReview> Reviews { get; } = new();

    public List<PlatformMissingAcceptanceItem> MissingItems { get; } = new();

    public List<PlatformAcceptanceRow> Rows { get; } = new();

    public IReadOnlyList<PlatformEmailEntry> List() => Emails;

    public PlatformEmailEntry? Find(string? app, string? key) => Emails.FirstOrDefault(email => email.App == app && email.Key == key);

    public void Add(PlatformEmailReview review) => Reviews.Add(review);

    public Task<PagedResult<PlatformAcceptanceRow>> ListAcceptancesAsync(PlatformAcceptanceFilter filter, PagedRequest page, CancellationToken cancellationToken)
    {
        List<PlatformAcceptanceRow> rows = Filter(filter).ToList();
        return Task.FromResult(new PagedResult<PlatformAcceptanceRow>(rows.Skip(page.Skip).Take(page.PageSize).ToArray(), page, rows.Count));
    }

    public Task<IReadOnlyList<PlatformAcceptanceRow>> ExportAcceptancesAsync(PlatformAcceptanceFilter filter, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformAcceptanceRow>>(Filter(filter).Take(take).ToArray());

    public Task<IReadOnlyList<string>> ListAcceptedVersionsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<string>>(Rows.Select(row => row.Version).Distinct().ToArray());

    public Task<IReadOnlyList<PlatformMissingAcceptanceItem>> ListMissingAsync(int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformMissingAcceptanceItem>>(MissingItems.Take(take).ToArray());

    public Task<int> CountMissingAsync(CancellationToken cancellationToken) => Task.FromResult(MissingItems.Count);

    public Task<IReadOnlyList<PlatformEmailReviewItem>> LatestReviewsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformEmailReviewItem>>(Reviews.GroupBy(review => (review.App, review.EmailKey))
            .Select(group => group.OrderBy(review => review.CreatedUtc).Last())
            .Select(review => new PlatformEmailReviewItem(review.App, review.EmailKey, review.Fingerprint, review.CreatedUtc, "Legal", review.Note)).ToArray());

    public Task<IReadOnlyList<PlatformLegalVersionItem>> ListTermsVersionsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformLegalVersionItem>>(Array.Empty<PlatformLegalVersionItem>());

    private IEnumerable<PlatformAcceptanceRow> Filter(PlatformAcceptanceFilter filter) => Rows
        .Where(row => filter.Version is null || row.Version == filter.Version)
        .Where(row => filter.Source is null || row.Source == filter.Source)
        .Where(row => filter.Search is null || row.TenantName.Contains(filter.Search, StringComparison.OrdinalIgnoreCase) || row.TenantCode.Contains(filter.Search, StringComparison.OrdinalIgnoreCase));
}
