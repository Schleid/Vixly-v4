namespace Vixly.Operations.Application.Deletions;

// =========================================================
// FILE: OperationsDataDeletionRequest.cs
//
// PURPOSE:
// Control asks to delete a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the company and Control’s request
//
// IMPORTANT NOTES:
// - Queued by the Platform feed
// =========================================================
public sealed record OperationsDataDeletionRequest(Guid TenantId, Guid RequestId);
