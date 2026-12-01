namespace Vixly.Platform.Application.UseCases.CompanyData.ListPlatformTenantDeletions;

// =========================================================
// FILE: ListPlatformTenantDeletionsRequest.cs
//
// PURPOSE:
// The deletion of a closed company’s data, as its page in Control shows it (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListPlatformTenantDeletionsRequest
{
    public Guid PlatformTenantId { get; init; }
}
