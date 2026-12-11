using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: IncidentState.cs
//
// PURPOSE:
// What one incident shows (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the incident, the companies affected, its record and whether the reader may change it
//
// IMPORTANT NOTES:
// - Immutable
// =========================================================
public sealed record IncidentState(PlatformIncidentItem? Incident, IReadOnlyList<PlatformIncidentCompanyItem> Companies, IReadOnlyList<PlatformComplianceEntryItem> Entries, bool CanManage,
    bool Loaded, string? DoneKey, bool StepUpPending, Error? Error) : ComplianceViewState(Loaded, DoneKey, StepUpPending, Error)
{
    public static IncidentState Initial { get; } = new(null, Array.Empty<PlatformIncidentCompanyItem>(), Array.Empty<PlatformComplianceEntryItem>(), false, false, null, false, null);
}
