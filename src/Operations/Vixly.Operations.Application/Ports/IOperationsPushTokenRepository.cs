using Vixly.Operations.Domain.Notifications;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsPushTokenRepository.cs
//
// PURPOSE:
// Loads and stores the staff phones that receive push notifications (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - The tokens of a person; one token; add or remove one
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure; the tenant filter applies; tracked
// =========================================================
public interface IOperationsPushTokenRepository
{
    Task<IReadOnlyList<OperationsPushToken>> ListForUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<OperationsPushToken?> FindAsync(string token, CancellationToken cancellationToken);

    void Add(OperationsPushToken token);

    void Remove(OperationsPushToken token);
}
