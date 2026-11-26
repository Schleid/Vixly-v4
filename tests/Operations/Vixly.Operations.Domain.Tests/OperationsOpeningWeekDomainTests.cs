using Vixly.Operations.Domain.Branding;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsOpeningWeekDomainTests.cs
//
// PURPOSE:
// Proves the company's opening hours of the Contact page (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Up to two openings a day, the end after the start, no overlap
// - The stored form reads back the same; bad stored data shows no hours
// - Open now and until when; otherwise the next opening
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsOpeningWeekDomainTests
{
    [Fact]
    public void Fields_AreKept_AndReadBack()
    {
        OperationsOpeningWeek week = OperationsOpeningWeek.FromFields(Fields((1, 0, "08:00", "12:00"), (1, 1, "13:00", "17:00"), (6, 0, "09:00", "12:00")));

        Assert.Equal("1=0800-1200,1300-1700;6=0900-1200;", week.Stored());
        Assert.Equal(2, week.On(1).Count);
        Assert.Empty(week.On(7));
        Assert.Equal("13:00", week.Field(1, 1, true));
        Assert.Equal(string.Empty, week.Field(2, 0, true));

        OperationsOpeningWeek again = OperationsOpeningWeek.Parse(week.Stored());
        Assert.Equal(week.Stored(), again.Stored());
    }

    [Fact]
    public void NothingEntered_IsEmpty()
    {
        Assert.True(OperationsOpeningWeek.FromFields(null).IsEmpty);
        Assert.True(OperationsOpeningWeek.FromFields(Fields()).IsEmpty);
        Assert.Null(OperationsOpeningWeek.Empty.Stored());
    }

    [Theory]
    [InlineData("12:00", "08:00")]
    [InlineData("08:00", "08:00")]
    [InlineData("08:00", "")]
    [InlineData("8h", "12:00")]
    public void ARangeThatDoesNotEndAfterItStarts_IsRefused(string from, string to)
    {
        Assert.Equal("ops.brand.hours_invalid", Assert.Throws<DomainException>(() => OperationsOpeningWeek.FromFields(Fields((3, 0, from, to)))).Error.Code);
    }

    [Fact]
    public void OverlappingOpenings_AndAWrongFieldCount_AreRefused()
    {
        Assert.Throws<DomainException>(() => OperationsOpeningWeek.FromFields(Fields((2, 0, "08:00", "13:00"), (2, 1, "12:00", "17:00"))));
        Assert.Throws<DomainException>(() => OperationsOpeningWeek.FromFields(new[] { "08:00", "12:00" }));
    }

    [Theory]
    [InlineData("Mon-Fri 8:00-17:00")]
    [InlineData("9=0800-1200;")]
    [InlineData("1=1200-0800;")]
    public void BadStoredData_ShowsNoHours(string stored)
    {
        Assert.True(OperationsOpeningWeek.Parse(stored).IsEmpty);
    }

    [Fact]
    public void Status_SaysOpenUntil_OrTheNextOpening()
    {
        OperationsOpeningWeek week = OperationsOpeningWeek.FromFields(Fields((1, 0, "08:00", "12:00"), (1, 1, "13:00", "17:00"), (3, 0, "09:00", "11:00")));
        DateTime monday = new(2026, 11, 16);

        Assert.Equal((true, new TimeOnly(12, 0), (DateTime?)null), week.At(monday.AddHours(9)));
        Assert.Equal((false, (TimeOnly?)null, monday.AddHours(13)), week.At(monday.AddHours(12.5)));
        Assert.Equal((false, (TimeOnly?)null, monday.AddDays(2).AddHours(9)), week.At(monday.AddHours(17)));
        Assert.Equal((false, (TimeOnly?)null, monday.AddDays(7).AddHours(8)), week.At(monday.AddDays(2).AddHours(11)));
        Assert.Equal((false, (TimeOnly?)null, (DateTime?)null), OperationsOpeningWeek.Empty.At(monday));
    }

    [Fact]
    public void ContactHours_AreStoredOnTheSettings()
    {
        OperationsBrandSettings settings = OperationsBrandSettings.Initial("Test Co")
            .WithContact("Info@Example.test", OperationsOpeningWeek.FromFields(Fields((5, 0, "08:00", "16:00"))));

        Assert.Equal("5=0800-1600;", settings.ContactHours);
        Assert.Equal(new TimeOnly(16, 0), settings.Hours.On(5)[0].To);
        Assert.True(settings.WithContact(null, OperationsOpeningWeek.Empty).Hours.IsEmpty);
    }

    private static string?[] Fields(params (int Day, int Range, string From, string To)[] ranges)
    {
        string?[] fields = new string?[OperationsOpeningWeek.FieldCount];

        foreach ((int day, int range, string from, string to) in ranges)
        {
            int index = ((day - 1) * OperationsOpeningWeek.RangesPerDay + range) * 2;
            fields[index] = from;
            fields[index + 1] = to;
        }

        return fields;
    }
}
