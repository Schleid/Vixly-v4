namespace Vixly.Operations.Application.Bundles;

// =========================================================
// FILE: OperationsForwardGroup.cs
//
// PURPOSE:
// What waits at a hub for one town and one service (owner, 2026-11-05, H-10).
//
// RESPONSIBILITIES:
// - The loose packages to bundle for the town, and the closed bundles to put on a dispatch to it
//
// IMPORTANT NOTES:
// - The page offers a new bundle for the packages and a dispatch for the bundles
// =========================================================
public sealed record OperationsForwardGroup(Guid DestinationWarehouseId, string DestinationCode, string DestinationName, string ServiceCode,
    IReadOnlyList<OperationsForwardItem> Parcels, IReadOnlyList<OperationsForwardItem> Bundles);
