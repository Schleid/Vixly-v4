using Vixly.Operations.Domain.Billing;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCreditRepository.cs
//
// PURPOSE:
// Reads and writes customers' credit accounts and the invoices on them (Slice 5F step 2b).
//
// RESPONSIBILITIES:
// - Add accounts; find one by id or customer
// - List accounts, an account's invoices, the charges waiting for the credit department
//
// IMPORTANT NOTES:
// - Tenant-filtered (D-F1), except the tenants list for the monthly notice (system scope)
// =========================================================
public interface IOperationsCreditRepository
{
    void Add(OperationsCreditAccount account);

    // Tracked.
    Task<OperationsCreditAccount?> FindByCustomerAsync(Guid customerId, CancellationToken cancellationToken);

    // Read only, newest first.
    Task<IReadOnlyList<OperationsCreditAccount>> ListAsync(int take, CancellationToken cancellationToken);

    // Tracked, oldest first: the accounts not closed whose last statement notice is from an earlier month ("yyyy-MM" compares in order).
    Task<IReadOnlyList<OperationsCreditAccount>> ListStatementsDueAsync(string month, int take, CancellationToken cancellationToken);

    // Read only: customers marked "credit allowed" before credit accounts existed, still without one (for the credit department to open).
    Task<IReadOnlyList<(Guid CustomerId, string? Code, string Name)>> ListMarkedWithoutAccountAsync(int take, CancellationToken cancellationToken);

    // Read only: the issued invoices still owed that are billed (or waiting to be billed) to these customers' accounts.
    Task<IReadOnlyList<Domain.Billing.OperationsInvoice>> ListAccountInvoicesAsync(IReadOnlyCollection<Guid> customerIds, CancellationToken cancellationToken);

    // Read only, oldest first: charges above a limit waiting for the credit department, still owed.
    // Tracked: the invoices charged to a customer's account and still owed, for a payment on the account (owner, 2026-11-11).
    Task<IReadOnlyList<Domain.Billing.OperationsInvoice>> ListChargedOwedAsync(Guid customerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Domain.Billing.OperationsInvoice>> ListAwaitingAsync(int take, CancellationToken cancellationToken);

    // System scope: the companies with an active account (the monthly notice).
    // The credit contract (owner, 2026-11-11, section 8).
    void Add(OperationsCreditContract contract);

    void Add(OperationsCreditSignature signature);

    // Read only: the newest version, or none.
    Task<OperationsCreditContract?> FindLatestContractAsync(CancellationToken cancellationToken);

    Task<OperationsCreditContract?> GetContractAsync(Guid contractId, CancellationToken cancellationToken);

    // Read only, newest first.
    Task<IReadOnlyList<OperationsCreditContract>> ListContractsAsync(int take, CancellationToken cancellationToken);

    // Tracked.
    Task<OperationsCreditSignature?> GetSignatureAsync(Guid signatureId, CancellationToken cancellationToken);

    // Tracked: every account not closed (to ask everyone to sign), or those asked to sign before a time (reminders).
    Task<IReadOnlyList<OperationsCreditAccount>> ListOpenAccountsAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<OperationsCreditAccount>> ListAskedToSignBeforeAsync(DateTimeOffset before, int take, CancellationToken cancellationToken);

    // Read only: a customer's charges for a month's interest: charged to the account, due before the month ends, still owed or changed since it began; never interest.
    Task<IReadOnlyList<Domain.Billing.OperationsInvoice>> ListChargesForInterestAsync(Guid customerId, DateOnly lastDay, DateTimeOffset changedSince, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListTenantsWithAccountsAsync(CancellationToken cancellationToken);
}
