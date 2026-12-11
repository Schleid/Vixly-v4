using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Application.UseCases.Legal;

// =========================================================
// FILE: PlatformAcceptanceFilters.cs
//
// PURPOSE:
// Builds the acceptances filter from a request's values (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Trim the version and the search; keep only a known source
//
// IMPORTANT NOTES:
// - Shared by the list and the export so both give the same rows
// =========================================================
public static class PlatformAcceptanceFilters
{
    public static PlatformAcceptanceFilter From(string? version, PlatformTermsAcceptanceSource? source, string? search)
    {
        return new PlatformAcceptanceFilter(
            string.IsNullOrWhiteSpace(version) ? null : version.Trim()[..Math.Min(version.Trim().Length, PlatformLegalLimits.VersionMaxLength)],
            source is { } value && Enum.IsDefined(value) ? value : null,
            string.IsNullOrWhiteSpace(search) ? null : search.Trim()[..Math.Min(search.Trim().Length, 100)]);
    }
}
