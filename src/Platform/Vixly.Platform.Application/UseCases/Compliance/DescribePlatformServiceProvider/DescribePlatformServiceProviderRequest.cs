namespace Vixly.Platform.Application.UseCases.Compliance.DescribePlatformServiceProvider;

// =========================================================
// FILE: DescribePlatformServiceProviderRequest.cs
//
// PURPOSE:
// Corrects a service provider's description in the register (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class DescribePlatformServiceProviderRequest
{
    public Guid ProviderId { get; init; }

    public string? Name { get; init; }

    public string? Purpose { get; init; }

    public string? DataReceived { get; init; }

    public string? Country { get; init; }

    public Vixly.Platform.Domain.Compliance.PlatformProviderAccount Account { get; init; } = Vixly.Platform.Domain.Compliance.PlatformProviderAccount.Vixly;

    public string? ContractLink { get; init; }
}
