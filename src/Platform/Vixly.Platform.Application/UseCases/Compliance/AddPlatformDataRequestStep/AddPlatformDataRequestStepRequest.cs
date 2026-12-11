namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformDataRequestStep;

// =========================================================
// FILE: AddPlatformDataRequestStepRequest.cs
//
// PURPOSE:
// Adds a line to a data request: a note, forwarded to the company, answered, closed or reopened, with an optional file (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AddPlatformDataRequestStepRequest
{
    public Guid RequestId { get; init; }

    public Vixly.Platform.Domain.Compliance.PlatformComplianceEntryKind Kind { get; init; } = Vixly.Platform.Domain.Compliance.PlatformComplianceEntryKind.Note;

    public string? Text { get; init; }

    public string? FileName { get; init; }

    public string? FileContentType { get; init; }

    public byte[]? FileContent { get; init; }
}
