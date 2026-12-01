namespace Vixly.Platform.Domain.CompanyData;

// =========================================================
// FILE: PlatformTenantDeletionStatus.cs
//
// PURPOSE:
// Where the deletion of a closed company’s data stands (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Name each state
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum PlatformTenantDeletionStatus
{
    Scheduled = 1,
    WaitingForPayment = 2,
    OnHold = 3,
    ReadyToDelete = 4,
    Deleting = 5,
    Deleted = 6,
    Cancelled = 7
}
