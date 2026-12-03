using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsCollectionRouteDomainTests.cs
//
// PURPOSE:
// Proves door pickup on routes (door pickup design 2026-12-01, step 3, sections 4.6, 4.7, 4.9 and 5).
//
// RESPONSIBILITIES:
// - A pickup stop: picked up with the pieces taken, or missed with a reason; never recorded as a delivery
// - The request: scheduled, taken off a route, picked up, missed, received, withdrawn; what it costs then
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsCollectionRouteDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid User = Guid.NewGuid();

    private static OperationsCollectionRequest Request(OperationsCollectionFee fee = OperationsCollectionFee.PerPiece, decimal amount = 5m, int? freeFrom = 4, decimal? missed = 10m, int pieces = 2)
    {
        OperationsCollectionArea area = OperationsCollectionArea.Create(Tenant, new OperationsCollectionAreaTerms("Broward", Guid.NewGuid(), new[] { "333*" }, Array.Empty<string>(),
            OperationsCollectionWeekdays.Tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0), 1, new TimeOnly(17, 0), null, fee, amount, freeFrom, missed), Now);
        return OperationsCollectionRequest.Book(Tenant, "PU26000001", Guid.NewGuid(), Guid.NewGuid(), area, new DateOnly(2026, 12, 8), new TimeOnly(10, 0),
            OperationsPostalAddress.Create("12 Palm Street", null, "Hollywood", "FL", "33312", "US"), "+1 954 555 0100", pieces, null, "Boxes", null, null, null, Now);
    }

    [Fact]
    public void APickupStop_IsPickedUpOrMissed_NeverDelivered()
    {
        OperationsCollectionRequest request = Request();
        OperationsDeliveryStop stop = OperationsDeliveryStop.CreatePickup(Tenant, Guid.NewGuid(), request, 1, Now);

        Assert.True(stop.IsPickup);
        Assert.Equal((request.ShipmentId, request.Id, 2), (stop.ShipmentId, stop.CollectionRequestId!.Value, stop.ParcelCount));
        Assert.Equal(OperationsDeliveryErrors.StopKindWrong,
            Assert.Throws<DomainException>(() => stop.Deliver("Ana", null, null, null, null, false, false, 0m, User, Now)).Error);
        Assert.Equal(OperationsDeliveryErrors.StopKindWrong, Assert.Throws<DomainException>(() => stop.Fail("not_home", null, User, Now)).Error);
        Assert.Equal(OperationsDeliveryErrors.ReceiverRequired, Assert.Throws<DomainException>(() => stop.PickUp(" ", 2, null, null, false, User, Now)).Error);
        Assert.Equal(OperationsCollectionErrors.PiecesInvalid, Assert.Throws<DomainException>(() => stop.PickUp("Ana", 0, null, null, false, User, Now)).Error);
        Assert.Equal(OperationsDeliveryErrors.ReasonRequired, Assert.Throws<DomainException>(() => stop.Miss("not_home", null, User, Now)).Error);
        Assert.Equal(OperationsDeliveryErrors.ReasonRequired, Assert.Throws<DomainException>(() => stop.Miss("other", null, User, Now)).Error);

        stop.PickUp("Ana Pierre", 3, null, null, false, User, Now);
        Assert.Equal((OperationsStopStatus.Delivered, 3, "Ana Pierre"), (stop.Status, stop.PiecesTaken!.Value, stop.ReceiverName));
        Assert.Equal(OperationsDeliveryErrors.StopDone, Assert.Throws<DomainException>(() => stop.Miss("refused", null, User, Now)).Error);

        OperationsDeliveryStop delivery = OperationsDeliveryStop.Create(Tenant, Guid.NewGuid(), Guid.NewGuid(), 1, 1, Now);
        Assert.Equal(OperationsDeliveryErrors.StopKindWrong, Assert.Throws<DomainException>(() => delivery.PickUp("Ana", 1, null, null, false, User, Now)).Error);
    }

    [Fact]
    public void TheRequest_FollowsItsRoute_AndOwesForWhatWasTaken()
    {
        OperationsCollectionRequest request = Request();
        Guid route = Guid.NewGuid();

        Assert.True(request.Pending);
        Assert.Equal(OperationsCollectionErrors.NotScheduled, Assert.Throws<DomainException>(() => request.PickedUp(2, Now)).Error);
        request.Schedule(route, Now);
        Assert.Equal((OperationsCollectionStatus.Scheduled, route), (request.Status, request.RouteId!.Value));
        Assert.Equal(OperationsCollectionErrors.NotRequested, Assert.Throws<DomainException>(() => request.Cancel("Too late", false, Now)).Error);

        // Taken off the route: requested again.
        request.Unschedule(Now);
        Assert.Equal((OperationsCollectionStatus.Requested, (Guid?)null), (request.Status, request.RouteId));
        request.Schedule(route, Now);

        // Three pieces taken at 5.00 each (free from 4): 15.00 owed; nothing before.
        Assert.Equal(0m, request.ChargeDue);
        request.PickedUp(3, Now);
        Assert.Equal(15m, request.ChargeDue);
        Assert.True(request.Pending);
        Assert.Equal(OperationsCollectionErrors.NotScheduled, Assert.Throws<DomainException>(() => request.Missed("refused", null, Now)).Error);

        request.Receive(User, Now);
        Assert.Equal((OperationsCollectionStatus.Received, false), (request.Status, request.Pending));
        Assert.Equal(15m, request.ChargeDue);
        Assert.Equal(OperationsCollectionErrors.NotPickedUp, Assert.Throws<DomainException>(() => request.Receive(User, Now)).Error);

        Guid invoice = Guid.NewGuid();
        request.Billed(invoice, Now);
        Assert.Equal(invoice, request.InvoiceId);
    }

    [Fact]
    public void AMissedPickup_OwesTheMissedFee_OnlyWhenTheCustomerMissedIt()
    {
        OperationsCollectionRequest notReady = Request();
        notReady.Schedule(Guid.NewGuid(), Now);
        notReady.Missed("not_ready", "Boxes still open", Now);
        Assert.Equal((OperationsCollectionStatus.Missed, 10m, false), (notReady.Status, notReady.ChargeDue, notReady.Pending));

        OperationsCollectionRequest wrong = Request();
        wrong.Schedule(Guid.NewGuid(), Now);
        wrong.Missed("address_wrong", null, Now);
        Assert.Equal(0m, wrong.ChargeDue);
        OperationsCollectionRequest other = Request();
        other.Schedule(Guid.NewGuid(), Now);
        Assert.Equal(OperationsCollectionErrors.ReasonRequired, Assert.Throws<DomainException>(() => other.Missed("not_home", null, Now)).Error);
    }

    [Fact]
    public void WithoutThePlan_ARequestOnNoRoute_IsWithdrawn()
    {
        OperationsCollectionRequest request = Request();
        request.Withdraw(Now);
        Assert.Equal((OperationsCollectionStatus.Cancelled, true, false), (request.Status, request.Withdrawn, request.Pending));

        OperationsCollectionRequest scheduled = Request();
        scheduled.Schedule(Guid.NewGuid(), Now);
        Assert.Equal(OperationsCollectionErrors.NotRequested, Assert.Throws<DomainException>(() => scheduled.Withdraw(Now)).Error);
    }
}
