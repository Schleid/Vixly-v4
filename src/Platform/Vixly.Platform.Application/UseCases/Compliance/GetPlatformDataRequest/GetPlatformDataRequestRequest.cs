namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformDataRequest;

// =========================================================
// FILE: GetPlatformDataRequestRequest.cs
//
// PURPOSE:
// Opens one data request with its record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetPlatformDataRequestRequest
{
    public Guid RequestId { get; init; }
}
