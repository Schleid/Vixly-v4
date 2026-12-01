namespace Vixly.Platform.Application.UseCases.CompanyData.ReleasePlatformTenantDeletion;

// =========================================================
// FILE: ReleasePlatformTenantDeletionRequest.cs
//
// PURPOSE:
// Lifts the hold on the deletion of a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ReleasePlatformTenantDeletionRequest
{
    public Guid DeletionId { get; init; }
}
