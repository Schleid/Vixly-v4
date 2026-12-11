namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimKind.cs
//
// PURPOSE:
// What happened to the goods (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5).
//
// RESPONSIBILITIES:
// - The values named below, nothing more
//
// IMPORTANT NOTES:
// - Stored as a number
// =========================================================
public enum OperationsClaimKind
{
    Loss = 1,
    Damage = 2,
    Shortage = 3,
    Delay = 4
}
