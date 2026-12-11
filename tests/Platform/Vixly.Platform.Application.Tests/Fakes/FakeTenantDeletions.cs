using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Tests.Fakes;

// =========================================================
// FILE: FakeTenantDeletions.cs
//
// PURPOSE:
// The deletions of closed companies’ data and the emails about them, in memory (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Hold deletions over the tenants of a FakeTenantStore
// - Record each email
//
// IMPORTANT NOTES:
// - Test double; SubscriptionEnded lists the open companies whose subscription ended, with the day
// =========================================================
internal sealed class FakeTenantDeletions : IPlatformTenantDeletionRepository, IPlatformCompanyDataMailer, IPlatformTenantDataCleaner
{
    private readonly FakeTenantStore _tenants;

    public FakeTenantDeletions(FakeTenantStore tenants)
    {
        _tenants = tenants;
    }

    public List<PlatformTenantDeletion> Deletions { get; } = new();

    public Dictionary<Guid, DateTimeOffset> SubscriptionEnded { get; } = new();

    public List<(string To, PlatformCompanyDataMail Mail)> Mail { get; } = new();

    public void Add(PlatformTenantDeletion deletion) => Deletions.Add(deletion);

    public Task<PlatformTenantDeletion?> GetAsync(Guid deletionId, CancellationToken cancellationToken) => Task.FromResult(Deletions.FirstOrDefault(item => item.Id == deletionId));

    public Task<PlatformTenantDeletion?> GetOpenAsync(Guid platformTenantId, CancellationToken cancellationToken) =>
        Task.FromResult(Deletions.FirstOrDefault(item => item.PlatformTenantId == platformTenantId && item.IsOpen));

    public Task<IReadOnlyList<PlatformTenantDeletion>> ListAsync(Guid platformTenantId, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlatformTenantDeletion>>(Deletions.Where(item => item.PlatformTenantId == platformTenantId).Reverse().Take(take).ToList());

    public Task<IReadOnlyList<Guid>> ListOpenIdsAsync(int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(Deletions.Where(item => item.IsOpen).Select(item => item.Id).Take(take).ToList());

    public Task<IReadOnlyList<Guid>> ListDeletedNotClearedIdsAsync(int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(Deletions.Where(item => item.Status == PlatformTenantDeletionStatus.Deleted && item.CleanedUtc is null).Select(item => item.Id).Take(take).ToList());

    public Task<int> CleanAsync(Guid platformTenantId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        Cleaned.Add(platformTenantId);
        return Task.FromResult(3);
    }

    public List<Guid> Cleaned { get; } = new();

    public Task<IReadOnlyList<Guid>> ListClosedWithoutDeletionAsync(int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(_tenants.Tenants
            .Where(tenant => tenant.Status is PlatformTenantStatus.Deactivated or PlatformTenantStatus.Banned
                && !Deletions.Any(item => item.PlatformTenantId == tenant.Id && item.Status != PlatformTenantDeletionStatus.Cancelled))
            .Select(tenant => tenant.Id).Take(take).ToList());

    public Task<IReadOnlyList<Guid>> ListSubscriptionEndedAsync(DateTimeOffset cutoffUtc, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(SubscriptionEnded.Where(item => item.Value <= cutoffUtc
            && _tenants.Tenants.Any(tenant => tenant.Id == item.Key && tenant.Status == PlatformTenantStatus.Active)).Select(item => item.Key).Take(take).ToList());

    public Task SendAsync(PlatformTenant tenant, PlatformTenantContact recipient, PlatformCompanyDataMail mail, CancellationToken cancellationToken)
    {
        Mail.Add((recipient.Email.Value, mail));
        return Task.CompletedTask;
    }
}
