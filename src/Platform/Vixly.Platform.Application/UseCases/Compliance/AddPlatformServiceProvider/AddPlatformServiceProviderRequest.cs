using Vixly.Platform.Application.Queries;
namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformServiceProvider;

// =========================================================
// FILE: AddPlatformServiceProviderRequest.cs
//
// PURPOSE:
// Adds a service provider to the register, and tells every company when it will handle their data (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AddPlatformServiceProviderRequest
{
    public string? Name { get; init; }

    public string? Purpose { get; init; }

    public string? DataReceived { get; init; }

    public string? Country { get; init; }

    public Vixly.Platform.Domain.Compliance.PlatformProviderAccount Account { get; init; } = Vixly.Platform.Domain.Compliance.PlatformProviderAccount.Vixly;

    public string? ContractLink { get; init; }

    public bool ProcessesCompanyData { get; init; }

    public DateOnly StartsOn { get; init; }

    // In use before the register existed: no notice and any start date.
    public bool AlreadyInUse { get; init; }
}
