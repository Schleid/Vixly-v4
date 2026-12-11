using Vixly.Operations.Domain.Collections;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsCollectionAreaDomainTests.cs
//
// PURPOSE:
// Proves the pickup area rules of door pickup (door pickup design 2026-12-01, sections 4.1 and 5).
//
// RESPONSIBILITIES:
// - Coverage by postal code (exact or prefix) or by city
// - The calendar: weekdays, extra and blocked dates, the cut-off
// - The fee choices and what is refused
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsCollectionAreaDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    private static OperationsCollectionAreaTerms Terms(
        IReadOnlyList<string>? postal = null,
        IReadOnlyList<string>? cities = null,
        OperationsCollectionWeekdays days = OperationsCollectionWeekdays.Tuesday | OperationsCollectionWeekdays.Thursday,
        int cutoffDays = 1,
        OperationsCollectionFee fee = OperationsCollectionFee.PerPickup,
        decimal amount = 15m,
        int? freeFrom = 3) =>
        new("Broward", Guid.NewGuid(), postal ?? new[] { "330*", " 33 301 " }, cities ?? Array.Empty<string>(), days, new TimeOnly(9, 0), new TimeOnly(17, 0), cutoffDays,
            new TimeOnly(17, 0), null, fee, amount, freeFrom, null);

    [Fact]
    public void AnArea_CoversItsPostalCodes_ExactOrByPrefix_AndItsCities()
    {
        OperationsCollectionArea area = OperationsCollectionArea.Create(Tenant, Terms(cities: new[] { "Pétion-Ville" }), Now);

        Assert.Equal(new[] { "330*", "33301" }, area.PostalCodeList);
        Assert.True(area.Covers("33012", null));
        Assert.True(area.Covers("33 301", null));
        Assert.False(area.Covers("33101", null));
        Assert.True(area.Covers(null, "pétion-ville"));
        Assert.False(area.Covers(null, "Delmas"));
    }

    [Fact]
    public void TheCalendar_FollowsTheWeekdays_TheDatesAndTheCutOff()
    {
        OperationsCollectionArea area = OperationsCollectionArea.Create(Tenant, Terms(), Now);
        DateOnly tuesday = new(2026, 12, 8);
        DateOnly thursday = new(2026, 12, 10);
        DateOnly saturday = new(2026, 12, 12);

        area.SetDate(thursday, false, new DateOnly(2026, 12, 1), Now);
        area.SetDate(saturday, true, new DateOnly(2026, 12, 1), Now);

        Assert.True(area.ServesOn(tuesday));
        Assert.False(area.ServesOn(thursday));
        Assert.True(area.ServesOn(saturday));
        Assert.False(area.ServesOn(new DateOnly(2026, 12, 9)));

        // Tuesday 8 can be booked until Monday 7 at 17:00.
        Assert.Contains(tuesday, area.OpenDates(new DateTime(2026, 12, 7, 16, 59, 0)));
        Assert.DoesNotContain(tuesday, area.OpenDates(new DateTime(2026, 12, 7, 17, 0, 0)));
        Assert.Contains(saturday, area.OpenDates(new DateTime(2026, 12, 7, 17, 0, 0)));

        area.RemoveDate(thursday, Now);
        Assert.True(area.ServesOn(thursday));
        Assert.Throws<DomainException>(() => area.SetDate(new DateOnly(2026, 11, 30), true, new DateOnly(2026, 12, 1), Now));
    }

    [Fact]
    public void WhatIsRefused_SaysWhy()
    {
        Assert.Equal(OperationsCollectionErrors.CoverageRequired,
            Assert.Throws<DomainException>(() => OperationsCollectionArea.Create(Tenant, Terms(postal: Array.Empty<string>()), Now)).Error);
        Assert.Equal(OperationsCollectionErrors.PostalCodesInvalid,
            Assert.Throws<DomainException>(() => OperationsCollectionArea.Create(Tenant, Terms(postal: new[] { "33<1" }), Now)).Error);
        Assert.Equal(OperationsCollectionErrors.FeeInvalid,
            Assert.Throws<DomainException>(() => OperationsCollectionArea.Create(Tenant, Terms(amount: 0m), Now)).Error);
        Assert.Equal(OperationsCollectionErrors.FeeInvalid,
            Assert.Throws<DomainException>(() => OperationsCollectionArea.Create(Tenant, Terms(fee: OperationsCollectionFee.Free, amount: 5m, freeFrom: null), Now)).Error);
        Assert.Equal(OperationsCollectionErrors.CutoffInvalid,
            Assert.Throws<DomainException>(() => OperationsCollectionArea.Create(Tenant, Terms(cutoffDays: 15), Now)).Error);

        OperationsCollectionArea free = OperationsCollectionArea.Create(Tenant, Terms(fee: OperationsCollectionFee.Free, amount: 0m, freeFrom: null), Now);
        Assert.Equal((OperationsCollectionFee.Free, 0m, (int?)null), (free.Fee, free.FeeAmount, free.FreeFromPieces));
    }
}
