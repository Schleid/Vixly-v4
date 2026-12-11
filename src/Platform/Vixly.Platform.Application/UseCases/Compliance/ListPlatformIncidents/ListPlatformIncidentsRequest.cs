namespace Vixly.Platform.Application.UseCases.Compliance.ListPlatformIncidents;

// =========================================================
// FILE: ListPlatformIncidentsRequest.cs
//
// PURPOSE:
// Pages the security incidents, newest first (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListPlatformIncidentsRequest
{
    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 25;
}
