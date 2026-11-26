using Vixly.Operations.Domain.Claims;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsClaimDomainTests.cs
//
// PURPOSE:
// Proves the rules of a claim case (Slice 5B step 2; design approved by the owner, 2026-10-19).
//
// RESPONSIBILITIES:
// - Opened with what happened and what is claimed; a late claim is accepted and flagged (I-5)
// - The decision, the approval above the company's amount (I-2) and the settlement
// - Recoveries: no one is paid twice; closing needs nothing pending
//
// IMPORTANT NOTES:
// - Pure domain, no database
// =========================================================
public sealed class OperationsClaimDomainTests
{
    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid Handler = Guid.NewGuid();

    private static readonly DateTimeOffset Now = new(2026, 11, 6, 12, 0, 0, TimeSpan.Zero);

    private static OperationsClaim Customer(decimal claimed = 400m, DateOnly? deadline = null) =>
        OperationsClaim.Open(Tenant, "CL26000001", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Array.Empty<Guid>(), OperationsClaimKind.Damage, new DateOnly(2026, 11, 5),
            "The TV screen is cracked", claimed, "usd", false, Handler, deadline, Now);

    [Fact]
    public void Open_KeepsWhatHappened_AndFlagsALateClaim_WithoutRefusingIt()
    {
        OperationsClaim onTime = Customer(deadline: new DateOnly(2026, 11, 10));
        OperationsClaim late = Customer(deadline: new DateOnly(2026, 11, 1));

        Assert.Equal(OperationsClaimStatus.Open, onTime.Status);
        Assert.Equal("USD", onTime.CurrencyCode);
        Assert.False(onTime.Late);
        Assert.True(late.Late);
        Assert.Equal("opened", Assert.Single(onTime.Entries).Text);
    }

    [Fact]
    public void Open_RefusesWhatCannotBeRight()
    {
        Assert.Equal(OperationsClaimErrors.AmountInvalid, Assert.Throws<DomainException>(() => Customer(claimed: 0m)).Error);
        Assert.Equal(OperationsClaimErrors.DetailsInvalid, Assert.Throws<DomainException>(() => OperationsClaim.Open(Tenant, "CL1", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            Array.Empty<Guid>(), OperationsClaimKind.Loss, new DateOnly(2026, 11, 9), "Lost", 10m, "USD", false, Handler, null, Now)).Error);

        // The company's own claim asks nothing of itself.
        Assert.Equal(OperationsClaimErrors.AmountInvalid, Assert.Throws<DomainException>(() => OperationsClaim.Open(Tenant, "CL1", null, Guid.NewGuid(), Guid.NewGuid(),
            Array.Empty<Guid>(), OperationsClaimKind.Loss, new DateOnly(2026, 11, 5), "Lost at the hub", 10m, "USD", false, Handler, null, Now)).Error);
    }

    [Fact]
    public void Decide_WorksOutTheOffer_AndANewAmountAsksForANewApproval()
    {
        OperationsClaim claim = Customer();
        claim.Decide(OperationsClaimOutcome.AcceptedInPart, 50m, 30m, null, "Depreciation on a two-year-old TV", Handler, Now);

        Assert.Equal(320m, claim.Offered);
        Assert.Equal(OperationsClaimStatus.Decided, claim.Status);

        claim.Approve(Guid.NewGuid(), Now);
        Assert.Equal(320m, claim.ApprovedAmount);

        claim.Decide(OperationsClaimOutcome.AcceptedInPart, 50m, 0m, 350m, "Second look", Handler, Now);
        Assert.Null(claim.ApprovedAmount);
    }

    [Fact]
    public void Settle_AboveTheAmount_NeedsTheApproval_UnlessTheApproverSettles()
    {
        OperationsClaim claim = Customer();
        claim.Decide(OperationsClaimOutcome.AcceptedInFull, null, null, null, "Accepted", Handler, Now);

        // No amount set: every settlement is approved first.
        Assert.Equal(OperationsClaimErrors.ApprovalRequired, Assert.Throws<DomainException>(() =>
            claim.Settle(OperationsClaimSettlementMethod.CreditOnAccount, 400m, null, null, false, Handler, Now)).Error);
        Assert.Equal(OperationsClaimErrors.ApprovalRequired, Assert.Throws<DomainException>(() =>
            claim.Settle(OperationsClaimSettlementMethod.CreditOnAccount, 400m, null, 250m, false, Handler, Now)).Error);

        // Never more than decided.
        Assert.Equal(OperationsClaimErrors.AmountInvalid, Assert.Throws<DomainException>(() =>
            claim.Settle(OperationsClaimSettlementMethod.Refund, 401m, null, 1000m, false, Handler, Now)).Error);

        claim.Approve(Guid.NewGuid(), Now);
        claim.Settle(OperationsClaimSettlementMethod.CreditOnAccount, 400m, "CN-77", 250m, false, Handler, Now);
        Assert.Equal(OperationsClaimStatus.Settled, claim.Status);
        Assert.Equal(400m, claim.PaidToCustomer);
    }

