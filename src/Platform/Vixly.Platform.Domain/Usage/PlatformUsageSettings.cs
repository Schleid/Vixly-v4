using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Usage;

// =========================================================
// FILE: PlatformUsageSettings.cs
//
// PURPOSE:
// The one row of usage-count settings (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Say whether companies' customers are counted, and since when
// - Hold the trial emails' switches, thresholds and the weekly summary's time (owner, 2026-12-09, design section 8.1)
//
// IMPORTANT NOTES:
// - Customer counts start off (owner, 2026-12-09): they are turned on only once the 2026.12 Terms, which disclose them, are in force
// - Staff counts and shipments are always counted
// - The four trial emails start on, but reach only staff who chose them on their own profile (off by default)
// =========================================================
public sealed class PlatformUsageSettings : AuditableEntity
{
    public const string SingletonKey = "default";

    public const string DefaultTimeZone = "America/New_York";

    public const int DefaultSummaryHour = 8;

    public const int DefaultGoingColdDays = 5;

    public const int DefaultEndingSoonDays = 3;

    public const int DefaultTakingOffCustomers = 10;

    public const int DaysMin = 1;

    public const int DaysMax = 30;

    public const int CustomersMin = 1;

    public const int CustomersMax = 100_000;

    private PlatformUsageSettings()
    {
        Key = SingletonKey;
    }

    private PlatformUsageSettings(DateTimeOffset utcNow)
        : base(utcNow)
    {
        Key = SingletonKey;
        WeeklySummaryOn = true;
        GoingColdOn = true;
        EndingSoonOn = true;
        TakingOffOn = true;
        GoingColdDays = DefaultGoingColdDays;
        EndingSoonDays = DefaultEndingSoonDays;
        TakingOffCustomers = DefaultTakingOffCustomers;
        SummaryTimeZone = DefaultTimeZone;
        SummaryHour = DefaultSummaryHour;
    }

    public string Key { get; private set; }

    public bool CountCustomers { get; private set; }

    // When customer counts were last turned on; kept when they are turned off, so the page can say from when they exist.
    public DateTimeOffset? CountCustomersSinceUtc { get; private set; }

    public Guid? UpdatedByUserId { get; private set; }

    // Trial emails (owner, 2026-12-09): each can be turned off; the thresholds are settings, not code.
    public bool WeeklySummaryOn { get; private set; }

    public bool GoingColdOn { get; private set; }

    public int GoingColdDays { get; private set; }

    public bool EndingSoonOn { get; private set; }

    public int EndingSoonDays { get; private set; }

    public bool TakingOffOn { get; private set; }

    public int TakingOffCustomers { get; private set; }

    // The weekly summary goes on Monday from this hour, in this time zone.
    public string SummaryTimeZone { get; private set; } = DefaultTimeZone;

    public int SummaryHour { get; private set; }

    // The Monday whose summary was sent, so it goes once a week.
    public DateOnly? WeeklySummarySentFor { get; private set; }

    public static PlatformUsageSettings Create(DateTimeOffset utcNow) => new(utcNow);

    public void SetCountCustomers(bool countCustomers, Guid actorUserId, DateTimeOffset utcNow)
    {
        if (countCustomers && !CountCustomers)
        {
            CountCustomersSinceUtc = utcNow;
        }

        CountCustomers = countCustomers;
        UpdatedByUserId = actorUserId == Guid.Empty ? null : actorUserId;
        MarkAsModified(utcNow);
    }

    public void UpdateTrialEmails(bool weeklySummaryOn, bool goingColdOn, int goingColdDays, bool endingSoonOn, int endingSoonDays, bool takingOffOn, int takingOffCustomers,
        string? summaryTimeZone, int summaryHour, Guid actorUserId, DateTimeOffset utcNow)
    {
        if (goingColdDays is < DaysMin or > DaysMax || endingSoonDays is < DaysMin or > DaysMax)
        {
            throw new DomainException(PlatformUsageErrors.AlertDaysInvalid);
        }

        if (takingOffCustomers is < CustomersMin or > CustomersMax)
        {
            throw new DomainException(PlatformUsageErrors.AlertCustomersInvalid);
        }

        if (summaryHour is < 0 or > 23)
        {
            throw new DomainException(PlatformUsageErrors.SummaryHourInvalid);
        }

        SummaryTimeZone = Vixly.Platform.Domain.Tenants.PlatformTimeZones.Normalize(summaryTimeZone);
        WeeklySummaryOn = weeklySummaryOn;
        GoingColdOn = goingColdOn;
        GoingColdDays = goingColdDays;
        EndingSoonOn = endingSoonOn;
        EndingSoonDays = endingSoonDays;
        TakingOffOn = takingOffOn;
        TakingOffCustomers = takingOffCustomers;
        SummaryHour = summaryHour;
        UpdatedByUserId = actorUserId == Guid.Empty ? null : actorUserId;
        MarkAsModified(utcNow);
    }

    public void MarkWeeklySummarySent(DateOnly monday, DateTimeOffset utcNow)
    {
        WeeklySummarySentFor = monday;
        MarkAsModified(utcNow);
    }
}
