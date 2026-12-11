namespace Vixly.Platform.Application.UseCases.Compliance.EndPlatformServiceProvider;

// =========================================================
// FILE: EndPlatformServiceProviderRequest.cs
//
// PURPOSE:
// Ends a service provider on a date; it stays in the register (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class EndPlatformServiceProviderRequest
{
    public Guid ProviderId { get; init; }

    public DateOnly EndsOn { get; init; }
}
