namespace Vixly.Platform.Application.UseCases.Compliance.LogPlatformDataRequest;

// =========================================================
// FILE: LogPlatformDataRequestRequest.cs
//
// PURPOSE:
// Logs a data request that reached TechCrafters, with its deadline (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class LogPlatformDataRequestRequest
{
    public DateOnly ReceivedOn { get; init; }

    public string? RequesterName { get; init; }

    public string? RequesterContact { get; init; }

    public Vixly.Platform.Domain.Compliance.PlatformDataRequestChannel Channel { get; init; } = Vixly.Platform.Domain.Compliance.PlatformDataRequestChannel.Email;

    public Vixly.Platform.Domain.Compliance.PlatformDataRequestKind Kind { get; init; } = Vixly.Platform.Domain.Compliance.PlatformDataRequestKind.See;

    // Empty: about TechCrafters' own data; a company code: about that company's data.
    public string? TenantCode { get; init; }

    public string? Details { get; init; }
}
