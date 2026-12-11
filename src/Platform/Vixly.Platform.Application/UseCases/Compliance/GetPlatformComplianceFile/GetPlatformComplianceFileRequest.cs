namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceFile;

// =========================================================
// FILE: GetPlatformComplianceFileRequest.cs
//
// PURPOSE:
// Gives a file kept in a data request or incident record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetPlatformComplianceFileRequest
{
    public Guid EntryId { get; init; }
}
