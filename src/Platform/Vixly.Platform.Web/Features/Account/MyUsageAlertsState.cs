using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Account;

// =========================================================
// FILE: MyUsageAlertsState.cs
//
// PURPOSE:
// What the trial emails switch on My account shows (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Hold whether the person may receive them, whether they chose to, the confirmation and the error
//
// IMPORTANT NOTES:
// - Immutable; the presenter replaces it
// =========================================================
public sealed record MyUsageAlertsState(bool Loaded, bool Allowed, bool On, string? DoneKey, Error? Error)
{
    public static MyUsageAlertsState Initial { get; } = new(false, false, false, null, null);
}
