namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionAreaDate.cs
//
// PURPOSE:
// An exception to a pickup area's weekdays: an extra date served, or a date blocked (a holiday).
//
// RESPONSIBILITIES:
// - Carry the date and whether pickups happen on it
//
// IMPORTANT NOTES:
// - Kept with its area (JSON); one entry per date
// =========================================================
public sealed class OperationsCollectionAreaDate
{
    private OperationsCollectionAreaDate()
    {
    }

    public OperationsCollectionAreaDate(DateOnly date, bool open)
    {
        Date = date;
        Open = open;
    }

    public DateOnly Date { get; private set; }

    // True: an extra date served; false: a blocked date.
    public bool Open { get; private set; }
}
