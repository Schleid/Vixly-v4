using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Usage;

// =========================================================
// FILE: PlatformTenantUsageDay.cs
//
// PURPOSE:
// A company's counts for one day, as Operations reports them (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Keep the latest counts of the day; a day reported again replaces its counts
// - Refuse negative or absurd counts
//
// IMPORTANT NOTES:
// - One row per company and day; the day follows the company's time zone (Operations decides it)
// - Counts only, never a name or a detail. Customer figures are null when customers were not counted that day
// - Kept 3 years (owner, 2026-12-09), then removed; a deleted company's rows go with its data
// =========================================================
public sealed class PlatformTenantUsageDay : AuditableEntity
{
    public const int MaxDaysPerReport = 40;

    public const int MaxCount = 10_000_000;

    public const int KeepYears = 3;

    private PlatformTenantUsageDay()
    {
    }

    private PlatformTenantUsageDay(Guid platformTenantId, DateOnly day, DateTimeOffset utcNow)
        : base(utcNow)
    {
        PlatformTenantId = platformTenantId;
        Day = day;
    }

    public Guid PlatformTenantId { get; private set; }

    public DateOnly Day { get; private set; }

    // Staff accounts in use at the day's end (invitation accepted), the Owner included.
    public int Staff { get; private set; }

    public int Invited { get; private set; }

    // Staff who signed in during the 30 days up to the day's end.
    public int ActiveStaff30 { get; private set; }

    // Of the staff, how many are partner or support agents.
    public int Agents { get; private set; }

    public int? Customers { get; private set; }

    public int? PortalCustomers { get; private set; }

    public int? NewCustomers { get; private set; }

    public int Shipments { get; private set; }

    // The latest staff sign-in before the day's end, for the "trial going cold" email (no name: only the time).
    public DateTimeOffset? LastStaffSignInUtc { get; private set; }

    public DateTimeOffset ReportedUtc { get; private set; }

    public static PlatformTenantUsageDay Start(Guid platformTenantId, DateOnly day, DateTimeOffset utcNow)
    {
        if (platformTenantId == Guid.Empty)
        {
            throw new DomainException(PlatformUsageErrors.TenantRequired);
        }

        return new PlatformTenantUsageDay(platformTenantId, day, utcNow);
    }

    public void Report(int staff, int invited, int activeStaff30, int agents, int? customers, int? portalCustomers, int? newCustomers, int shipments, DateTimeOffset utcNow,
        DateTimeOffset? lastStaffSignInUtc = null)
    {
        CheckCounts(staff, invited, activeStaff30, agents, customers, portalCustomers, newCustomers, shipments);

        Staff = staff;
        Invited = invited;
        ActiveStaff30 = activeStaff30;
        Agents = agents;
        Customers = customers;
        PortalCustomers = portalCustomers;
        NewCustomers = newCustomers;
        Shipments = shipments;
        LastStaffSignInUtc = lastStaffSignInUtc;
        ReportedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    // The first day still kept on a given day (3 years back).
    public static DateOnly KeepFrom(DateOnly today) => today.AddYears(-KeepYears);

    // Checks a whole day before anything is changed, so a refused report keeps nothing.
    public static void CheckCounts(int staff, int invited, int activeStaff30, int agents, int? customers, int? portalCustomers, int? newCustomers, int shipments)
    {
        Check(staff);
        Check(invited);
        Check(activeStaff30);
        Check(agents);
        Check(customers);
        Check(portalCustomers);
        Check(newCustomers);
        Check(shipments);
    }

    private static void Check(int? count)
    {
        if (count is < 0 or > MaxCount)
        {
            throw new DomainException(PlatformUsageErrors.CountInvalid);
        }
    }
}
