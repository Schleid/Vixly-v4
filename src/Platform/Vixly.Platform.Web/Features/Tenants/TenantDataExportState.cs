using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Tenants;

// =========================================================
// FILE: TenantDataExportState.cs
//
// PURPOSE:
// State of the data export section of a closed company (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Hold the newest exports, why a new one cannot be asked, and the outcome of asking
//
// IMPORTANT NOTES:
// - Immutable; the presenter replaces it
// =========================================================
public sealed record TenantDataExportState(
    IReadOnlyList<PlatformTenantDataExport> Items,
    Error? Refusal,
    bool IsClosed,
    bool Loaded,
    string? DoneKey,
    Error? Error)
{
    public static TenantDataExportState Initial { get; } = new(Array.Empty<PlatformTenantDataExport>(), null, false, false, null, null);
}
