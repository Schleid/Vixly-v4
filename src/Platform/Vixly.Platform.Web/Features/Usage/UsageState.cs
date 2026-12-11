using Vixly.Platform.Application.UseCases.Usage.GetPlatformUsage;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Usage;

// =========================================================
// FILE: UsageState.cs
//
// PURPOSE:
// What the Usage page shows (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Hold the figures for the range, the confirmation shown after a change, and the error
//
// IMPORTANT NOTES:
// - Immutable; the presenter replaces it
// =========================================================
public sealed record UsageState(bool Loaded, GetPlatformUsageResponse? Usage, string? DoneKey, Error? Error)
{
    public static UsageState Initial { get; } = new(false, null, null, null);
}
