using Vixly.Platform.Domain.Compliance;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformComplianceEntryItem.cs
//
// PURPOSE:
// One line of a data request or incident record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformComplianceEntryItem(Guid Id, PlatformComplianceEntryKind Kind, string Text, DateTimeOffset CreatedUtc, string? ByName, string? FileName);
