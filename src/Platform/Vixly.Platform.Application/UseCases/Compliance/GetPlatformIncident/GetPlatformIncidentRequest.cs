namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformIncident;

// =========================================================
// FILE: GetPlatformIncidentRequest.cs
//
// PURPOSE:
// Opens one incident with the companies affected and its record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetPlatformIncidentRequest
{
    public Guid IncidentId { get; init; }
}
