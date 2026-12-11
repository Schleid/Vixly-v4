namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformComplianceFile.cs
//
// PURPOSE:
// A file kept in a compliance record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformComplianceFile(string Name, string ContentType, byte[] Content);
