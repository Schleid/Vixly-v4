namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionKindDraft.cs
//
// PURPOSE:
// A line of pieces by kind as typed in a booking form: an item type and a count (owner, 2026-12-02: optional).
//
// RESPONSIBILITIES:
// - Carry the item type and the count
//
// IMPORTANT NOTES:
// - The booking checks the item type is one of the company's active ones
// =========================================================
public sealed record OperationsCollectionKindDraft(Guid ItemTypeId, int Count);
