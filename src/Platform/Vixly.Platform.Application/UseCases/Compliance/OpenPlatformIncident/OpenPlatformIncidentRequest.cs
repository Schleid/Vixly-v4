namespace Vixly.Platform.Application.UseCases.Compliance.OpenPlatformIncident;

// =========================================================
// FILE: OpenPlatformIncidentRequest.cs
//
// PURPOSE:
// Opens a security incident record with its deadlines (owner, 2026-12-03, DPA §8).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class OpenPlatformIncidentRequest
{
    public DateTimeOffset FoundUtc { get; init; }

    public string? Title { get; init; }

    public string? WhatHappened { get; init; }

    public string? DataAffected { get; init; }
}
