namespace Vixly.Platform.Application.UseCases.Legal.GetPlatformEmailCatalogue;

// =========================================================
// FILE: GetPlatformEmailCatalogueRequest.cs
//
// PURPOSE:
// Lists every email and text message Vixly sends, with its wording and review state (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetPlatformEmailCatalogueRequest
{
    public string? App { get; init; }

    public string? Search { get; init; }

    // all (default), not_reviewed, reviewed, changed
    public string? State { get; init; }
}
