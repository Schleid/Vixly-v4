using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.CompanyData;

// =========================================================
// FILE: CompanyDataSettingsState.cs
//
// PURPOSE:
// What the company data settings page shows (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Hold the settings, the load and save state, and a pending step-up
//
// IMPORTANT NOTES:
// - Immutable; the presenter replaces it
// =========================================================
public sealed record CompanyDataSettingsState(PlatformCompanyDataSettings? Settings, bool Loaded, int Version, bool StepUpPending, string? DoneKey, Error? Error)
{
    public static CompanyDataSettingsState Initial { get; } = new(null, false, 0, false, null, null);
}
