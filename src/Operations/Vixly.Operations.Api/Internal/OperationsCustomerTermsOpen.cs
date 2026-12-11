namespace Vixly.Operations.Api.Internal;

// =========================================================
// FILE: OperationsCustomerTermsOpen.cs
//
// PURPOSE:
// Marks the portal calls that stay open while a customer has new terms to accept (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Let the customer be named, read the terms, accept them or sign out
//
// IMPORTANT NOTES:
// - Every other call with a customer session is refused until the terms are accepted
// =========================================================
public sealed class OperationsCustomerTermsOpen
{
    private OperationsCustomerTermsOpen()
    {
    }

    public static OperationsCustomerTermsOpen Instance { get; } = new();
}
