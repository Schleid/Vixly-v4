namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimRecoveryStatus.cs
//
// PURPOSE:
// Where one recovery stands (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5).
//
// RESPONSIBILITIES:
// - The values named below, nothing more
//
// IMPORTANT NOTES:
// - Stored as a number
// =========================================================
public enum OperationsClaimRecoveryStatus
{
    Open = 1,
    Filed = 2,
    Paid = 3,
    Denied = 4,
    Withdrawn = 5
}
