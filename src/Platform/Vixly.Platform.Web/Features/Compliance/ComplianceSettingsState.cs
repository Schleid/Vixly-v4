using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: ComplianceSettingsState.cs
//
// PURPOSE:
// What the legal periods page shows (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the four periods and whether the reader may change them
//
// IMPORTANT NOTES:
// - Immutable
// =========================================================
public sealed record ComplianceSettingsState(int ProviderNoticeDays, int DataRequestDays, int IncidentCompanyHours, int IncidentAuthorityDays, bool CanManage,
    bool Loaded, string? DoneKey, bool StepUpPending, Error? Error) : ComplianceViewState(Loaded, DoneKey, StepUpPending, Error)
{
    public static ComplianceSettingsState Initial { get; } = new(30, 30, 72, 30, false, false, null, false, null);
}
