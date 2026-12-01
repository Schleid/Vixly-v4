using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.CompanyData;

namespace Vixly.Platform.Application.Tests.Fakes;

// =========================================================
// FILE: FakeCompanyData.cs
//
// PURPOSE:
// The company data settings row and what companies owe, in memory (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Hold the settings row and a debt per company
//
// IMPORTANT NOTES:
// - Test double
// =========================================================
public sealed class FakeCompanyData : IPlatformCompanyDataSettingsRepository, IPlatformTenantDebtQueries
{
    public PlatformCompanyDataSettings? Settings { get; private set; }

    public Dictionary<Guid, PlatformTenantDebt> Debts { get; } = new();

    public Task<PlatformCompanyDataSettings?> FindAsync(CancellationToken cancellationToken) => Task.FromResult(Settings);

    public void Add(PlatformCompanyDataSettings settings) => Settings = settings;

    public Task<PlatformTenantDebt> ForTenantAsync(Guid platformTenantId, DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        Task.FromResult(Debts.TryGetValue(platformTenantId, out PlatformTenantDebt? debt) ? debt : new PlatformTenantDebt([], [], null));
}
