using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsCollectionRequestDomainTests.cs
//
// PURPOSE:
// Proves the door pickup request rules (door pickup design 2026-12-01, step 2).
//
// RESPONSIBILITIES:
// - The fee is fixed at booking: per pickup, per piece, free from a number of pieces
// - What is refused when booking; moving and cancelling only while requested
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsCollectionRequestDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly OperationsPostalAddress Address = OperationsPostalAddress.Create("12 Palm Street", null, "Fort Lauderdale", "FL", "33301", "US");

    private static OperationsCollectionArea Area(OperationsCollectionFee fee, decimal amount, int? freeFrom) =>
        OperationsCollectionArea.Create(Tenant, new OperationsCollectionAreaTerms("Broward", Guid.NewGuid(), new[] { "333*" }, Array.Empty<string>(),
            OperationsCollectionWeekdays.Tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0), 1, new TimeOnly(17, 0), null, fee, amount, freeFrom, 25m), Now);

    private static OperationsCollectionRequest Book(OperationsCollectionArea area, int pieces = 2, string? contents = "Household goods", string? phone = "+1 954 555 0100",
        TimeOnly? ready = null, decimal? weight = null) =>
        OperationsCollectionRequest.Book(Tenant, "PU-2026-000001", Guid.NewGuid(), Guid.NewGuid(), area, new DateOnly(2026, 12, 8), ready ?? new TimeOnly(8, 0), Address, phone,
            pieces, weight, contents, null, null, Guid.NewGuid(), Now);

    [Fact]
    public void TheFee_IsFixedAtBooking()
    {
        OperationsCollectionArea perPickup = Area(OperationsCollectionFee.PerPickup, 15m, 3);
        OperationsCollectionRequest two = Book(perPickup);
        Assert.Equal(15m, two.FeeFor(2));
        Assert.Equal(0m, two.FeeFor(3));

        OperationsCollectionRequest perPiece = Book(Area(OperationsCollectionFee.PerPiece, 4m, null), pieces: 5);
        Assert.Equal(20m, perPiece.FeeFor(5));
        Assert.Equal(0m, Book(Area(OperationsCollectionFee.Free, 0m, null)).FeeFor(10));

        // Ready before the window starts: the window's start is kept; the missed fee is a snapshot too.
        Assert.Equal(new TimeOnly(9, 0), two.ReadyFrom);
        Assert.Equal(25m, two.MissedFee);
        Assert.Equal(OperationsCollectionStatus.Requested, two.Status);
    }

    [Fact]
    public void WhatIsRefused_SaysWhy()
    {
        OperationsCollectionArea area = Area(OperationsCollectionFee.PerPickup, 15m, null);
        Assert.Equal(OperationsCollectionErrors.PiecesInvalid, Assert.Throws<DomainException>(() => Book(area, pieces: 0)).Error);
        Assert.Equal(OperationsCollectionErrors.PiecesInvalid, Assert.Throws<DomainException>(() => Book(area, pieces: 201)).Error);
        Assert.Equal(OperationsCollectionErrors.WeightInvalid, Assert.Throws<DomainException>(() => Book(area, weight: 0m)).Error);
        Assert.Equal(OperationsCollectionErrors.ContentsRequired, Assert.Throws<DomainException>(() => Book(area, contents: " ")).Error);
        Assert.Equal(OperationsCollectionErrors.PhoneRequired, Assert.Throws<DomainException>(() => Book(area, phone: null)).Error);
        Assert.Equal(OperationsCollectionErrors.ReadyInvalid, Assert.Throws<DomainException>(() => Book(area, ready: new TimeOnly(17, 0))).Error);
    }

    [Fact]
    public void MovingAndCancelling_OnlyWhileRequested()
    {
        OperationsCollectionRequest request = Book(Area(OperationsCollectionFee.Free, 0m, null));
        request.Move(new DateOnly(2026, 12, 15), Now);
        Assert.Equal(new DateOnly(2026, 12, 15), request.PickupDate);

        // Staff give a reason; a customer need not.
        Assert.Equal(OperationsCollectionErrors.ReasonRequired, Assert.Throws<DomainException>(() => request.Cancel(" ", false, Now)).Error);
        request.Cancel(null, true, Now);
        Assert.Equal((OperationsCollectionStatus.Cancelled, true), (request.Status, request.CancelledByCustomer));
        Assert.Equal(OperationsCollectionErrors.NotRequested, Assert.Throws<DomainException>(() => request.Move(new DateOnly(2026, 12, 22), Now)).Error);
        Assert.Equal(OperationsCollectionErrors.NotRequested, Assert.Throws<DomainException>(() => request.Cancel("Again", false, Now)).Error);
    }

    // Owner, 2026-12-02 (4.0.310): the pieces by kind add up to the pieces; the fee paid at the door only once picked up.
    [Fact]
    public void PiecesByKind_AddUp_AndTheDoorPayment_FollowsThePickup()
    {
        OperationsCollectionRequest request = Book(Area(OperationsCollectionFee.PerPickup, 15m, null), pieces: 3);
        Guid barrel = Guid.NewGuid();
        Guid box = Guid.NewGuid();
        request.DescribePieces(new[] { new OperationsCollectionPieceKind(barrel, "Barrel", 1), new OperationsCollectionPieceKind(box, "Box", 2) }, Now);
        Assert.Equal("1 Barrel, 2 Box", request.KindsLine);
        Assert.Equal(OperationsCollectionErrors.KindsInvalid, Assert.Throws<DomainException>(() =>
            request.DescribePieces(new[] { new OperationsCollectionPieceKind(barrel, "Barrel", 2) }, Now)).Error);
        Assert.Equal(OperationsCollectionErrors.KindsInvalid, Assert.Throws<DomainException>(() =>
            request.DescribePieces(new[] { new OperationsCollectionPieceKind(barrel, "Barrel", 1), new OperationsCollectionPieceKind(barrel, "Barrel", 2) }, Now)).Error);
        Assert.Equal(OperationsCollectionErrors.KindsInvalid, Assert.Throws<DomainException>(() =>
            request.DescribePieces(new[] { new OperationsCollectionPieceKind(barrel, "Barrel", 0), new OperationsCollectionPieceKind(box, "Box", 3) }, Now)).Error);
        request.DescribePieces(null, Now);
        Assert.Null(request.KindsLine);

        Guid invoice = Guid.NewGuid();
        Assert.Equal(OperationsCollectionErrors.NotPickedUp, Assert.Throws<DomainException>(() => request.PaidToDriver(invoice, Now)).Error);
        request.Schedule(Guid.NewGuid(), Now);
        request.PickedUp(3, Now);
        request.PaidToDriver(invoice, Now);
        Assert.Equal((true, (Guid?)invoice), (request.PaidAtDoor, request.InvoiceId));
    }
}
