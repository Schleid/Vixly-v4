using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimErrors.cs
//
// PURPOSE:
// Error codes of claims (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06)).
//
// RESPONSIBILITIES:
// - One code per refusal
//
// IMPORTANT NOTES:
// - Texts in OperationsText (L-1)
// =========================================================
public static class OperationsClaimErrors
{
    public static Error NotFound { get; } = Error.Create("ops.claims.not_found");

    public static Error ShipmentNotFound { get; } = Error.Create("ops.claims.shipment_not_found");

    public static Error DetailsInvalid { get; } = Error.Create("ops.claims.details_invalid");

    public static Error AmountInvalid { get; } = Error.Create("ops.claims.amount_invalid");

    public static Error TextInvalid { get; } = Error.Create("ops.claims.text_invalid");

    public static Error TooMany { get; } = Error.Create("ops.claims.too_many");

    public static Error AnotherOpen { get; } = Error.Create("ops.claims.another_open");

    public static Error Closed { get; } = Error.Create("ops.claims.closed");

    public static Error StepInvalid { get; } = Error.Create("ops.claims.step_invalid");

    public static Error NotDecided { get; } = Error.Create("ops.claims.not_decided");

    public static Error NoCustomerClaim { get; } = Error.Create("ops.claims.no_customer_claim");

    // Above the company's approval amount, or no amount set: someone with the approval right approves first (I-2).
    public static Error ApprovalRequired { get; } = Error.Create("ops.claims.approval_required");

    public static Error FileInvalid { get; } = Error.Create("ops.claims.file_invalid");

    public static Error RecoveryNotFound { get; } = Error.Create("ops.claims.recovery_not_found");

    public static Error OpenRecoveries { get; } = Error.Create("ops.claims.open_recoveries");

    public static Error SettingsInvalid { get; } = Error.Create("ops.claims.settings_invalid");

    // Claims step 3 (owner, 2026-11-08): the company has not opened claims on the portal.
    public static Error PortalClosed { get; } = Error.Create("ops.claims.portal_closed");
}
