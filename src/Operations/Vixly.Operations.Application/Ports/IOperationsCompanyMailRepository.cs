using Vixly.Operations.Domain.Mail;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCompanyMailRepository.cs
//
// PURPOSE:
// The company's own mail server settings and the emails held for it (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Read and add the settings; add, count and list held and dropped emails; list the companies the worker must visit
//
// IMPORTANT NOTES:
// - Tenant-scoped, except ListTenantsToRunAsync (system scope, for the worker)
// =========================================================
public interface IOperationsCompanyMailRepository
{
    Task<OperationsCompanyMail?> GetAsync(CancellationToken cancellationToken);

    void Add(OperationsCompanyMail mail);

    void AddHeld(OperationsHeldEmail held);

    Task<int> CountHeldAsync(CancellationToken cancellationToken);

    // Held, oldest first, tracked.
    Task<IReadOnlyList<OperationsHeldEmail>> ListHeldAsync(int take, CancellationToken cancellationToken);

    // The last dropped ones, newest first.
    Task<IReadOnlyList<OperationsHeldEmail>> ListDroppedAsync(int take, CancellationToken cancellationToken);

    // Companies whose server failed and is due another try or alert, and companies with emails held while their server is no longer used.
    Task<IReadOnlyList<Guid>> ListTenantsToRunAsync(DateTimeOffset utcNow, CancellationToken cancellationToken);
}
