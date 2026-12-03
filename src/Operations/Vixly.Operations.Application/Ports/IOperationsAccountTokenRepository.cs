using Vixly.Operations.Domain.Identity;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsAccountTokenRepository.cs
//
// PURPOSE:
// Emailed account links of the current tenant.
//
// RESPONSIBILITIES:
// - Add and find by token hash
// - List a person's unused links of one kind (to revoke them) and count the links sent lately (owner, 2026-11-05)
//
// IMPORTANT NOTES:
// - Tenant-filtered (D-F1)
// =========================================================
public interface IOperationsAccountTokenRepository
{
    void Add(OperationsAccountToken token);

    Task<OperationsAccountToken?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    Task<IReadOnlyList<OperationsAccountToken>> ListUnusedAsync(Guid userId, OperationsAccountTokenPurpose purpose, CancellationToken cancellationToken);

    Task<int> CountSinceAsync(Guid userId, OperationsAccountTokenPurpose purpose, DateTimeOffset sinceUtc, CancellationToken cancellationToken);
}
