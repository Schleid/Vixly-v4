namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformComplianceLimits.cs
//
// PURPOSE:
// Lengths, file sizes and period bounds of the legal and compliance records (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Keep the database columns and the checks in step
//
// IMPORTANT NOTES:
// - Periods marked (Legal) are defaults for TechCrafters' lawyer to confirm in Control's settings
// =========================================================
public static class PlatformComplianceLimits
{
    public const int NameMaxLength = 120;

    public const int ShortTextMaxLength = 400;

    public const int LongTextMaxLength = 4000;

    public const int LinkMaxLength = 500;

    public const int FileNameMaxLength = 200;

    public const int MaxFileMegabytes = 10;

    public const int MinNoticeDays = 30;

    public const int MaxPeriodDays = 365;

    public const int MaxPeriodHours = 24 * 30;

    // (Legal) defaults: DPA §6 (30 days' notice of a new provider), privacy requests answered within 30 days,
    // DPA §8 (companies told within 72 hours), Florida §501.171 (30 days).
    public const int DefaultProviderNoticeDays = 30;

    public const int DefaultDataRequestDays = 30;

    public const int DefaultIncidentCompanyHours = 72;

    public const int DefaultIncidentAuthorityDays = 30;
}
