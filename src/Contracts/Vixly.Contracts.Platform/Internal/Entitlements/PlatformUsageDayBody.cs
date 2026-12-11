namespace Vixly.Contracts.Platform.Internal.Entitlements;

// =========================================================
// FILE: PlatformUsageDayBody.cs
//
// PURPOSE:
// A company's counts for one day, sent by Operations (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the day (in the company's time zone) and the counts at that day's end, or made during it
//
// IMPORTANT NOTES:
// - Counts only: never a name, an email or any other detail
// - The customer figures are null while Control does not count customers (owner, 2026-12-09: only once the 2026.12 Terms are in force)
// - New customers and shipments are made that day; the other figures stand at the day's end
// - LastStaffSignInUtc (4.0.326): the latest staff sign-in before the day's end, a time without a name, for the trial emails
// =========================================================
public sealed record PlatformUsageDayBody(
    DateOnly Day,
    int Staff,
    int Invited,
    int ActiveStaff30,
    int Agents,
    int? Customers,
    int? PortalCustomers,
    int? NewCustomers,
    int Shipments,
    DateTimeOffset? LastStaffSignInUtc = null);
