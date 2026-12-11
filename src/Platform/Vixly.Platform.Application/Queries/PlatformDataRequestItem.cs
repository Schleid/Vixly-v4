using Vixly.Platform.Domain.Compliance;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformDataRequestItem.cs
//
// PURPOSE:
// One data request in the log (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformDataRequestItem(
    Guid Id,
    DateOnly ReceivedOn,
    string RequesterName,
    string? RequesterContact,
    PlatformDataRequestChannel Channel,
    PlatformDataRequestKind Kind,
    Guid? TenantId,
    string? TenantName,
    string Details,
    DateOnly DueOn,
    PlatformDataRequestStatus Status,
    DateTimeOffset LoggedUtc);
