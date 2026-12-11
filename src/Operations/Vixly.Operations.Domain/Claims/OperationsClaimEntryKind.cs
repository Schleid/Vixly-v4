namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimEntryKind.cs
//
// PURPOSE:
// What one line of a claim's history is (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5).
//
// RESPONSIBILITIES:
// - A message the customer sees, an internal note, or a step the claim took
//
// IMPORTANT NOTES:
// - Stored as a number
// - Internal notes are never shown to the customer
// =========================================================
public enum OperationsClaimEntryKind
{
    Message = 1,
    Note = 2,
    Step = 3
}
