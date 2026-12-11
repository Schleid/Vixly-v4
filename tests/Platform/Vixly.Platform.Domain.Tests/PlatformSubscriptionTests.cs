using Vixly.Platform.Domain.Subscriptions;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Tests;

// =========================================================
// FILE: PlatformSubscriptionTests.cs
//
// PURPOSE:
// Proves the subscription model (D-S2 to D-S6, D-S10, D-S12, D-S14).
//
// RESPONSIBILITIES:
// - Start in a trial or awaiting payment, with the plan rules
// - Payments, trials, changes now or at the period end, renewal on the current version, cancellation
// - Reactions to tenant status and the access each status gives
// - The plan's newest version given before renewal: modules and limits now, price at renewal, never taking anything away (owner, 2026-12-10)
//
// IMPORTANT NOTES:
// - Tests assert error codes, never text (L-1)
// - The subscription keeps its version for the whole period: the owner rule D-S2
// =========================================================
public sealed class PlatformSubscriptionTests
{
    private static readonly DateTimeOffset Now = SubscriptionTestData.Now;

    private static readonly DateTimeOffset MidPeriod = new(2026, 10, 16, 15, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Start_WithATrial_EndsAfterTheTrialDays()
    {
        PlatformSubscriptionStart start = PlatformSubscription.Start(SubscriptionTestData.Tenant, SubscriptionTestData.Published(), PlatformSubscriptionTerm.Monthly, 3, 10, true, null, Now);

        Assert.Equal(PlatformSubscriptionStatus.Trialing, start.Subscription.Status);
        Assert.Equal(Now.AddDays(30), start.Subscription.TrialEndsUtc);
        Assert.Equal(PlatformSubscriptionEventCodes.StartedTrial, start.Event.EventCode);
        Assert.Equal("BASIC", start.Event.Arguments["plan"]);
    }

    [Fact]
    public void Start_WithoutATrial_AwaitsPayment()
    {
        PlatformSubscription subscription = SubscriptionTestData.Started(SubscriptionTestData.Published());

        Assert.Equal(PlatformSubscriptionStatus.PendingPayment, subscription.Status);
        Assert.Null(subscription.PeriodStartUtc);
    }

    [Fact]
    public void Start_AppliesThePlanRules()
    {
        PlatformPlan plan = SubscriptionTestData.Published(terms: SubscriptionTestData.Terms(annual: 0m, trialDays: null));

        SubscriptionTestData.AssertCode("platform.subscriptions.below_minimum", () => PlatformSubscription.Start(SubscriptionTestData.Tenant, plan, PlatformSubscriptionTerm.Monthly, 1, 10, false, null, Now));
        SubscriptionTestData.AssertCode("platform.subscriptions.above_limit", () => PlatformSubscription.Start(SubscriptionTestData.Tenant, plan, PlatformSubscriptionTerm.Monthly, 11, 10, false, null, Now));
        SubscriptionTestData.AssertCode("platform.subscriptions.term_not_offered", () => PlatformSubscription.Start(SubscriptionTestData.Tenant, plan, PlatformSubscriptionTerm.Annual, 3, 10, false, null, Now));
        SubscriptionTestData.AssertCode("platform.subscriptions.trial_not_offered", () => PlatformSubscription.Start(SubscriptionTestData.Tenant, plan, PlatformSubscriptionTerm.Monthly, 3, 10, true, null, Now));

        plan.Retire(Now);
        SubscriptionTestData.AssertCode("platform.subscriptions.plan_not_available", () => PlatformSubscription.Start(SubscriptionTestData.Tenant, plan, PlatformSubscriptionTerm.Monthly, 3, 10, false, null, Now));
    }

    [Fact]
    public void OfflinePayment_StartsTheFirstPeriod_AndChargesTheSetupFeeOnce()
    {
        PlatformSubscription subscription = SubscriptionTestData.Started(SubscriptionTestData.Published());

        PlatformSubscriptionEvent paid = subscription.RecordOfflinePayment("Wire transfer 1042", SubscriptionTestData.Actor, Now);

        Assert.Equal(PlatformSubscriptionStatus.Active, subscription.Status);
        Assert.Equal(Now, subscription.PeriodStartUtc);
        Assert.Equal(Now.AddMonths(1), subscription.PeriodEndUtc);
        Assert.Equal("true", paid.Arguments["setupFee"]);
        Assert.True(subscription.SetupFeeCharged);
        SubscriptionTestData.AssertCode("platform.subscriptions.not_awaiting_payment", () => subscription.RecordOfflinePayment("Again", SubscriptionTestData.Actor, Now));
        SubscriptionTestData.AssertCode("platform.subscriptions.reason_required", () => SubscriptionTestData.Started(SubscriptionTestData.Published()).RecordOfflinePayment(" ", SubscriptionTestData.Actor, Now));
    }

    [Fact]
    public void Trial_CanBeExtended_Ended_OrExpire()
    {
        PlatformPlan plan = SubscriptionTestData.Published();
        PlatformSubscription extended = SubscriptionTestData.Started(plan, trial: true);

        extended.ExtendTrial(Now.AddDays(45), "Pilot running late", SubscriptionTestData.Actor, Now.AddDays(1));
        Assert.Equal(Now.AddDays(45), extended.TrialEndsUtc);
        Assert.Null(extended.ExpireTrialIfDue(Now.AddDays(44)));
        Assert.NotNull(extended.ExpireTrialIfDue(Now.AddDays(45)));
        Assert.Equal(PlatformSubscriptionStatus.PendingPayment, extended.Status);

        PlatformSubscription ended = SubscriptionTestData.Started(plan, trial: true);
        ended.EndTrial("Customer ready to pay", SubscriptionTestData.Actor, Now.AddDays(3));
        Assert.Equal(PlatformSubscriptionStatus.PendingPayment, ended.Status);
        SubscriptionTestData.AssertCode("platform.subscriptions.not_trialing", () => ended.EndTrial("Again", SubscriptionTestData.Actor, Now.AddDays(3)));

        PlatformSubscription refused = SubscriptionTestData.Started(plan, trial: true);
        SubscriptionTestData.AssertCode("platform.subscriptions.trial_end_invalid", () => refused.ExtendTrial(Now.AddDays(-1), "Past", SubscriptionTestData.Actor, Now));
    }

    // Owner, 2026-11-27: a change by Control staff during the trial keeps the trial; its invoice is issued again.
    [Fact]
    public void AChangeByStaffDuringTheTrial_KeepsTheTrial()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformPlan growth = SubscriptionTestData.Published("GROWTH", SubscriptionTestData.Terms(monthly: 20m, trialDays: null));
        PlatformSubscription subscription = SubscriptionTestData.Started(basic, trial: true);

        PlatformSubscriptionQuote quote = subscription.Quote(basic, growth, PlatformSubscriptionTerm.Monthly, 3, 10, 0, Now.AddDays(5));
        PlatformSubscriptionEvent change = subscription.Apply(quote, basic.Code, SubscriptionTestData.Actor, Now.AddDays(5));

        Assert.Equal(PlatformSubscriptionChangeTiming.Now, quote.Timing);
        Assert.False(quote.EndsTrial);
        Assert.Equal(0m, quote.ChargeNow);
        Assert.Equal(60m, quote.NextPeriodAmount);
        Assert.Equal(PlatformSubscriptionEventCodes.Changed, change.EventCode);
        Assert.Equal(PlatformSubscriptionStatus.Trialing, subscription.Status);
        Assert.Equal(growth.Id, subscription.PlatformPlanId);
    }

