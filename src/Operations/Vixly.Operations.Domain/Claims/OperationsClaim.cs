using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaim.cs
//
// PURPOSE:
// A claim case: one incident (a parcel lost, damaged, short or late) and the claims it gives rise to (Slice 5B step 2;
// design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - The customer's claim against the company: what happened, when it was found, what is claimed, the decision and the settlement
// - The claims the company makes on the same case (recoveries): the customer's cover, its operations policy, a transporter or a partner
// - Where it happened and who was responsible, the reserve, the insurer's reference, messages, notes and evidence
//
// IMPORTANT NOTES:
// - A company's own claim (nothing asked by a customer) has no customer: no decision or settlement, only recoveries
// - Settling above the company's approval amount needs someone with the approval right (owner, I-2); no amount set: always
// - Money is recorded here only; paying it through accounts waits for Finance (design section 7)
// - Late claims are accepted and flagged (owner, I-5); the handler decides
// =========================================================
public sealed class OperationsClaim : OperationsEntity
{
    private readonly List<Guid> _parcelIds = new();

    private readonly List<OperationsClaimEntry> _entries = new();

    private readonly List<OperationsClaimFile> _files = new();

    private readonly List<OperationsClaimRecovery> _recoveries = new();

    private OperationsClaim()
    {
        Number = string.Empty;
        Description = string.Empty;
        CurrencyCode = string.Empty;
    }

    private OperationsClaim(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Number = string.Empty;
        Description = string.Empty;
        CurrencyCode = string.Empty;
    }

    public string Number { get; private set; }

    // The customer who claims; none for the company's own claim.
    public Guid? CustomerId { get; private set; }

    public Guid ShipmentId { get; private set; }

    // The warehouse whose claims handlers see it (where the shipment ends, else where it left).
    public Guid WarehouseId { get; private set; }

    public IReadOnlyList<Guid> ParcelIds => _parcelIds;

    public OperationsClaimKind Kind { get; private set; }

    public DateOnly FoundOn { get; private set; }

    public string Description { get; private set; }

    public string CurrencyCode { get; private set; }

    // What the customer claims; none for the company's own claim.
    public decimal? AmountClaimed { get; private set; }

    public OperationsClaimStatus Status { get; private set; }

    public bool OpenedByCustomer { get; private set; }

    public Guid? OpenedByUserId { get; private set; }

    // The company's deadline to claim, from its settings; opened after it, the claim is flagged late and still accepted.
    public DateOnly? DeadlineOn { get; private set; }

    public bool Late { get; private set; }

    public OperationsClaimResponsibility Responsibility { get; private set; }

    public string? ResponsibilityNote { get; private set; }

    // What the company expects to pay, kept up to date (an industry habit for reporting).
    public decimal? Reserve { get; private set; }

    // The handler's note when the cover Vixly found is not the right one.
    public string? CoverNote { get; private set; }

    public string? InsurerReference { get; private set; }

    public string? Adjuster { get; private set; }

    // =====================================================
    // THE DECISION AND THE SETTLEMENT (the customer's claim)
    // =====================================================
    public OperationsClaimOutcome? Outcome { get; private set; }

    // The reason the customer sees.
    public string? DecisionReason { get; private set; }

    public decimal? Deductible { get; private set; }

    // Depreciation or a limit applied.
    public decimal? Reduction { get; private set; }

    public decimal? Offered { get; private set; }

    public Guid? DecidedByUserId { get; private set; }

    public DateTimeOffset? DecidedUtc { get; private set; }

    public Guid? ApprovedByUserId { get; private set; }

    public DateTimeOffset? ApprovedUtc { get; private set; }

    public decimal? ApprovedAmount { get; private set; }

    public OperationsClaimSettlementMethod? SettlementMethod { get; private set; }

    public decimal? SettledAmount { get; private set; }

    public string? SettlementReference { get; private set; }

    public Guid? SettledByUserId { get; private set; }

    public DateTimeOffset? SettledUtc { get; private set; }

    public DateTimeOffset? ClosedUtc { get; private set; }

