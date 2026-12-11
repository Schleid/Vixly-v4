namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantDataDeletion;

// =========================================================
// FILE: ReportTenantDataDeletionRequest.cs
//
// PURPOSE:
// Operations reports that a closed company’s data is deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - The company comes from the token
// =========================================================
public sealed class ReportTenantDataDeletionRequest
{
    public Guid DeletionId { get; init; }

    public long Rows { get; init; }

    public int Files { get; init; }
}
