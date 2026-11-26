namespace Vixly.Operations.Application.UseCases.Bundles.GetOperationsForward;

// =========================================================
// FILE: GetOperationsForwardRequest.cs
//
// PURPOSE:
// To forward (owner, 2026-11-05, H-10): what waits at a hub to go on to its towns.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case; with no warehouse, the person's first hub
// =========================================================
public sealed class GetOperationsForwardRequest
{
    public Guid? WarehouseId { get; init; }
}
