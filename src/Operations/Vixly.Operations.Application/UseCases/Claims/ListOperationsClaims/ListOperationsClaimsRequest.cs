namespace Vixly.Operations.Application.UseCases.Claims.ListOperationsClaims;

// =========================================================
// FILE: ListOperationsClaimsRequest.cs
//
// PURPOSE:
// The claims at the warehouses where the person handles claims, by step (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListOperationsClaimsRequest
{
    public string? Group { get; init; }

    public Guid? WarehouseId { get; init; }

    public int Page { get; init; } = 1;
}
