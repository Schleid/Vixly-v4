using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;
using Xunit;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformTenantStandingTests.cs
//
// PURPOSE:
// Tests where a company stands: its account first, then its subscription (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Cover every account status and the subscription states of an open account
//
// IMPORTANT NOTES:
// - Pure rule; no database
// =========================================================
public sealed class PlatformTenantStandingTests
{
    [Theory]
    [InlineData(PlatformTenantStatus.Banned, PlatformSubscriptionStatus.BlockedForNonPayment, true, PlatformTenantStanding.Banned)]
    [InlineData(PlatformTenantStatus.Deactivated, null, true, PlatformTenantStanding.Deactivated)]
    [InlineData(PlatformTenantStatus.Suspended, PlatformSubscriptionStatus.Suspended, true, PlatformTenantStanding.Suspended)]
    [InlineData(PlatformTenantStatus.Draft, null, false, PlatformTenantStanding.Draft)]
    [InlineData(PlatformTenantStatus.PendingActivation, null, false, PlatformTenantStanding.PendingActivation)]
    [InlineData(PlatformTenantStatus.Active, PlatformSubscriptionStatus.BlockedForNonPayment, true, PlatformTenantStanding.BlockedForNonPayment)]
    [InlineData(PlatformTenantStatus.Active, PlatformSubscriptionStatus.PastDue, true, PlatformTenantStanding.PastDue)]
    [InlineData(PlatformTenantStatus.Active, PlatformSubscriptionStatus.PendingPayment, true, PlatformTenantStanding.PendingPayment)]
    [InlineData(PlatformTenantStatus.Active, PlatformSubscriptionStatus.Trialing, true, PlatformTenantStanding.Trialing)]
    [InlineData(PlatformTenantStatus.Active, PlatformSubscriptionStatus.Active, true, PlatformTenantStanding.Active)]
    [InlineData(PlatformTenantStatus.Active, null, true, PlatformTenantStanding.SubscriptionEnded)]
    [InlineData(PlatformTenantStatus.Active, null, false, PlatformTenantStanding.Active)]
    public void Standing_PutsTheAccountFirst_ThenTheSubscription(PlatformTenantStatus account, PlatformSubscriptionStatus? current, bool had, PlatformTenantStanding expected)
    {
        Assert.Equal(expected, PlatformTenantStandings.Of(account, current, had));
    }

    [Fact]
    public void TheFilter_OffersEveryStanding_Once()
    {
        Assert.Equal(Enum.GetValues<PlatformTenantStanding>().Order(), PlatformTenantStandings.All.Order());
    }
}
