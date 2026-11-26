using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimRecovery.cs
//
// PURPOSE:
// One claim the company makes on the same case: under the customer's cover, under its own operations policy, or a recovery from a transporter or a partner (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5).
//
// RESPONSIBILITIES:
// - The party, its claim number, what was asked and received, the notice deadline, where it stands
// - When an insurer paid and then pursues the transporter itself, the recovery is marked as the insurer's
//
// IMPORTANT NOTES:
// - Kept inside its claim
// - Amounts in the claim's currency
// =========================================================
public sealed class OperationsClaimRecovery
{
    private OperationsClaimRecovery()
    {
        PartyName = string.Empty;
    }

    internal OperationsClaimRecovery(Guid id, OperationsClaimRecoveryParty party, Guid? policyId, string partyName, string? reference, decimal asked, DateOnly? noticeBy, DateTimeOffset utc)
    {
        (Id, Party, PolicyId, PartyName, Reference, Asked, NoticeBy, Status, CreatedUtc) = (id, party, policyId, partyName, reference, asked, noticeBy, OperationsClaimRecoveryStatus.Open, utc);
    }

    public Guid Id { get; private set; }

    public OperationsClaimRecoveryParty Party { get; private set; }

    // The company's policy it is made under (the customer's cover or the operations policy), when known.
    public Guid? PolicyId { get; private set; }

    public string PartyName { get; private set; }

    // The party's own claim number.
    public string? Reference { get; private set; }

    public decimal Asked { get; private set; }

    public decimal Received { get; private set; }

    // The party's notice deadline (a transporter's is often within days): shown first on the case.
    public DateOnly? NoticeBy { get; private set; }

    public OperationsClaimRecoveryStatus Status { get; private set; }

    // The insurer paid and pursues the transporter itself: not the company's to recover.
    public bool PursuedByInsurer { get; private set; }

    public DateTimeOffset CreatedUtc { get; private set; }

    public bool IsPending => Status is OperationsClaimRecoveryStatus.Open or OperationsClaimRecoveryStatus.Filed;

    internal void Change(OperationsClaimRecoveryStatus status, string? reference, decimal received, bool pursuedByInsurer, DateOnly? noticeBy)
    {
        if (!Enum.IsDefined(status) || received < 0 || received > OperationsClaimLimits.MaxAmount)
        {
            throw new DomainException(OperationsClaimErrors.AmountInvalid);
        }

        (Status, Reference, Received, PursuedByInsurer, NoticeBy) = (status, reference, received, pursuedByInsurer, noticeBy);
    }
}
