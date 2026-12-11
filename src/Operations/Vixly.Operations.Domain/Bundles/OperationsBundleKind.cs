namespace Vixly.Operations.Domain.Bundles;

// =========================================================
// FILE: OperationsBundleKind.cs
//
// PURPOSE:
// What a bundle is addressed to (owner, 2026-11-05, H-3): one destination, or a hub's service area.
//
// RESPONSIBILITIES:
// - Name the kinds
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber. Every bundle made before hub bundles is a destination bundle
// - A hub bundle holds packages and closed destination bundles for its area, and is always received at its hub (H-4, H-8)
// =========================================================
public enum OperationsBundleKind
{
    Destination = 0,
    Hub = 1
}
