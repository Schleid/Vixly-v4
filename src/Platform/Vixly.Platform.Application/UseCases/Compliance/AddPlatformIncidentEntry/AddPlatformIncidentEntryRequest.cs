namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentEntry;

// =========================================================
// FILE: AddPlatformIncidentEntryRequest.cs
//
// PURPOSE:
// Adds a line to an incident: a note, a decision, evidence (a file), closed or reopened (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AddPlatformIncidentEntryRequest
{
    public Guid IncidentId { get; init; }

    public Vixly.Platform.Domain.Compliance.PlatformComplianceEntryKind Kind { get; init; } = Vixly.Platform.Domain.Compliance.PlatformComplianceEntryKind.Note;

    public string? Text { get; init; }

    public string? FileName { get; init; }

    public string? FileContentType { get; init; }

    public byte[]? FileContent { get; init; }
}
