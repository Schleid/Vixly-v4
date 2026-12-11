namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimOutcome.cs
//
// PURPOSE:
// The decision on the customer's claim (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5).
//
// RESPONSIBILITIES:
// - The values named below, nothing more
//
// IMPORTANT NOTES:
// - Stored as a number
// =========================================================
public enum OperationsClaimOutcome
{
    AcceptedInFull = 1,
    AcceptedInPart = 2,
    Denied = 3
}