    // Owner, 2026-11-27: a company that buys more during its trial pays first; the trial ends when it has paid.
    [Fact]
    public void BuyingMoreDuringTheTrial_WaitsForPayment_ThenEndsTheTrial()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Started(basic, trial: true);
        DateTimeOffset when = Now.AddDays(5);

        PlatformSubscriptionQuote quote = subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 5, 10, 0, when, byCompany: true);
        PlatformSubscriptionEvent waiting = subscription.Apply(quote, basic.Code, null, when, payFirst: true);

        Assert.True(quote.EndsTrial);
        Assert.Equal(50m, quote.ChargeNow);
        Assert.Equal(PlatformSubscriptionEventCodes.ChangeAwaitingPayment, waiting.EventCode);
        Assert.Equal((PlatformSubscriptionStatus.Trialing, 3), (subscription.Status, subscription.Licences));

        PlatformSubscriptionEvent bought = subscription.ApplyPendingChange("INV-2", basic.Code, basic.Code, 1, when.AddHours(2))!;

        Assert.Equal(PlatformSubscriptionEventCodes.TrialConverted, bought.EventCode);
        Assert.Equal((PlatformSubscriptionStatus.Active, 5), (subscription.Status, subscription.Licences));
        Assert.Equal(when.AddHours(2), subscription.PeriodStartUtc);
        Assert.Equal(when.AddHours(2), subscription.TrialEndsUtc);
        Assert.True(subscription.SetupFeeCharged);
    }

    [Fact]
    public void LoweringDuringTheTrial_KeepsTheTrial_AndChargesNothing()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Started(basic, trial: true, licences: 4);

        PlatformSubscriptionQuote quote = subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 2, 10, 0, Now.AddDays(5), byCompany: true);
        subscription.Apply(quote, basic.Code, null, Now.AddDays(5), payFirst: true);

        Assert.False(quote.EndsTrial);
        Assert.Equal(0m, quote.ChargeNow);
        Assert.Equal((PlatformSubscriptionStatus.Trialing, 2), (subscription.Status, subscription.Licences));
    }

    // Owner, 2026-11-27: paying during the trial does not shorten it; the paid period starts when it ends.
    [Fact]
    public void PayingTheFirstInvoiceDuringTheTrial_StartsThePeriodWhenTheTrialEnds()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Started(basic, trial: true);
        DateTimeOffset trialEnd = subscription.TrialEndsUtc!.Value;
        subscription.FirstPeriodBilled(trialEnd, Now);

        Assert.Null(subscription.InvoicePaid("INV-1", false, Now.AddDays(3)));
        PlatformSubscriptionEvent ahead = subscription.InvoicePaid("INV-1", false, Now.AddDays(3), firstPeriod: true)!;

        Assert.Equal(PlatformSubscriptionEventCodes.PaidAhead, ahead.EventCode);
        Assert.Equal(PlatformSubscriptionStatus.Trialing, subscription.Status);
        Assert.False(subscription.MarkTrialReminderDue(trialEnd.AddDays(-1)));

        PlatformSubscriptionEvent converted = subscription.ExpireTrialIfDue(trialEnd.AddMinutes(30))!;

        Assert.Equal(PlatformSubscriptionEventCodes.TrialConverted, converted.EventCode);
        Assert.Equal(PlatformSubscriptionStatus.Active, subscription.Status);
        Assert.Equal(trialEnd, subscription.PeriodStartUtc);
        Assert.Null(subscription.PaymentDueUtc);
    }

    // Owner, 2026-11-27: waiting for payment, a company keeps full access until its invoice is due; read-only counts from then.
    [Fact]
    public void WaitingForPayment_KeepsFullAccessUntilTheInvoiceIsDue()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Started(basic, trial: true);
        DateTimeOffset trialEnd = subscription.TrialEndsUtc!.Value;
        subscription.ExpireTrialIfDue(trialEnd);
        PlatformSubscriptionAccessRules rules = new(TimeSpan.FromDays(7), null);

        Assert.Equal(PlatformSubscriptionAccess.ReadOnly, subscription.AccessAt(trialEnd.AddDays(1), rules));

        subscription.FirstPeriodBilled(trialEnd.AddDays(14), trialEnd);

        Assert.Equal(PlatformSubscriptionAccess.Full, subscription.AccessAt(trialEnd.AddDays(13), rules));
        Assert.Equal(PlatformSubscriptionAccess.ReadOnly, subscription.AccessAt(trialEnd.AddDays(15), rules));
        Assert.Equal(PlatformSubscriptionAccess.PaymentRequired, subscription.AccessAt(trialEnd.AddDays(22), rules));
        Assert.Equal(trialEnd.AddDays(14), subscription.UnpaidSinceUtc);
        Assert.Equal(trialEnd.AddDays(21), subscription.PaymentRequiredFromUtc(rules));
    }

    [Fact]
    public void TheTrialsInvoice_FollowsTheTrialsEnd_AndIsRemindedOnce()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Started(basic, trial: true);
        subscription.FirstPeriodBilled(subscription.TrialEndsUtc!.Value, Now);

        subscription.ExtendTrial(Now.AddDays(40), "Pilot", SubscriptionTestData.Actor, Now.AddDays(1));
        Assert.Equal(Now.AddDays(40), subscription.PaymentDueUtc);

        Assert.False(subscription.MarkTrialReminderDue(Now.AddDays(36)));
        Assert.True(subscription.MarkTrialReminderDue(Now.AddDays(38)));
        Assert.False(subscription.MarkTrialReminderDue(Now.AddDays(39)));

        subscription.EndTrial("Asked to start now", SubscriptionTestData.Actor, Now.AddDays(39));
        Assert.Equal((PlatformSubscriptionStatus.PendingPayment, Now.AddDays(39)), (subscription.Status, subscription.PaymentDueUtc));
    }

    [Fact]
    public void Upgrade_AppliesNow_WithTheProratedDifference()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformPlan growth = SubscriptionTestData.Published("GROWTH", SubscriptionTestData.Terms(monthly: 20m));
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);

        PlatformSubscriptionQuote quote = subscription.Quote(basic, growth, PlatformSubscriptionTerm.Monthly, 3, 10, 0, MidPeriod);
        PlatformSubscriptionEvent change = subscription.Apply(quote, basic.Code, SubscriptionTestData.Actor, MidPeriod);

        Assert.Equal(PlatformSubscriptionChangeTiming.Now, quote.Timing);
        Assert.Equal(15.48m, quote.ChargeNow);
        Assert.Equal(PlatformSubscriptionEventCodes.Changed, change.EventCode);
        Assert.Equal(growth.Current!.Id, subscription.PlanVersionId);
        Assert.Equal(Now.AddMonths(1), subscription.PeriodEndUtc);
    }

    [Fact]
    public void MoreLicences_ApplyNow_LikeV3CapacityExpansion()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);

        PlatformSubscriptionQuote quote = subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 5, 10, 0, MidPeriod);

        Assert.Equal(PlatformSubscriptionChangeTiming.Now, quote.Timing);
        Assert.Equal(10.32m, quote.ChargeNow);
        Assert.Equal(50m, quote.NextPeriodAmount);
    }

    [Theory]
    [InlineData("downgrade")]
    [InlineData("fewer")]
    [InlineData("term")]
    public void DowngradesFewerLicencesAndTermChanges_WaitForThePeriodEnd(string kind)
    {
        PlatformPlan growth = SubscriptionTestData.Published("GROWTH", SubscriptionTestData.Terms(monthly: 20m, annual: 200m));
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(growth, licences: 4);

        PlatformSubscriptionQuote quote = kind switch
        {
            "downgrade" => subscription.Quote(growth, basic, PlatformSubscriptionTerm.Monthly, 4, 10, 0, MidPeriod),
            "fewer" => subscription.Quote(growth, growth, PlatformSubscriptionTerm.Monthly, 3, 10, 0, MidPeriod),
            _ => subscription.Quote(growth, growth, PlatformSubscriptionTerm.Annual, 4, 10, 0, MidPeriod)
        };
        PlatformSubscriptionEvent scheduled = subscription.Apply(quote, growth.Code, SubscriptionTestData.Actor, MidPeriod);

        Assert.Equal(PlatformSubscriptionChangeTiming.AtPeriodEnd, quote.Timing);
        Assert.Equal(0m, quote.ChargeNow);
        Assert.Equal(Now.AddMonths(1), quote.EffectiveUtc);
        Assert.Equal(PlatformSubscriptionEventCodes.ChangeScheduled, scheduled.EventCode);
        Assert.Equal(growth.Id, subscription.PlatformPlanId);
        Assert.Equal(4, subscription.Licences);
        Assert.NotNull(subscription.ScheduledChange);

        subscription.CancelScheduledChange(SubscriptionTestData.Actor, MidPeriod);
        Assert.Null(subscription.ScheduledChange);
    }

    [Fact]
    public void Changes_RespectActiveLicences_AndRefuseNothing()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic, licences: 5);

        // Owner, 2026-11-19 (P-4): a decrease below the licences in use is scheduled; the devices are released before the renewal.
        Assert.Equal(PlatformSubscriptionChangeTiming.AtPeriodEnd, subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 3, 10, 4, MidPeriod).Timing);
        SubscriptionTestData.AssertCode("platform.subscriptions.nothing_to_change", () => subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 5, 10, 0, MidPeriod));
    }

    [Fact]
    public void NewPrice_AppliesOnlyFromTheNextPeriod()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);
        Guid firstVersion = subscription.PlanVersionId;

        basic.StartDraft(MidPeriod);
        basic.EditDraft(SubscriptionTestData.Terms(monthly: 12m), MidPeriod);
        basic.PublishDraft(SubscriptionTestData.Actor, MidPeriod);

        Assert.Equal(firstVersion, subscription.PlanVersionId);
        Assert.Null(subscription.RenewIfDue(basic, null, MidPeriod));

        PlatformSubscriptionRenewal renewal = subscription.RenewIfDue(basic, null, Now.AddMonths(1))!;

        Assert.False(renewal.Ended);
        Assert.Equal(basic.Current!.Id, subscription.PlanVersionId);
        Assert.Equal(36m, renewal.PeriodAmount);
        Assert.Equal(Now.AddMonths(1), subscription.PeriodStartUtc);
        Assert.Equal(Now.AddMonths(2), subscription.PeriodEndUtc);
    }

    [Fact]
    public void Renewal_AppliesTheScheduledChange()
    {
        PlatformPlan growth = SubscriptionTestData.Published("GROWTH", SubscriptionTestData.Terms(monthly: 20m));
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(growth, licences: 4);
        subscription.Apply(subscription.Quote(growth, basic, PlatformSubscriptionTerm.Monthly, 3, 10, 0, MidPeriod), growth.Code, SubscriptionTestData.Actor, MidPeriod);

        PlatformSubscriptionRenewal renewal = subscription.RenewIfDue(growth, basic, Now.AddMonths(1).AddHours(1))!;

        Assert.Equal(basic.Id, subscription.PlatformPlanId);
        Assert.Equal(3, subscription.Licences);
        Assert.Null(subscription.ScheduledChange);
        Assert.Equal(30m, renewal.PeriodAmount);
    }

    [Fact]
    public void Renewal_CatchesUpMissedPeriods()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);

        subscription.RenewIfDue(basic, null, Now.AddMonths(3).AddDays(2));

        Assert.Equal(Now.AddMonths(3), subscription.PeriodStartUtc);
        Assert.Equal(Now.AddMonths(4), subscription.PeriodEndUtc);
    }

    [Fact]
    public void Cancellation_WaitsForThePeriodEnd_AndCanBeResumed()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);

        subscription.RequestCancellation("Closing the warehouse", null, MidPeriod);
        Assert.Equal(PlatformSubscriptionStatus.Active, subscription.Status);
        Assert.True(subscription.CancelAtPeriodEnd);
        SubscriptionTestData.AssertCode("platform.subscriptions.cancellation_already_requested", () => subscription.RequestCancellation("Again", null, MidPeriod));

        subscription.Resume(SubscriptionTestData.Actor, MidPeriod);
        Assert.False(subscription.CancelAtPeriodEnd);

        subscription.RequestCancellation("Closing for real", null, MidPeriod);
        PlatformSubscriptionRenewal renewal = subscription.RenewIfDue(basic, null, Now.AddMonths(1))!;

        Assert.True(renewal.Ended);
        Assert.Equal(PlatformSubscriptionStatus.Ended, subscription.Status);
        Assert.Equal(PlatformSubscriptionEndReason.Cancelled, subscription.EndReason);
        Assert.Equal(Now.AddMonths(1), subscription.EndedUtc);
    }

    // Owner, 2026-11-26: cancelled while blocked for non-payment, it still ends on its end date; blocked and not cancelled, it waits (no new period).
    [Fact]
    public void Cancelled_WhileBlocked_EndsAtThePeriodEnd_ButABlockAloneHoldsThePeriod()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription cancelled = SubscriptionTestData.Active(basic);
        cancelled.RequestCancellation("Closing", null, MidPeriod);
        Assert.NotNull(cancelled.BlockForNonPayment("INV-2026-000005", MidPeriod.AddDays(1)));
        Assert.False(cancelled.IsRenewalDue(MidPeriod.AddDays(2)));

        PlatformSubscriptionRenewal renewal = cancelled.RenewIfDue(basic, null, Now.AddMonths(1).AddDays(20))!;
        Assert.True(renewal.Ended);
        Assert.Equal((PlatformSubscriptionStatus.Ended, PlatformSubscriptionEndReason.Cancelled, (DateTimeOffset?)Now.AddMonths(1)),
            (cancelled.Status, cancelled.EndReason, cancelled.EndedUtc));

        PlatformSubscription held = SubscriptionTestData.Active(basic);
        Assert.NotNull(held.BlockForNonPayment("INV-2026-000006", MidPeriod));
        Assert.False(held.IsRenewalDue(Now.AddMonths(3)));
        Assert.Null(held.RenewIfDue(basic, null, Now.AddMonths(3)));
        Assert.Equal(PlatformSubscriptionStatus.BlockedForNonPayment, held.Status);
    }

    [Fact]
    public void CancellingATrial_EndsItAtOnce()
    {
        PlatformSubscription subscription = SubscriptionTestData.Started(SubscriptionTestData.Published(), trial: true);

        subscription.RequestCancellation("Not a fit", null, Now.AddDays(2));

        Assert.Equal(PlatformSubscriptionStatus.Ended, subscription.Status);
        Assert.False(subscription.IsCurrent);
    }

    [Fact]
    public void EndNow_NeedsAReason_AndIsFinal()
    {
        PlatformSubscription subscription = SubscriptionTestData.Active(SubscriptionTestData.Published());

        subscription.EndNow("Fraud", SubscriptionTestData.Actor, MidPeriod);

        Assert.Equal(PlatformSubscriptionEndReason.EndedByStaff, subscription.EndReason);
        SubscriptionTestData.AssertCode("platform.subscriptions.ended", () => subscription.EndNow("Again", SubscriptionTestData.Actor, MidPeriod));
        SubscriptionTestData.AssertCode("platform.subscriptions.ended", () => subscription.Resume(null, MidPeriod));
    }

    [Fact]
    public void TenantStatus_SuspendsRestoresAndEnds_Idempotently()
    {
        PlatformSubscription subscription = SubscriptionTestData.Active(SubscriptionTestData.Published());

        Assert.NotNull(subscription.SuspendWithTenant(MidPeriod));
        Assert.Null(subscription.SuspendWithTenant(MidPeriod));
        Assert.Equal(PlatformSubscriptionStatus.Suspended, subscription.Status);
        Assert.False(subscription.IsRenewalDue(Now.AddMonths(2)));
        SubscriptionTestData.AssertCode("platform.subscriptions.not_allowed_in_status", () => subscription.RequestCancellation("No", null, MidPeriod));

        Assert.NotNull(subscription.RestoreWithTenant(MidPeriod));
        Assert.Null(subscription.RestoreWithTenant(MidPeriod));
        Assert.Equal(PlatformSubscriptionStatus.Active, subscription.Status);

        Assert.NotNull(subscription.EndWithTenant(MidPeriod));
        Assert.Null(subscription.EndWithTenant(MidPeriod));
        Assert.Equal(PlatformSubscriptionEndReason.TenantClosed, subscription.EndReason);
    }

    [Fact]
    public void Access_FollowsTheStatus_WithAReadOnlyGraceWhenUnpaid()
    {
        PlatformSubscriptionAccessRules grace = new(TimeSpan.FromDays(7), TimeSpan.FromDays(7));
        PlatformPlan basic = SubscriptionTestData.Published();

        Assert.Equal(PlatformSubscriptionAccess.Full, SubscriptionTestData.Started(basic, trial: true).AccessAt(Now, grace));
        Assert.Equal(PlatformSubscriptionAccess.Full, SubscriptionTestData.Active(basic).AccessAt(Now, grace));

        PlatformSubscription unpaid = SubscriptionTestData.Started(basic);
        Assert.Equal(PlatformSubscriptionAccess.ReadOnly, unpaid.AccessAt(Now.AddDays(6), grace));
        Assert.Equal(PlatformSubscriptionAccess.PaymentRequired, unpaid.AccessAt(Now.AddDays(7), grace));

        PlatformSubscription suspended = SubscriptionTestData.Active(basic);
        suspended.SuspendWithTenant(Now);
        Assert.Equal(PlatformSubscriptionAccess.None, suspended.AccessAt(Now, grace));
    }

    // Owner, 2026-12-10: the newest version's modules and limits now, the price at renewal; never when it takes something away.
    [Fact]
    public void NewestVersionNow_GivesItsModulesAndLimits_KeepsThePriceUntilRenewal()
    {
        PlatformPlan business = SubscriptionTestData.Published(terms: SubscriptionTestData.Terms(features: PlatformPlanFeature.HomeDelivery));
        PlatformSubscription subscription = SubscriptionTestData.Active(business);
        Guid first = subscription.PlanVersionId;
        Assert.Equal(PlatformSubscriptionErrors.AlreadyNewestVersion, subscription.NewestVersionRefusal(business));

        business.StartDraft(MidPeriod);
        business.EditDraft(SubscriptionTestData.Terms(monthly: 12m, maxDevices: 20, features: new[] { PlatformPlanFeature.HomeDelivery, PlatformPlanFeature.DoorPickup }), MidPeriod);
        PlatformPlanVersion newest = business.PublishDraft(SubscriptionTestData.Actor, MidPeriod);

        Assert.Null(subscription.NewestVersionRefusal(business));
        SubscriptionTestData.AssertCode("platform.subscriptions.reason_required", () => subscription.MoveToNewestVersion(business, " ", SubscriptionTestData.Actor, MidPeriod));
        PlatformSubscriptionEvent moved = subscription.MoveToNewestVersion(business, "Training company needs door pickup", SubscriptionTestData.Actor, MidPeriod);

        Assert.Equal(PlatformSubscriptionEventCodes.MovedToNewestVersion, moved.EventCode);
        Assert.Equal(first, subscription.PlanVersionId);
        Assert.Equal(newest.Id, subscription.EntitledVersionId);
        Assert.Equal(PlatformSubscriptionErrors.AlreadyNewestVersion, subscription.NewestVersionRefusal(business));
        SubscriptionTestData.AssertCode("platform.subscriptions.already_newest_version", () => subscription.MoveToNewestVersion(business, "again", SubscriptionTestData.Actor, MidPeriod));

        // Renewal moves the price too, and the early move is over.
        subscription.RenewIfDue(business, null, Now.AddMonths(1));
        Assert.Equal(newest.Id, subscription.PlanVersionId);
        Assert.Null(subscription.ModulesVersionId);
        Assert.Equal(newest.Id, subscription.EntitledVersionId);
    }

    [Fact]
    public void NewestVersionNow_IsRefused_WhenItRemovesAModuleOrLowersALimit()
    {
        PlatformPlan business = SubscriptionTestData.Published(terms: SubscriptionTestData.Terms(features: PlatformPlanFeature.HomeDelivery));
        PlatformSubscription subscription = SubscriptionTestData.Active(business);

        business.StartDraft(MidPeriod);
        business.EditDraft(SubscriptionTestData.Terms(features: PlatformPlanFeature.DoorPickup), MidPeriod);
        business.PublishDraft(SubscriptionTestData.Actor, MidPeriod);
        Assert.Equal(PlatformSubscriptionErrors.NewestVersionTakesAway, subscription.NewestVersionRefusal(business));

        business.StartDraft(MidPeriod);
        business.EditDraft(SubscriptionTestData.Terms(maxDevices: 5, features: new[] { PlatformPlanFeature.HomeDelivery, PlatformPlanFeature.DoorPickup }), MidPeriod);
        business.PublishDraft(SubscriptionTestData.Actor, MidPeriod);
        Assert.Equal(PlatformSubscriptionErrors.NewestVersionTakesAway, subscription.NewestVersionRefusal(business));
        SubscriptionTestData.AssertCode("platform.subscriptions.newest_version_takes_away", () => subscription.MoveToNewestVersion(business, "why", SubscriptionTestData.Actor, MidPeriod));
    }

    [Fact]
    public void NewestVersionNow_EndsWhenTheCompanyMovesToAnotherPlan()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformPlan growth = SubscriptionTestData.Published("GROWTH", SubscriptionTestData.Terms(monthly: 20m));
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);
        basic.StartDraft(MidPeriod);
        basic.EditDraft(SubscriptionTestData.Terms(features: PlatformPlanFeature.DoorPickup), MidPeriod);
        basic.PublishDraft(SubscriptionTestData.Actor, MidPeriod);
        subscription.MoveToNewestVersion(basic, "why", SubscriptionTestData.Actor, MidPeriod);
        Assert.NotNull(subscription.ModulesVersionId);

        PlatformSubscriptionQuote quote = subscription.Quote(basic, growth, PlatformSubscriptionTerm.Monthly, 3, 10, 0, MidPeriod);
        subscription.Apply(quote, basic.Code, SubscriptionTestData.Actor, MidPeriod);

        Assert.Equal(growth.Id, subscription.PlatformPlanId);
        Assert.Null(subscription.ModulesVersionId);
        Assert.Equal(growth.Current!.Id, subscription.EntitledVersionId);
    }
}
