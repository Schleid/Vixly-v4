namespace Vixly.Operations.Domain.Mail;

// =========================================================
// FILE: OperationsCompanyMailLimits.cs
//
// PURPOSE:
// The sizes and times of the company's own mail server (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the field sizes, the retry and alert times and how long an email may be held
//
// IMPORTANT NOTES:
// - See the design: legal tools and the company's own email (2026-12-03)
// =========================================================
public static class OperationsCompanyMailLimits
{
    public const int AddressMaxLength = 254;

    public const int NameMaxLength = 120;

    public const int HostMaxLength = 253;

    public const int UserNameMaxLength = 254;

    public const int PasswordMaxLength = 200;

    public const int ReasonMaxLength = 300;

    public const int SubjectMaxLength = 400;

    public const int KindMaxLength = 60;

    // Held emails: tried again every 15 minutes, kept at most 7 days.
    public static TimeSpan RetryEvery { get; } = TimeSpan.FromMinutes(15);

    public static TimeSpan KeptAtMost { get; } = TimeSpan.FromDays(7);

    // The Owner and administrators are told again once a day while the problem lasts.
    public static TimeSpan AlertAgainAfter { get; } = TimeSpan.FromDays(1);

    public const int MaxAttachmentBytes = 10 * 1024 * 1024;
}
