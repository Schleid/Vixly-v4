using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsStaffDocumentStore.cs
//
// PURPOSE:
// Records and reads who read the staff notice and who accepted the partner agreement (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Add an acceptance; tell whether a person accepted a version
// - List a version's acceptances and the people still expected to read or accept it
//
// IMPORTANT NOTES:
// - Scoped to the company in the request (query filter)
// =========================================================
public interface IOperationsStaffDocumentStore
{
    void Add(OperationsStaffDocumentAcceptance acceptance);

    Task<bool> HasAcceptedAsync(Guid userId, Guid documentId, CancellationToken cancellationToken);

    Task<IReadOnlyList<OperationsStaffDocumentLine>> ListAsync(Guid documentId, CancellationToken cancellationToken);

    // Active people who must read or accept this kind: everyone but the Owner for the notice; partner agents and support agents for the agreement.
    Task<IReadOnlyList<OperationsStaffDocumentLine>> ExpectedAsync(OperationsCustomerTermsKind kind, CancellationToken cancellationToken);
}
