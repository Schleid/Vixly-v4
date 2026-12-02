namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionWeekdaysOf.cs
//
// PURPOSE:
// The week in order, and the weekday flag of a date.
//
// RESPONSIBILITIES:
// - List Monday to Sunday; map a date to its flag
//
// IMPORTANT NOTES:
// - Monday first, as staff read a week
// =========================================================
public static class OperationsCollectionWeekdaysOf
{
    public static IReadOnlyList<OperationsCollectionWeekdays> Week { get; } = new[]
    {
        OperationsCollectionWeekdays.Monday, OperationsCollectionWeekdays.Tuesday, OperationsCollectionWeekdays.Wednesday, OperationsCollectionWeekdays.Thursday,
        OperationsCollectionWeekdays.Friday, OperationsCollectionWeekdays.Saturday, OperationsCollectionWeekdays.Sunday
    };

    public static OperationsCollectionWeekdays Of(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Monday => OperationsCollectionWeekdays.Monday,
        DayOfWeek.Tuesday => OperationsCollectionWeekdays.Tuesday,
        DayOfWeek.Wednesday => OperationsCollectionWeekdays.Wednesday,
        DayOfWeek.Thursday => OperationsCollectionWeekdays.Thursday,
        DayOfWeek.Friday => OperationsCollectionWeekdays.Friday,
        DayOfWeek.Saturday => OperationsCollectionWeekdays.Saturday,
        _ => OperationsCollectionWeekdays.Sunday
    };
}
