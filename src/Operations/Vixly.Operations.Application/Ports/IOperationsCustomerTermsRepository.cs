using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCustomerTermsRepository.cs
//
// PURPOSE:
// The company's terms and privacy notice for its customers, and their acceptances (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Read and add versions and acceptances
//
// IMPORTANT NOTES:
// - Tracked unless said; the caller saves through the unit of work
// =========================================================
public interface IOperationsCustomerTermsRepository
{
    void Add(OperationsCustomerTermsDocument document);

    void Remove(OperationsCustomerTermsDocument document);

    void Add(OperationsCustomerTermsAcceptance acceptance);

    // Read only, newest first.
    Task<IReadOnlyList<OperationsCustomerTermsDocument>> ListAsync(CancellationToken cancellationToken);

    Task<OperationsCustomerTermsDocument?> GetAsync(Guid documentId, CancellationToken cancellationToken);

    // Read only: the published version in effect now, or null.
    Task<OperationsCustomerTermsDocument?> CurrentAsync(OperationsCustomerTermsKind kind, DateTimeOffset utcNow, CancellationToken cancellationToken);

    // Read only: acceptances per version.
    Task<IReadOnlyDictionary<Guid, int>> CountAcceptancesAsync(CancellationToken cancellationToken);

    Task<bool> HasAcceptedAsync(Guid customerId, Guid documentId, CancellationToken cancellationToken);

    // Owner, 2026-11-26: the Acceptances tab, read only, newest first, with the customer's name and number; Total counts every match.
    Task<(IReadOnlyList<Vixly.Operations.Application.CustomerTerms.OperationsCustomerTermsAcceptanceLine> Items, int Total)> ListAcceptancesAsync(
        Vixly.Operations.Application.CustomerTerms.OperationsCustomerTermsAcceptanceFilter filter, int skip, int take, CancellationToken cancellationToken);

    // Read only.
    Task<OperationsCustomerTermsAcceptance?> GetAcceptanceAsync(Guid acceptanceId, CancellationToken cancellationToken);

    // Read only, newest first.
    Task<IReadOnlyList<OperationsCustomerTermsAcceptance>> ListForCustomerAsync(Guid customerId, CancellationToken cancellationToken);

    // Active customers: those asked when new terms take effect.
    Task<int> CountActiveCustomersAsync(CancellationToken cancellationToken);

    // Tracked: published versions in effect whose customers are still to be emailed.
    Task<IReadOnlyList<OperationsCustomerTermsDocument>> ListEmailDueAsync(DateTimeOffset utcNow, CancellationToken cancellationToken);

    // Read only, in id order, after the given customer.
    Task<IReadOnlyList<Guid>> ListActiveCustomerIdsAsync(Guid? after, int take, CancellationToken cancellationToken);

    // System scope: the companies with customers still to email.
    Task<IReadOnlyList<Guid>> ListTenantsWithEmailDueAsync(DateTimeOffset utcNow, CancellationToken cancellationToken);
}
