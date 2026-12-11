namespace Vixly.Operations.Domain.Legal;

// =========================================================
// FILE: OperationsLegalLimits.cs
//
// PURPOSE:
// Lengths and periods of the company's legal tools (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Keep the database columns and the checks in step
//
// IMPORTANT NOTES:
// - The 30-day answer period is a starting value (Legal); the company sets its own
// =========================================================
public static class OperationsLegalLimits
{
    public const int TextMaxLength = 4000;

    public const int DefaultAnswerDays = 30;

    public const int MaxAnswerDays = 90;

    // Owner, 2026-12-03 (keeping data): a period is 1 to 120 months; none set means kept.
    public const int MaxKeepMonths = 120;

    // What replaces a person's name, email and phone once anonymised (the email stays unique and never deliverable: .invalid, RFC 2606).
    public const string Removed = "Removed";

    public static string RemovedEmail(Guid customerId) => "removed-" + customerId.ToString("N") + "@removed.invalid";
}
