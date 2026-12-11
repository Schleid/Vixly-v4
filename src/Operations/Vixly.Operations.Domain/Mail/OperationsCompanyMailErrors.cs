using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Domain.Mail;

// =========================================================
// FILE: OperationsCompanyMailErrors.cs
//
// PURPOSE:
// The refusals of the company's own mail server settings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name each refusal of the settings and the test
//
// IMPORTANT NOTES:
// - Codes only; the words come from OperationsText (L-1)
// =========================================================
public static class OperationsCompanyMailErrors
{
    public static Error AddressInvalid { get; } = Error.Create("ops.company_mail.address_invalid");

    public static Error ServerInvalid { get; } = Error.Create("ops.company_mail.server_invalid");

    public static Error DomainNotAllowed { get; } = Error.Create("ops.company_mail.domain_not_allowed");

    public static Error PasswordRequired { get; } = Error.Create("ops.company_mail.password_required");

    public static Error NotSet { get; } = Error.Create("ops.company_mail.not_set");

    public static Error TestFailed { get; } = Error.Create("ops.company_mail.test_failed");
}
