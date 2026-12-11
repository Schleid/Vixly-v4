namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditSigning;

// =========================================================
// FILE: GetMyOperationsCreditSigningRequest.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): what the customer signs on the portal.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetMyOperationsCreditSigningRequest
{
    public string SessionToken { get; init; } = string.Empty;
}
