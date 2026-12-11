using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: ServiceProvidersState.cs
//
// PURPOSE:
// What the register of service providers shows (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold the providers, the notice period and whether the reader may change them
//
// IMPORTANT NOTES:
// - Immutable
// =========================================================
public sealed record ServiceProvidersState(IReadOnlyList<PlatformServiceProviderItem> Providers, int NoticeDays, bool CanManage, bool Loaded, string? DoneKey, bool StepUpPending, Error? Error)
    : ComplianceViewState(Loaded, DoneKey, StepUpPending, Error)
{
    public static ServiceProvidersState Initial { get; } = new(Array.Empty<PlatformServiceProviderItem>(), 30, false, false, null, false, null);
}
