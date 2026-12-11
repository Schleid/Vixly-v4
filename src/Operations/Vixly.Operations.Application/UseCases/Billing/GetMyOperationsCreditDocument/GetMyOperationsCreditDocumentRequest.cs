namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditDocument;

// =========================================================
// FILE: GetMyOperationsCreditDocumentRequest.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): the contract to read before signing, or the customer's signed copy.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetMyOperationsCreditDocumentRequest
{
    public string SessionToken { get; init; } = string.Empty;

    // True: the signed copy; false: the company's contract in the customer's language.
    public bool Signed { get; init; }
}
