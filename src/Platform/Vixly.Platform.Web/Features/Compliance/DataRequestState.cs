using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: DataRequestState.cs
//
// PURPOSE:
// What one data request shows (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the request, its record, today and whether the reader may add to it
//
// IMPORTANT NOTES:
// - Immutable
// =========================================================
public sealed record DataRequestState(PlatformDataRequestItem? Request, IReadOnlyList<PlatformComplianceEntryItem> Entries, DateOnly Today, bool CanManage,
    bool Loaded, string? DoneKey, bool StepUpPending, Error? Error) : ComplianceViewState(Loaded, DoneKey, StepUpPending, Error)
{
    public static DataRequestState Initial { get; } = new(null, Array.Empty<PlatformComplianceEntryItem>(), DateOnly.MinValue, false, false, null, false, null);
}
