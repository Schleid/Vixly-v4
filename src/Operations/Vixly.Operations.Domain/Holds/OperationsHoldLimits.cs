namespace Vixly.Operations.Domain.Holds;

// =========================================================
// FILE: OperationsHoldLimits.cs
//
// PURPOSE:
// Sizes and timing of hold answers and unclaimed packages (Slice 3E).
//
// RESPONSIBILITIES:
// - Keep the columns, the forms and the reminder days in step
//
// IMPORTANT NOTES:
// - Changing a size needs a migration
// =========================================================
public static class OperationsHoldLimits
{
    public const int MaxDocumentBytes = 10 * 1024 * 1024;

    public const int FileNameMaxLength = 120;

    public const int NoteMaxLength = 500;

    public const int StorageKeyMaxLength = 200;

    public const int DefaultUnclaimedDays = 30;

    public const int MinUnclaimedDays = 30;

    public const int MaxUnclaimedDays = 180;

    // Reminders at day 7, 14 and 21 after receipt, the final notice at day 25 (Q-R6): the default for a company.
    // Owner, 2026-12-03: each company sets its own days (OperationsTenantSettings.ReminderDays); there are always four steps.
    public static IReadOnlyList<int> ReminderDays { get; } = new[] { 7, 14, 21, 25 };

    public const int ReminderSteps = 4;

    public const int MaxReminderDay = 365;

    public const string DefaultReminderDaysText = "7,14,21,25";

    public const int ReminderDaysTextMaxLength = 40;

    // Four days, each later than the one before, from 1 to 365; anything else is refused (null).
    public static int[]? ParseReminderDays(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        string[] parts = text.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != ReminderSteps)
        {
            return null;
        }

        int[] days = new int[ReminderSteps];

        for (int index = 0; index < ReminderSteps; index++)
        {
            if (!int.TryParse(parts[index], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int day)
                || day < 1 || day > MaxReminderDay || (index > 0 && day <= days[index - 1]))
            {
                return null;
            }

            days[index] = day;
        }

        return days;
    }
}
