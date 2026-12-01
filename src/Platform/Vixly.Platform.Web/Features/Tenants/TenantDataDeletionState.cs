using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Tenants;

// =========================================================
// FILE: TenantDataDeletionState.cs
//
// PURPOSE:
// What the Data deletion section of a company shows (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Hold the deletions, the switch, what is owed and a pending step-up
//
// IMPORTANT NOTES:
// - Immutable; the presenter replaces it
// =========================================================
public sealed record TenantDataDeletionState(IReadOnlyList<PlatformTenantDeletion> Items, bool DeletionOn, string? Owed, bool Loaded, bool StepUpPending, string? DoneKey, Error? Error)
{
    public static TenantDataDeletionState Initial { get; } = new(Array.Empty<PlatformTenantDeletion>(), false, null, false, false, null, null);
}
