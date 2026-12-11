namespace Vixly.Platform.Application.UseCases.Compliance.RecordPlatformProviderObjection;

// =========================================================
// FILE: RecordPlatformProviderObjectionRequest.cs
//
// PURPOSE:
// Records a company's objection to a service provider (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class RecordPlatformProviderObjectionRequest
{
    public Guid ProviderId { get; init; }

    public string? TenantCode { get; init; }

    public string? Note { get; init; }
}
