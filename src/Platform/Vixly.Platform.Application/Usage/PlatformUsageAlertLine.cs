namespace Vixly.Platform.Application.Usage;

// =========================================================
// FILE: PlatformUsageAlertLine.cs
//
// PURPOSE:
// One company in a trial email: what recognises it and its counts (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the name, code, trial end, the counts of the period and what the email is about
//
// IMPORTANT NOTES:
// - Numbers only; the email links to the Usage page filtered on the company code, never to its records
// =========================================================
public sealed record PlatformUsageAlertLine(
    string TenantName,
    string TenantCode,
    DateOnly? TrialEnds,
    int? DaysLeft,
    int Staff,
    int ActiveStaff30,
    int? Customers,
    int? NewCustomers,
    int Shipments,
    DateOnly? LastSignIn,
    bool? CardSaved,
    bool Flagged);
