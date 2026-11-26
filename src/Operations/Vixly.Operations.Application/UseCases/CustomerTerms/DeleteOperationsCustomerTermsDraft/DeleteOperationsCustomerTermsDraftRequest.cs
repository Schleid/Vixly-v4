namespace Vixly.Operations.Application.UseCases.CustomerTerms.DeleteOperationsCustomerTermsDraft;

// =========================================================
// FILE: DeleteOperationsCustomerTermsDraftRequest.cs
//
// PURPOSE:
// Delete a draft of the terms or privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class DeleteOperationsCustomerTermsDraftRequest
{
    public Guid DocumentId { get; init; }
}
