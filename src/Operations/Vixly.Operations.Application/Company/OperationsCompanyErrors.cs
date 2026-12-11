using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.Company;

// =========================================================
// FILE: OperationsCompanyErrors.cs
//
// PURPOSE:
// Error codes of the company and billing pages (Slice 1E).
//
// RESPONSIBILITIES:
// - Name every refusal Platform can give these pages, in Operations terms
//
// IMPORTANT NOTES:
// - Codes, never text (L-1); Platform codes are translated in Infrastructure
// =========================================================
public static class OperationsCompanyErrors
{
    public static Error Refused { get; } = Error.Create("ops.company.refused");

    public static Error ChangePending { get; } = Error.Create("ops.company.change_pending");

    public static Error NoDifference { get; } = Error.Create("ops.company.no_difference");

    public static Error ProofRequired { get; } = Error.Create("ops.company.proof_required");

    public static Error ProofTooLarge { get; } = Error.Create("ops.company.proof_too_large");

    public static Error ProofTypeInvalid { get; } = Error.Create("ops.company.proof_type_invalid");

    public static Error ReasonRequired { get; } = Error.Create("ops.company.reason_required");

    public static Error NoChange { get; } = Error.Create("ops.company.no_change");

    public static Error DetailsInvalid { get; } = Error.Create("ops.company.details_invalid");

    // 2026-10-25: only the legal name needs a request with proof.
    public static Error LegalNameNeedsRequest { get; } = Error.Create("ops.company.legal_name_needs_request");

    public static Error ContactInvalid { get; } = Error.Create("ops.company.contact_invalid");

    public static Error TimeZoneInvalid { get; } = Error.Create("ops.company.time_zone_invalid");

    public static Error OwnerOrAdministrator { get; } = Error.Create("ops.billing.owner_or_administrator");

    // Owner, 2026-12-03 (Terms 9.1): cancelling, automatic charging and saved cards belong to the Owner.
    public static Error OwnerOnly { get; } = Error.Create("ops.billing.owner_only");

    public static Error CancelAlreadyRequested { get; } = Error.Create("ops.billing.cancel_already_requested");

    public static Error CancelNotRequested { get; } = Error.Create("ops.billing.cancel_not_requested");

    public static Error AutoChargeAlreadyOff { get; } = Error.Create("ops.billing.auto_charge_already_off");

    public static Error CardNotFound { get; } = Error.Create("ops.billing.card_not_found");

    public static Error CardProviderUnavailable { get; } = Error.Create("ops.billing.card_provider_unavailable");

    public static Error InvoiceNotPayable { get; } = Error.Create("ops.billing.invoice_not_payable");

    public static Error BillingRefused { get; } = Error.Create("ops.billing.refused");

    // Owner, 2026-11-19 (plan and licences): Platform's refusals of a plan or licence change.
    public static Error PlanAboveLimit { get; } = Error.Create("ops.billing.plan_above_limit");

    public static Error PlanBelowMinimum { get; } = Error.Create("ops.billing.plan_below_minimum");

    public static Error PlanBelowInUse { get; } = Error.Create("ops.billing.plan_below_in_use");

    public static Error PlanChangeWaiting { get; } = Error.Create("ops.billing.plan_change_waiting");

    public static Error PlanNothingToChange { get; } = Error.Create("ops.billing.plan_nothing_to_change");

    public static Error PlanNotOffered { get; } = Error.Create("ops.billing.plan_not_offered");

    public static Error PlanNoScheduledChange { get; } = Error.Create("ops.billing.plan_no_scheduled_change");

    public static Error PlanInvalid { get; } = Error.Create("ops.billing.plan_invalid");
}
