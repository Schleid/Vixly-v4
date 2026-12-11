using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Legal;

// =========================================================
// FILE: LegalAcceptancesState.cs
//
// PURPOSE:
// What the acceptances list shows (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Hold one page of acceptances, the companies Missing one and the versions to filter by
//
// IMPORTANT NOTES:
// - Immutable; a new state per change
// =========================================================
public sealed record LegalAcceptancesState(IReadOnlyList<PlatformAcceptanceRow> Items, IReadOnlyList<PlatformMissingAcceptanceItem> Missing, IReadOnlyList<string> Versions,
    int Page, int TotalPages, int TotalCount, bool Loaded, Error? Error)
{
    public static LegalAcceptancesState Initial { get; } = new(Array.Empty<PlatformAcceptanceRow>(), Array.Empty<PlatformMissingAcceptanceItem>(), Array.Empty<string>(), 1, 0, 0, false, null);
}
