using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Settings;
using Vixly.Operations.Domain.Texts;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsDriverNearbyDomainTests.cs
//
// PURPOSE:
// Proves the "driver is N minutes away" rules (driver and customer apps design 2026-12-10, section 4.3; A-13, A-14).
//
// RESPONSIBILITIES:
// - The company's choice: on by default at 5 minutes by email; 2 to 30 minutes; text and both turn on the text notice
// - A stop is marked nearby once; road checks are counted
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsDriverNearbyDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 0, 0, TimeSpan.Zero);

    [Fact]
    public void TheCompanysChoice_StartsOnAt5MinutesByEmail_AndTextTurnsOnTheTextNotice()
    {
        OperationsTenantSettings settings = OperationsTenantSettings.CreateDefault(Guid.NewGuid(), Now);
        Assert.True(settings.DriverNearby);
        Assert.Equal(5, settings.DriverNearbyMinutes);
        Assert.Equal(OperationsDriverNearbyChannel.Email, settings.DriverNearbyChannel);

        settings.ChangeDriverNearby(true, 10, OperationsDriverNearbyChannel.Both, Now);
        Assert.True(settings.TextNotices.HasFlag(OperationsTextNotices.DriverNearby));
        Assert.Equal(OperationsDriverNearbyChannel.Both, settings.DriverNearbyChannel);

        settings.ChangeDriverNearby(false, 2, OperationsDriverNearbyChannel.Email, Now);
        Assert.False(settings.TextNotices.HasFlag(OperationsTextNotices.DriverNearby));
        Assert.False(settings.DriverNearby);

        settings.ChangeTextNotices(OperationsTextNotices.DriverNearby, Now);
        Assert.Equal(OperationsDriverNearbyChannel.Text, settings.DriverNearbyChannel);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(31)]
    public void Minutes_OutsideTwoToThirty_AreRefused(int minutes)
    {
        OperationsTenantSettings settings = OperationsTenantSettings.CreateDefault(Guid.NewGuid(), Now);
        Assert.Equal(OperationsDeliveryErrors.SettingsInvalid,
            Assert.Throws<DomainException>(() => settings.ChangeDriverNearby(true, minutes, OperationsDriverNearbyChannel.Email, Now)).Error);
    }

    [Fact]
    public void AStop_IsMarkedNearbyOnce_AndCountsItsRoadChecks()
    {
        OperationsDeliveryStop stop = OperationsDeliveryStop.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, 1, Now);

        stop.RoadChecked(7, Now);
        stop.RoadChecked(null, Now.AddMinutes(3));
        stop.Nearby(4, Now.AddMinutes(4));
        stop.Nearby(1, Now.AddMinutes(6));

        Assert.Equal(2, stop.RoadChecks);
        Assert.Equal(7, stop.RoadMinutes);
        Assert.True(stop.NearbySent);
        Assert.Equal(4, stop.NearbyMinutes);
        Assert.Equal(Now.AddMinutes(4), stop.NearbyUtc);
    }
}
