using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: IncidentsState.cs
//
// PURPOSE:
// What the incident list shows (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold one page of incidents and whether the reader may open one
//
// IMPORTANT NOTES:
// - Immutable
// =========================================================
public sealed record IncidentsState(IReadOnlyList<PlatformIncidentItem> Items, int Page, int TotalPages, bool CanManage, Guid? Opened,
    bool Loaded, string? DoneKey, bool StepUpPending, Error? Error) : ComplianceViewState(Loaded, DoneKey, StepUpPending, Error)
{
    public static IncidentsState Initial { get; } = new(Array.Empty<PlatformIncidentItem>(), 1, 0, false, null, false, null, false, null);
}
