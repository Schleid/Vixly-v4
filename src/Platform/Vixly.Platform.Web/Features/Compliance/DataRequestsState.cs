using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: DataRequestsState.cs
//
// PURPOSE:
// What the data request log shows (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold one page of requests, today and whether the reader may log one
//
// IMPORTANT NOTES:
// - Immutable
// =========================================================
public sealed record DataRequestsState(IReadOnlyList<PlatformDataRequestItem> Items, DateOnly Today, int AnswerDays, int Page, int TotalPages, bool CanManage, Guid? Logged,
    bool Loaded, string? DoneKey, bool StepUpPending, Error? Error) : ComplianceViewState(Loaded, DoneKey, StepUpPending, Error)
{
    public static DataRequestsState Initial { get; } = new(Array.Empty<PlatformDataRequestItem>(), DateOnly.MinValue, 30, 1, 0, false, null, false, null, false, null);
}
