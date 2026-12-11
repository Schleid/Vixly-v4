using System.Globalization;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Domain.Legal;

// =========================================================
// FILE: OperationsPrivacyErrors.cs
//
// PURPOSE:
// The refusals of the company's legal tools (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - One stable code per refusal; texts live in OperationsText
//
// IMPORTANT NOTES:
// - Codes are part of the contract with the UI; never rename
// =========================================================
public static class OperationsPrivacyErrors
{
    public static Error CustomerNotFound { get; } = Error.Create("ops.legal.customer_not_found");

    public static Error DetailsRequired { get; } = Error.Create("ops.legal.details_required");

    public static Error TextTooLong { get; } = Error.Create("ops.legal.text_too_long", ("max", OperationsLegalLimits.TextMaxLength.ToString(CultureInfo.InvariantCulture)));

    public static Error ReceivedInFuture { get; } = Error.Create("ops.legal.received_in_future");

    public static Error StepInvalid { get; } = Error.Create("ops.legal.step_invalid");

    public static Error RequestNotFound { get; } = Error.Create("ops.legal.request_not_found");

    public static Error AnswerDaysInvalid { get; } = Error.Create("ops.legal.answer_days_invalid", ("max", OperationsLegalLimits.MaxAnswerDays.ToString(CultureInfo.InvariantCulture)));

    public static Error KeepMonthsInvalid { get; } = Error.Create("ops.legal.keep_months_invalid", ("max", OperationsLegalLimits.MaxKeepMonths.ToString(CultureInfo.InvariantCulture)));

    public static Error AlreadyAnonymised { get; } = Error.Create("ops.legal.already_anonymised");

    public static Error OpenShipment { get; } = Error.Create("ops.legal.blocked_open_shipment");

    public static Error AmountOwed { get; } = Error.Create("ops.legal.blocked_amount_owed");

    public static Error OpenClaim { get; } = Error.Create("ops.legal.blocked_open_claim");

    public static Error CompanyAccount { get; } = Error.Create("ops.legal.blocked_company_account");

    public static Error SignUpClosed { get; } = Error.Create("ops.legal.signup_closed");
}
