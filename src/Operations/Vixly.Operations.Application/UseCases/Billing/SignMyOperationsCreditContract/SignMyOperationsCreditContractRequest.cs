namespace Vixly.Operations.Application.UseCases.Billing.SignMyOperationsCreditContract;

// =========================================================
// FILE: SignMyOperationsCreditContractRequest.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): the customer signs its contract and account terms on the portal.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SignMyOperationsCreditContractRequest
{
    public string SessionToken { get; init; } = string.Empty;

    // "I have read and agree to the contract and these account terms".
    public bool Agreed { get; init; }

    public string? TypedName { get; init; }

    public string PortalSlug { get; init; } = string.Empty;
}