    // The form that wrote last: the same form sent again changes nothing (ADR-0019).
    public string? LastCommandKey { get; private set; }

    public IReadOnlyList<OperationsClaimEntry> Entries => _entries;

    // Owner, 2026-12-03 (keeping data): when the conversation's words were removed by the company's keeping period.
    public DateTimeOffset? TextsRemovedUtc { get; private set; }

    // Only a closed claim; the amounts, steps and files stay.
    public void ForgetMessages(DateTimeOffset utcNow)
    {
        if (Status != OperationsClaimStatus.Closed || TextsRemovedUtc is not null)
        {
            return;
        }

        foreach (OperationsClaimEntry entry in _entries)
        {
            entry.Forget();
        }

        TextsRemovedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    public IReadOnlyList<OperationsClaimFile> Files => _files;

    public IReadOnlyList<OperationsClaimRecovery> Recoveries => _recoveries;

    public bool IsCustomerClaim => CustomerId is not null;

    public bool IsFinished => Status is OperationsClaimStatus.Settled or OperationsClaimStatus.Closed;

    // No one is paid twice: what the customer was paid, what the others paid back, and what is left on the company.
    public decimal PaidToCustomer => SettledAmount ?? 0m;

    public decimal Recovered => _recoveries.Where(item => !item.PursuedByInsurer).Sum(item => item.Received);

    public decimal Net => PaidToCustomer - Recovered;

    // The transporter's deadline first (design section 5): the earliest notice still to give.
    public DateOnly? EarliestNotice => _recoveries.Where(item => item.IsPending && item.NoticeBy is not null).Min(item => item.NoticeBy);

    public bool Repeats(string? commandKey) => commandKey is not null && LastCommandKey is not null && string.Equals(LastCommandKey, commandKey, StringComparison.Ordinal);

    public void Keyed(string? commandKey) => LastCommandKey = commandKey is { Length: > 0 and <= 60 } ? commandKey : LastCommandKey;

    public static OperationsClaim Open(Guid tenantId, string number, Guid? customerId, Guid shipmentId, Guid warehouseId, IEnumerable<Guid> parcelIds, OperationsClaimKind kind,
        DateOnly foundOn, string? description, decimal? amountClaimed, string currencyCode, bool byCustomer, Guid? userId, DateOnly? deadlineOn, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        ArgumentNullException.ThrowIfNull(parcelIds);
        DateOnly today = DateOnly.FromDateTime(utcNow.UtcDateTime);
        List<Guid> parcels = parcelIds.Where(id => id != Guid.Empty).Distinct().ToList();

        if (shipmentId == Guid.Empty || warehouseId == Guid.Empty || !Enum.IsDefined(kind) || foundOn > today || foundOn < today.AddYears(-2)
            || parcels.Count > OperationsClaimLimits.MaxParcels || string.IsNullOrWhiteSpace(currencyCode) || (byCustomer && customerId is null)
            || (!byCustomer && userId is null))
        {
            throw new DomainException(OperationsClaimErrors.DetailsInvalid);
        }

        // The customer's claim says what it claims; the company's own claim asks nothing of itself.
        if (customerId is not null ? amountClaimed is not { } amount || amount <= 0 || amount > OperationsClaimLimits.MaxAmount : amountClaimed is not null)
        {
            throw new DomainException(OperationsClaimErrors.AmountInvalid);
        }

        OperationsClaim claim = new(tenantId, utcNow)
        {
            Number = number,
            CustomerId = customerId,
            ShipmentId = shipmentId,
            WarehouseId = warehouseId,
            Kind = kind,
            FoundOn = foundOn,
            Description = Words(description, OperationsClaimLimits.TextMaxLength) ?? throw new DomainException(OperationsClaimErrors.TextInvalid),
            AmountClaimed = amountClaimed,
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
            Status = OperationsClaimStatus.Open,
            OpenedByCustomer = byCustomer,
            OpenedByUserId = userId,
            DeadlineOn = deadlineOn,
            Late = deadlineOn is { } deadline && today > deadline
        };
        claim._parcelIds.AddRange(parcels);
        claim._entries.Add(new OperationsClaimEntry(OperationsClaimEntryKind.Step, byCustomer, userId, "opened", utcNow));
        return claim;
    }

    // =====================================================
    // THE STEPS BEFORE THE DECISION
    // =====================================================
    // Waiting for the customer, under review, or back to open; filing with the insurer has its own step.
    public void MoveTo(OperationsClaimStatus status, Guid userId, DateTimeOffset utcNow)
    {
        Working();

        if (status is not (OperationsClaimStatus.Open or OperationsClaimStatus.WaitingForCustomer or OperationsClaimStatus.UnderReview)
            || (status == OperationsClaimStatus.WaitingForCustomer && !IsCustomerClaim) || Status == OperationsClaimStatus.Decided)
        {
            throw new DomainException(OperationsClaimErrors.StepInvalid);
        }

        Step(status, userId, utcNow);
    }

    public void FileWithInsurer(string? reference, string? adjuster, Guid userId, DateTimeOffset utcNow)
    {
        Working();

        if (Status == OperationsClaimStatus.Decided)
        {
            throw new DomainException(OperationsClaimErrors.StepInvalid);
        }

        InsurerReference = Words(reference, OperationsClaimLimits.ReferenceMaxLength) ?? throw new DomainException(OperationsClaimErrors.DetailsInvalid);
        Adjuster = Words(adjuster, OperationsClaimLimits.NameMaxLength);
        Step(OperationsClaimStatus.FiledWithInsurer, userId, utcNow);
    }

    public void Assess(OperationsClaimResponsibility responsibility, string? note, decimal? reserve, string? coverNote, Guid userId, DateTimeOffset utcNow)
    {
        Working();

        if (!Enum.IsDefined(responsibility) || reserve is < 0 or > OperationsClaimLimits.MaxAmount)
        {
            throw new DomainException(OperationsClaimErrors.DetailsInvalid);
        }

        (Responsibility, ResponsibilityNote, Reserve, CoverNote) = (responsibility, Words(note, OperationsClaimLimits.ReasonMaxLength), reserve,
            Words(coverNote, OperationsClaimLimits.ReasonMaxLength));
        Add(OperationsClaimEntryKind.Step, false, userId, "assessed", utcNow);
    }

    // =====================================================
    // THE DECISION, THE APPROVAL AND THE SETTLEMENT
    // =====================================================
    public void Decide(OperationsClaimOutcome outcome, decimal? deductible, decimal? reduction, decimal? offered, string? reason, Guid userId, DateTimeOffset utcNow)
    {
        Working();

        if (!IsCustomerClaim)
        {
            throw new DomainException(OperationsClaimErrors.NoCustomerClaim);
        }

        if (!Enum.IsDefined(outcome) || deductible is < 0 or > OperationsClaimLimits.MaxAmount || reduction is < 0 or > OperationsClaimLimits.MaxAmount)
        {
            throw new DomainException(OperationsClaimErrors.AmountInvalid);
        }

        // Denied: nothing offered. Otherwise the offer is given, or worked out from the claim less the deductible and the reduction.
        decimal amount = outcome == OperationsClaimOutcome.Denied
            ? 0m
            : offered ?? Math.Max(0m, AmountClaimed!.Value - (deductible ?? 0m) - (reduction ?? 0m));

        if (amount < 0 || amount > OperationsClaimLimits.MaxAmount || (outcome != OperationsClaimOutcome.Denied && amount == 0))
        {
            throw new DomainException(OperationsClaimErrors.AmountInvalid);
        }

        // A new decision asks for a new approval when the amount changed.
        if (ApprovedAmount is { } approved && approved != amount)
        {
            (ApprovedByUserId, ApprovedUtc, ApprovedAmount) = (null, null, null);
        }

        (Outcome, Deductible, Reduction, Offered, DecidedByUserId, DecidedUtc) = (outcome, deductible, reduction, Math.Round(amount, 2), userId, utcNow);
        DecisionReason = Words(reason, OperationsClaimLimits.ReasonMaxLength) ?? throw new DomainException(OperationsClaimErrors.TextInvalid);
        Step(OperationsClaimStatus.Decided, userId, utcNow);
    }

    public void Approve(Guid userId, DateTimeOffset utcNow)
    {
        Working();

        if (Status != OperationsClaimStatus.Decided || Offered is not > 0)
        {
            throw new DomainException(OperationsClaimErrors.NotDecided);
        }

        (ApprovedByUserId, ApprovedUtc, ApprovedAmount) = (userId, utcNow, Offered);
        Add(OperationsClaimEntryKind.Step, false, userId, "approved", utcNow);
    }

    // Up to the company's amount a handler settles alone; above it (or with no amount set) it is approved first, or settled by an approver.
    public void Settle(OperationsClaimSettlementMethod method, decimal amount, string? reference, decimal? approvalLimit, bool mayApprove, Guid userId, DateTimeOffset utcNow)
    {
        Working();

        if (Status != OperationsClaimStatus.Decided || Offered is not > 0)
        {
            throw new DomainException(OperationsClaimErrors.NotDecided);
        }

        if (!Enum.IsDefined(method) || amount <= 0 || amount > Offered)
        {
            throw new DomainException(OperationsClaimErrors.AmountInvalid);
        }

        bool withinLimit = approvalLimit is { } limit && amount <= limit;

        if (!withinLimit && !mayApprove && (ApprovedAmount is not { } approved || amount > approved))
        {
            throw new DomainException(OperationsClaimErrors.ApprovalRequired);
        }

        (SettlementMethod, SettledAmount, SettlementReference, SettledByUserId, SettledUtc) = (method, Math.Round(amount, 2), Words(reference, OperationsClaimLimits.ReferenceMaxLength),
            userId, utcNow);
        Step(OperationsClaimStatus.Settled, userId, utcNow);
    }

    // Nothing left: the customer's claim is settled or denied, and no recovery is still pending.
    public void Close(Guid userId, DateTimeOffset utcNow)
    {
        if (Status == OperationsClaimStatus.Closed)
        {
            throw new DomainException(OperationsClaimErrors.Closed);
        }

        if (IsCustomerClaim && Status != OperationsClaimStatus.Settled && Outcome != OperationsClaimOutcome.Denied)
        {
            throw new DomainException(OperationsClaimErrors.NotDecided);
        }

        if (_recoveries.Any(item => item.IsPending))
        {
            throw new DomainException(OperationsClaimErrors.OpenRecoveries);
        }

        ClosedUtc = utcNow;
        Step(OperationsClaimStatus.Closed, userId, utcNow);
    }

    // =====================================================
    // RECOVERIES (one incident, several claims)
    // =====================================================
    public OperationsClaimRecovery AddRecovery(OperationsClaimRecoveryParty party, Guid? policyId, string? partyName, string? reference, decimal asked, DateOnly? noticeBy,
        Guid userId, DateTimeOffset utcNow)
    {
        if (Status == OperationsClaimStatus.Closed)
        {
            throw new DomainException(OperationsClaimErrors.Closed);
        }

        if (_recoveries.Count >= OperationsClaimLimits.MaxRecoveries)
        {
            throw new DomainException(OperationsClaimErrors.TooMany);
        }

        if (!Enum.IsDefined(party) || asked <= 0 || asked > OperationsClaimLimits.MaxAmount)
        {
            throw new DomainException(OperationsClaimErrors.AmountInvalid);
        }

        OperationsClaimRecovery recovery = new(Guid.NewGuid(), party, policyId, Words(partyName, OperationsClaimLimits.NameMaxLength) ?? throw new DomainException(OperationsClaimErrors.DetailsInvalid),
            Words(reference, OperationsClaimLimits.ReferenceMaxLength), Math.Round(asked, 2), noticeBy, utcNow);
        _recoveries.Add(recovery);
        Add(OperationsClaimEntryKind.Step, false, userId, "recovery_added", utcNow);
        return recovery;
    }

    public void ChangeRecovery(Guid recoveryId, OperationsClaimRecoveryStatus status, string? reference, decimal received, bool pursuedByInsurer, DateOnly? noticeBy, Guid userId,
        DateTimeOffset utcNow)
    {
        if (Status == OperationsClaimStatus.Closed)
        {
            throw new DomainException(OperationsClaimErrors.Closed);
        }

        OperationsClaimRecovery recovery = _recoveries.FirstOrDefault(item => item.Id == recoveryId) ?? throw new DomainException(OperationsClaimErrors.RecoveryNotFound);
        recovery.Change(status, Words(reference, OperationsClaimLimits.ReferenceMaxLength), Math.Round(received, 2), pursuedByInsurer, noticeBy);
        Add(OperationsClaimEntryKind.Step, false, userId, "recovery_changed", utcNow);
    }

    // =====================================================
    // MESSAGES, NOTES AND EVIDENCE
    // =====================================================
    // A message the customer sees (from staff or from the customer), or an internal note (staff only).
    public void Write(bool message, bool fromCustomer, Guid? userId, string? text, DateTimeOffset utcNow)
    {
        if (Status == OperationsClaimStatus.Closed)
        {
            throw new DomainException(OperationsClaimErrors.Closed);
        }

        if ((fromCustomer && (!message || !IsCustomerClaim)) || (!fromCustomer && userId is null) || (message && !IsCustomerClaim))
        {
            throw new DomainException(OperationsClaimErrors.DetailsInvalid);
        }

        Add(message ? OperationsClaimEntryKind.Message : OperationsClaimEntryKind.Note, fromCustomer,
            userId, Words(text, OperationsClaimLimits.TextMaxLength) ?? throw new DomainException(OperationsClaimErrors.TextInvalid), utcNow);

        // The customer answered: back to the handler.
        if (fromCustomer && Status == OperationsClaimStatus.WaitingForCustomer)
        {
            Status = OperationsClaimStatus.UnderReview;
        }
    }

    public OperationsClaimFile Attach(string key, string contentType, string sha256, string? name, int bytes, bool fromCustomer, Guid? userId, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        if (Status == OperationsClaimStatus.Closed)
        {
            throw new DomainException(OperationsClaimErrors.Closed);
        }

        if (_files.Count >= OperationsClaimLimits.MaxFiles)
        {
            throw new DomainException(OperationsClaimErrors.TooMany);
        }

        string shown = Words(name, OperationsClaimLimits.NameMaxLength) is { } given ? new string(given.Where(character => !char.IsControl(character)).ToArray()) : "file";
        OperationsClaimFile file = new(Guid.NewGuid(), key, contentType, sha256, shown, bytes, fromCustomer, userId, utcNow);
        _files.Add(file);
        MarkAsModified(utcNow);
        return file;
    }

    private void Working()
    {
        if (IsFinished)
        {
            throw new DomainException(OperationsClaimErrors.Closed);
        }
    }

    private void Step(OperationsClaimStatus status, Guid userId, DateTimeOffset utcNow)
    {
        Status = status;
        Add(OperationsClaimEntryKind.Step, false, userId, "status:" + status, utcNow);
    }

    private void Add(OperationsClaimEntryKind kind, bool fromCustomer, Guid? userId, string text, DateTimeOffset utcNow)
    {
        if (_entries.Count >= OperationsClaimLimits.MaxEntries)
        {
            throw new DomainException(OperationsClaimErrors.TooMany);
        }

        _entries.Add(new OperationsClaimEntry(kind, fromCustomer, userId, text, utcNow));
        MarkAsModified(utcNow);
    }

    private static string? Words(string? text, int maxLength)
    {
        string? words = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        return words is null || (words.Length <= maxLength && !words.Any(character => char.IsControl(character) && character is not '\n' and not '\r'))
            ? words
            : throw new DomainException(OperationsClaimErrors.TextInvalid);
    }
}
