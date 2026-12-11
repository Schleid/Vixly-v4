namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsCreditDocument;

// =========================================================
// FILE: GetOperationsCreditDocumentRequest.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): a version's PDF in a language, or a customer's signed copy.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsCreditDocumentRequest
{
    public Guid? ContractId { get; init; }

    public string? Language { get; init; }

    // A customer's latest signed copy.
    public Guid? CustomerId { get; init; }
}
