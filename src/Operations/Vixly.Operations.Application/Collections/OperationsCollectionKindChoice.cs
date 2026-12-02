namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionKindChoice.cs
//
// PURPOSE:
// One of the company's item types a door pickup's pieces can be described with (owner, 2026-12-02: optional).
//
// RESPONSIBILITIES:
// - Carry the item type and its name
//
// IMPORTANT NOTES:
// - Active item types only
// =========================================================
public sealed record OperationsCollectionKindChoice(Guid Id, string Name);
