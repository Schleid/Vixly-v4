using Vixly.Operations.Application.Delivery;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Delivery;

namespace Vixly.Operations.Application.Tests;

// =========================================================
// FILE: OperationsArrivalEstimatesTests.cs
//
// PURPOSE:
// Proves the minutes away of the "driver nearby" notice (driver and customer apps design 2026-12-10, section 4.3).
//
// RESPONSIBILITIES:
// - The straight-line estimate at a town speed; a recent road time wins, less the minutes since
//
// IMPORTANT NOTES:
// - Pure; no database, no map service
// =========================================================
public sealed class OperationsArrivalEstimatesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 0, 0, TimeSpan.Zero);

    private static readonly OperationsGeoPoint Stop = new(25.7617m, -80.1918m);

    [Fact]
    public void Straight_IsTheDistanceAtATownSpeed()
    {
        // About 5 km north: 5 km x 1.3 at 30 km/h is 13 minutes.
        Assert.InRange(OperationsArrivalEstimates.StraightMinutes(new OperationsGeoPoint(25.8067m, -80.1918m), Stop), 12, 14);
        Assert.Equal(0, OperationsArrivalEstimates.StraightMinutes(Stop, Stop));
    }

    [Fact]
    public void ARecentRoadTime_Wins_LessTheMinutesSince_ThenTheStraightLineAgain()
    {
        OperationsDeliveryStop stop = OperationsDeliveryStop.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, 1, Now);
        OperationsGeoPoint here = new(25.8067m, -80.1918m);
        stop.RoadChecked(20, Now);

        Assert.Equal(20, OperationsArrivalEstimates.Minutes(stop, here, Stop, Now));
        Assert.Equal(18, OperationsArrivalEstimates.Minutes(stop, here, Stop, Now.AddMinutes(2)));
        Assert.Equal(OperationsArrivalEstimates.StraightMinutes(here, Stop), OperationsArrivalEstimates.Minutes(stop, here, Stop, Now.AddMinutes(6)));
    }
}
