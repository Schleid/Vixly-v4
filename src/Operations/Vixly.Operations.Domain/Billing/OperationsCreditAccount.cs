using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsCreditAccount.cs
//
// PURPOSE:
// A customer's credit account (Slice 5F step 2b, K-1 and K-5): opened and managed by the credit department.
//
// RESPONSIBILITIES:
// - Hold the limit, the terms and the state
// - Refuse closing while something is owed; refuse a hold or a close without a reason
// - Remember the last month its statement was sent
//
// IMPORTANT NOTES:
// - One per customer (unique index); what is owed is read from its charged invoices, never stored here
// - Its terms: its own days, or the company's
// =========================================================
public sealed class OperationsCreditAccount : OperationsEntity
{
    public const int MaxTermsDays = 365;

    public const decimal MaxLimit = 10_000_000m;

    private OperationsCreditAccount()
    {
    }

    private OperationsCreditAccount(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
    }

    public Guid CustomerId { get; private set; }

    public OperationsCreditAccountStatus Status { get; private set; }

    public decimal Limit { get; private set; }

    // None: the company's terms.
    public int? TermsDays { get; private set; }

    public string? Reason { get; private set; }

    public Guid OpenedByUserId { get; private set; }

    public Guid? ChangedByUserId { get; private set; }

    // The month ("2026-10") of the last statement notice sent (K-7).
    public string? StatementMonth { get; private set; }

    public bool IsActive => Status == OperationsCreditAccountStatus.Active;

    // The credit contract (owner, 2026-11-11, section 8): asked to sign since; the figures waiting for the signature; the last signature.
    public DateTimeOffset? SignatureRequestedUtc { get; private set; }

    public int SignatureReminders { get; private set; }

    public decimal? PendingLimit { get; private set; }

    public int? PendingTermsDays { get; private set; }

    public bool HasPendingTerms { get; private set; }

    public Guid? SignatureId { get; private set; }

    public DateTimeOffset? SignedUtc { get; private set; }

    public bool AwaitsSignature => SignatureRequestedUtc is not null;

    // Interest (owner, 2026-11-11, A-8): the last month ("2026-10") whose interest was worked out, so each month is charged once.
    public string? InterestMonth { get; private set; }

    public void InterestWorkedOut(string month, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(month);
        InterestMonth = month;
        MarkAsModified(utcNow);
    }

    public int TermsOr(int companyDays) => TermsDays ?? companyDays;

    // Credit accounts (owner, 2026-11-11, A-11): with a contract, a new account waits for the customer's signature.
    public static OperationsCreditAccount Open(Guid tenantId, Guid customerId, decimal limit, int? termsDays, Guid userId, DateTimeOffset utcNow, bool signature = false)
    {
        if (customerId == Guid.Empty)
        {
            throw new DomainException(OperationsCreditErrors.NotFound);
        }

        OperationsCreditAccount account = new(tenantId, utcNow)
        {
            CustomerId = customerId,
            Status = signature ? OperationsCreditAccountStatus.AwaitingSignature : OperationsCreditAccountStatus.Active,
            OpenedByUserId = userId,
            SignatureRequestedUtc = signature ? utcNow : null
        };
        account.Set(limit, termsDays);
        return account;
    }

    // Asked to sign again (a new contract version asked of everyone, or current accounts asked to sign): the account keeps working meanwhile.
    public void RequestSignature(DateTimeOffset utcNow)
    {
        if (Status != OperationsCreditAccountStatus.Closed && SignatureRequestedUtc is null)
        {
            (SignatureRequestedUtc, SignatureReminders) = (utcNow, 0);
            MarkAsModified(utcNow);
        }
    }

    public void Reminded(DateTimeOffset utcNow)
    {
        SignatureReminders++;
        MarkAsModified(utcNow);
    }

    // The customer signed: the waiting figures take effect; a new account becomes active.
    public void Signed(Guid signatureId, DateTimeOffset utcNow)
    {
        if (SignatureRequestedUtc is null)
        {
            throw new DomainException(OperationsCreditErrors.NothingToSign);
        }

        if (HasPendingTerms)
        {
            Set(PendingLimit ?? Limit, PendingTermsDays);
        }

        (PendingLimit, PendingTermsDays, HasPendingTerms, SignatureRequestedUtc, SignatureReminders) = (null, null, false, null, 0);
        (SignatureId, SignedUtc) = (signatureId, utcNow);
        Status = Status == OperationsCreditAccountStatus.AwaitingSignature ? OperationsCreditAccountStatus.Active : Status;
        MarkAsModified(utcNow);
    }

    // The figures the customer signs: those waiting, else those in force.
    public (decimal Limit, int? TermsDays) FiguresToSign => HasPendingTerms ? (PendingLimit ?? Limit, PendingTermsDays) : (Limit, TermsDays);

    // The credit department changes the limit, the terms or the state; a hold or a close says why; closed only when nothing is owed on it.
    // Credit accounts (owner, 2026-11-11, section 8): with a contract (signature), a higher limit or new terms wait for the customer's signature; a lower limit applies at once and is sent too.
    public void Change(decimal limit, int? termsDays, OperationsCreditAccountStatus status, string? reason, decimal owed, Guid userId, DateTimeOffset utcNow, bool signature = false)
    {
        if (!Enum.IsDefined(status) || (status == OperationsCreditAccountStatus.AwaitingSignature && Status != status)
            || (Status == OperationsCreditAccountStatus.AwaitingSignature && status == OperationsCreditAccountStatus.Active))
        {
            throw new DomainException(OperationsCreditErrors.NotActive);
        }

        string? why = OperationsBillingLimits.Text(reason, OperationsBillingLimits.ReasonMaxLength, OperationsCreditErrors.ReasonRequired);

        if (status != OperationsCreditAccountStatus.Active && status != Status && why is null)
        {
            throw new DomainException(OperationsCreditErrors.ReasonRequired);
        }

        if (status == OperationsCreditAccountStatus.Closed && owed > 0m)
        {
            throw new DomainException(OperationsCreditErrors.BalanceOpen);
        }

        if (signature && (limit != Limit || termsDays != TermsDays))
        {
            // Checked like any figures; a lower limit protects the company and applies now.
            OperationsCreditAccount check = new() { Limit = Limit, TermsDays = TermsDays };
            check.Set(limit, termsDays);

            if (limit < Limit)
            {
                Limit = limit;
            }

            (PendingLimit, PendingTermsDays, HasPendingTerms) = (limit, termsDays, limit > Limit || termsDays != TermsDays);
            (SignatureRequestedUtc, SignatureReminders) = (utcNow, 0);
        }
        else
        {
            Set(limit, termsDays);
        }

        (Status, Reason, ChangedByUserId) = (status, why ?? (status == Status ? Reason : null), userId);
        MarkAsModified(utcNow);
    }

    public void StatementSent(string month, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(month);
        StatementMonth = month;
        MarkAsModified(utcNow);
    }

    private void Set(decimal limit, int? termsDays)
    {
        if (limit is < 0m or > MaxLimit || decimal.Round(limit, 2) != limit)
        {
            throw new DomainException(OperationsCreditErrors.LimitInvalid);
        }

        if (termsDays is < 0 or > MaxTermsDays)
        {
            throw new DomainException(OperationsCreditErrors.TermsInvalid);
        }

        (Limit, TermsDays) = (limit, termsDays);
    }
}
