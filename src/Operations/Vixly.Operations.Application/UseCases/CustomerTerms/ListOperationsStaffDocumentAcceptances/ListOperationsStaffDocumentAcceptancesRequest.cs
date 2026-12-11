namespace Vixly.Operations.Application.UseCases.CustomerTerms.ListOperationsStaffDocumentAcceptances;

// =========================================================
// FILE: ListOperationsStaffDocumentAcceptancesRequest.cs
//
// PURPOSE:
// Lists who read each version of the staff notice and who accepted each version of the partner agreement, and who has not yet (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListOperationsStaffDocumentAcceptancesRequest
{
    // A published staff notice or partner agreement; the newest in effect of the kind when empty.
    public Guid? DocumentId { get; init; }
}
