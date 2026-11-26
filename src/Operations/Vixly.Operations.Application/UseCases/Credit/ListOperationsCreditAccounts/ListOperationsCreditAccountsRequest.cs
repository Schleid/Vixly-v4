namespace Vixly.Operations.Application.UseCases.Credit.ListOperationsCreditAccounts;

// =========================================================
// FILE: ListOperationsCreditAccountsRequest.cs
//
// PURPOSE:
// The credit department's accounts (Slice 5F step 2b, K-6): each with its customer, what is owed, available and overdue.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListOperationsCreditAccountsRequest
{
    // The credit contract (owner, 2026-11-11): only the accounts waiting for the customer's signature.
    public bool NotSigned { get; init; }
}
