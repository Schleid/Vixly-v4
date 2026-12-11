namespace Vixly.Platform.Application.UseCases.CompanyData.HoldPlatformTenantDeletion;

// =========================================================
// FILE: HoldPlatformTenantDeletionRequest.cs
//
// PURPOSE:
// Puts the deletion of a closed company’s data on hold, with a reason (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class HoldPlatformTenantDeletionRequest
{
    public Guid DeletionId { get; init; }

    public string? Reason { get; init; }
}
