namespace Vixly.Platform.Application.UseCases.Legal.ListPlatformTermsAcceptances;

// =========================================================
// FILE: ListPlatformTermsAcceptancesRequest.cs
//
// PURPOSE:
// Pages every company's acceptances of Vixly's Terms, with the companies Missing one (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListPlatformTermsAcceptancesRequest
{
    public string? Version { get; init; }

    public Vixly.Platform.Domain.Legal.PlatformTermsAcceptanceSource? Source { get; init; }

    public string? Search { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 25;
}