    [Fact]
    public void Settle_WithinTheAmount_TheHandlerSettlesAlone()
    {
        OperationsClaim claim = Customer(claimed: 120m);
        claim.Decide(OperationsClaimOutcome.AcceptedInFull, null, null, null, "Accepted", Handler, Now);
        claim.Settle(OperationsClaimSettlementMethod.Refund, 120m, null, 250m, false, Handler, Now);

        Assert.Equal(120m, claim.SettledAmount);
        Assert.Equal(OperationsClaimErrors.Closed, Assert.Throws<DomainException>(() => claim.Decide(OperationsClaimOutcome.Denied, null, null, null, "Too late", Handler, Now)).Error);
    }

    [Fact]
    public void Recoveries_NoOneIsPaidTwice_AndCloseWaitsForThem()
    {
        OperationsClaim claim = Customer();
        claim.Decide(OperationsClaimOutcome.AcceptedInFull, null, null, null, "Accepted", Handler, Now);
        claim.Settle(OperationsClaimSettlementMethod.CreditOnAccount, 400m, null, null, true, Handler, Now);
        OperationsClaimRecovery cover = claim.AddRecovery(OperationsClaimRecoveryParty.CustomerCover, null, "Caribe Insurance", null, 400m, new DateOnly(2026, 11, 20), Handler, Now);
        OperationsClaimRecovery airline = claim.AddRecovery(OperationsClaimRecoveryParty.Transporter, null, "Sky Cargo", null, 400m, new DateOnly(2026, 11, 8), Handler, Now);

        Assert.Equal(new DateOnly(2026, 11, 8), claim.EarliestNotice);
        Assert.Equal(OperationsClaimErrors.OpenRecoveries, Assert.Throws<DomainException>(() => claim.Close(Handler, Now)).Error);

        // The insurer pays, then pursues the airline itself: that recovery is not the company's.
        claim.ChangeRecovery(cover.Id, OperationsClaimRecoveryStatus.Paid, "CI-5512", 400m, false, cover.NoticeBy, Handler, Now);
        claim.ChangeRecovery(airline.Id, OperationsClaimRecoveryStatus.Paid, "SC-88", 250m, true, airline.NoticeBy, Handler, Now);

        Assert.Equal(400m, claim.Recovered);
        Assert.Equal(0m, claim.Net);
        claim.Close(Handler, Now);
        Assert.Equal(OperationsClaimStatus.Closed, claim.Status);
    }

    [Fact]
    public void TheCompanysOwnClaim_HasNoDecision_AndNoMessages()
    {
        OperationsClaim own = OperationsClaim.Open(Tenant, "CL26000002", null, Guid.NewGuid(), Guid.NewGuid(), Array.Empty<Guid>(), OperationsClaimKind.Damage,
            new DateOnly(2026, 11, 5), "Forklift hit a pallet at the hub", null, "USD", false, Handler, null, Now);

        Assert.Equal(OperationsClaimErrors.NoCustomerClaim, Assert.Throws<DomainException>(() => own.Decide(OperationsClaimOutcome.AcceptedInFull, null, null, 10m, "x", Handler, Now)).Error);
        Assert.Equal(OperationsClaimErrors.DetailsInvalid, Assert.Throws<DomainException>(() => own.Write(true, false, Handler, "Hello", Now)).Error);
        Assert.Equal(OperationsClaimErrors.StepInvalid, Assert.Throws<DomainException>(() => own.MoveTo(OperationsClaimStatus.WaitingForCustomer, Handler, Now)).Error);

        own.Write(false, false, Handler, "Photos taken by the manager", Now);
        own.Close(Handler, Now);
        Assert.Equal(OperationsClaimStatus.Closed, own.Status);
    }

    [Fact]
    public void TheCustomerAnswering_PutsItBackUnderReview()
    {
        OperationsClaim claim = Customer();
        claim.MoveTo(OperationsClaimStatus.WaitingForCustomer, Handler, Now);
        claim.Write(true, true, null, "Here is the receipt", Now);

        Assert.Equal(OperationsClaimStatus.UnderReview, claim.Status);
    }
}
