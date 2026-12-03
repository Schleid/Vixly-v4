using Vixly.Platform.Domain.Subscriptions;

namespace Vixly.Platform.Domain.Tests;

// =========================================================
// FILE: PlatformPlanAndLicencesTests.cs
//
// PURPOSE:
// Proves the plan and licence rules agreed with the owner on 2026-11-19 (P-2 to P-5, P-10, P-11).
//
// RESPONSIBILITIES:
// - A company's change charged now waits for its invoice; paid, it applies; unpaid, it lapses
// - A scheduled decrease is accepted while devices still hold a licence, and dropped at renewal if they still do
// - Above the limit at renewal: licences not in use are dropped, those in use are billed
// - The over-limit notices: at once, then 14 and 3 days before the renewal, once each
//
// IMPORTANT NOTES:
// - Tests assert codes, never text (L-1)
// =========================================================
public sealed class PlatformPlanAndLicencesTests
{
    private static readonly DateTimeOffset Now = SubscriptionTestData.Now;

    private static readonly DateTimeOffset MidPeriod = new(2026, 10, 16, 15, 0, 0, TimeSpan.Zero);

    [Fact]
    public void PaidFirst_MoreLicences_WaitForTheInvoice_ThenApply()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);

        PlatformSubscriptionQuote quote = subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 5, 10, 3, MidPeriod);
        PlatformSubscriptionEvent waiting = subscription.Apply(quote, basic.Code, null, MidPeriod, payFirst: true);

        Assert.Equal(PlatformSubscriptionEventCodes.ChangeAwaitingPayment, waiting.EventCode);
        Assert.Equal(3, subscription.Licences);
        Assert.Equal(5, subscription.PendingChange!.TargetLicences);
        SubscriptionTestData.AssertCode("platform.subscriptions.change_awaiting_payment",
            () => subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 6, 10, 3, MidPeriod));

        PlatformSubscriptionEvent applied = subscription.ApplyPendingChange("INV-1", basic.Code, basic.Code, basic.Current!.Number, MidPeriod.AddHours(2))!;

        Assert.Equal(PlatformSubscriptionEventCodes.Changed, applied.EventCode);
        Assert.Equal(5, subscription.Licences);
        Assert.Null(subscription.PendingChange);
        Assert.Equal("0", applied.Arguments!["charge"]);
    }

    [Fact]
    public void PaidFirst_UnpaidChange_Lapses_AndChangesNothing()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformPlan growth = SubscriptionTestData.Published("GROWTH", SubscriptionTestData.Terms(monthly: 20m));
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);

        subscription.Apply(subscription.Quote(basic, growth, PlatformSubscriptionTerm.Monthly, 3, 10, 3, MidPeriod), basic.Code, null, MidPeriod, payFirst: true);
        PlatformSubscriptionEvent lapsed = subscription.LapsePendingChange("INV-2", MidPeriod.AddDays(7))!;

        Assert.Equal(PlatformSubscriptionEventCodes.PendingChangeLapsed, lapsed.EventCode);
        Assert.Equal(basic.Id, subscription.PlatformPlanId);
        Assert.Null(subscription.PendingChange);
        Assert.Null(subscription.ApplyPendingChange("INV-2", basic.Code, growth.Code, 1, MidPeriod.AddDays(8)));
    }

    [Fact]
    public void StaffChange_StillAppliesAtOnce()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic);

        PlatformSubscriptionEvent change = subscription.Apply(subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 5, 10, 3, MidPeriod), basic.Code, SubscriptionTestData.Actor, MidPeriod);

        Assert.Equal(PlatformSubscriptionEventCodes.Changed, change.EventCode);
        Assert.Equal(5, subscription.Licences);
    }

    [Fact]
    public void ScheduledDecrease_IsAccepted_WhileDevicesStillHoldALicence()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic, licences: 6);

        PlatformSubscriptionQuote quote = subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 3, 10, 6, MidPeriod);

        Assert.Equal(PlatformSubscriptionChangeTiming.AtPeriodEnd, quote.Timing);
        SubscriptionTestData.AssertCode("platform.subscriptions.above_limit",
            () => subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 11, 10, 6, MidPeriod));
    }

    [Fact]
    public void Renewal_DropsTheDecrease_WhenTooManyDevicesStillHoldALicence()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic, licences: 6);
        subscription.Apply(subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 3, 10, 6, MidPeriod), basic.Code, null, MidPeriod, payFirst: true);

        PlatformSubscriptionRenewal renewal = subscription.RenewIfDue(basic, basic, Now.AddMonths(1).AddHours(1), seatsInUse: 5, licenceLimit: 10)!;

        Assert.Equal(PlatformSubscriptionEventCodes.ScheduledChangeDropped, renewal.ChangeDropped!.EventCode);
        Assert.Equal(6, subscription.Licences);
        Assert.Null(subscription.ScheduledChange);
        Assert.Null(renewal.TrueUp);
    }

    [Fact]
    public void Renewal_AppliesTheDecrease_WhenTheDevicesWereReleased()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic, licences: 6);
        subscription.Apply(subscription.Quote(basic, basic, PlatformSubscriptionTerm.Monthly, 3, 10, 6, MidPeriod), basic.Code, null, MidPeriod, payFirst: true);

        PlatformSubscriptionRenewal renewal = subscription.RenewIfDue(basic, basic, Now.AddMonths(1).AddHours(1), seatsInUse: 3, licenceLimit: 10)!;

        Assert.Null(renewal.ChangeDropped);
        Assert.Equal(3, subscription.Licences);
    }

    [Theory]
    [InlineData(8, 8)]
    [InlineData(6, 6)]
    [InlineData(4, 5)]
    public void Renewal_AboveTheLimit_KeepsTheLicencesInUse_AndDropsTheRest(int inUse, int expected)
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic, licences: 8);

        PlatformSubscriptionRenewal renewal = subscription.RenewIfDue(basic, null, Now.AddMonths(1), inUse, 5)!;

        Assert.Equal(PlatformSubscriptionEventCodes.LicencesTrueUp, renewal.TrueUp!.EventCode);
        Assert.Equal(expected, subscription.Licences);
        Assert.Equal(expected * 10m, renewal.PeriodAmount);
    }

    [Fact]
    public void Renewal_WithinTheLimit_ChangesNoLicences()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic, licences: 4);

        PlatformSubscriptionRenewal renewal = subscription.RenewIfDue(basic, null, Now.AddMonths(1), 4, 10)!;

        Assert.Null(renewal.TrueUp);
        Assert.Equal(4, subscription.Licences);
    }

    [Fact]
    public void OverLimitNotices_AtOnce_Then14And3DaysBefore_OnceEach()
    {
        PlatformPlan basic = SubscriptionTestData.Published();
        PlatformSubscription subscription = SubscriptionTestData.Active(basic, licences: 8);
        DateTimeOffset renews = subscription.PeriodEndUtc!.Value;

        Assert.Null(subscription.MarkLicenceNoticeDue(5, 5, renews.AddDays(-20)));
        Assert.Equal(1, subscription.MarkLicenceNoticeDue(8, 5, renews.AddDays(-20)));
        Assert.Null(subscription.MarkLicenceNoticeDue(8, 5, renews.AddDays(-19)));
        Assert.Equal(2, subscription.MarkLicenceNoticeDue(8, 5, renews.AddDays(-14)));
        Assert.Null(subscription.MarkLicenceNoticeDue(8, 5, renews.AddDays(-10)));
        Assert.Equal(3, subscription.MarkLicenceNoticeDue(8, 5, renews.AddDays(-3)));
        Assert.Null(subscription.MarkLicenceNoticeDue(8, 5, renews.AddDays(-1)));
    }
}
