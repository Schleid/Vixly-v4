using Vixly.Platform.Domain.Compliance;

namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformIncidentItem.cs
//
// PURPOSE:
// One incident with its deadlines and how many companies were told (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformIncidentItem(
    Guid Id,
    DateTimeOffset FoundUtc,
    string Title,
    string WhatHappened,
    string? DataAffected,
    DateTimeOffset TellCompaniesByUtc,
    DateTimeOffset TellAuthoritiesByUtc,
    DateTimeOffset? ClosedUtc,
    int Companies,
    int Notified);
