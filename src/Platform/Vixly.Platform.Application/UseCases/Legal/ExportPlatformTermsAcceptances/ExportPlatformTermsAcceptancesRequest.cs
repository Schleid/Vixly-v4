namespace Vixly.Platform.Application.UseCases.Legal.ExportPlatformTermsAcceptances;

// =========================================================
// FILE: ExportPlatformTermsAcceptancesRequest.cs
//
// PURPOSE:
// Gives every acceptance matching the filters, for the CSV export (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ExportPlatformTermsAcceptancesRequest
{
    public string? Version { get; init; }

    public Vixly.Platform.Domain.Legal.PlatformTermsAcceptanceSource? Source { get; init; }

    public string? Search { get; init; }
}
