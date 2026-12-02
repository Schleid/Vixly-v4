namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionWeekdays.cs
//
// PURPOSE:
// The weekdays a pickup area is served (door pickup design 2026-12-01, section 4.1).
//
// RESPONSIBILITIES:
// - Name each day as a flag, and find the flag of a date
//
// IMPORTANT NOTES:
// - Stored as a number; never renumber
// =========================================================
[Flags]
public enum OperationsCollectionWeekdays
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64
}

