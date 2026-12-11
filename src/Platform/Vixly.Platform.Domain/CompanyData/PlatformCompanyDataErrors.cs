using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Domain.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataErrors.cs
//
// PURPOSE:
// Why a company data setting or a deletion step is refused (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Name each refusal with its arguments
//
// IMPORTANT NOTES:
// - Text lives in PlatformText
// =========================================================
public static class PlatformCompanyDataErrors
{
    public static Error ExportWindowInvalid { get; } = Error.Create("platform.company_data.export_window_invalid",
        ("min", PlatformCompanyDataSettings.ExportWindowMinDays), ("max", PlatformCompanyDataSettings.ExportWindowMaxDays));

    public static Error DeleteAfterInvalid(int min) => Error.Create("platform.company_data.delete_after_invalid", ("min", min), ("max", PlatformCompanyDataSettings.DeleteAfterMaxDays));

    public static Error UnpaidKeepInvalid(int min) => Error.Create("platform.company_data.unpaid_keep_invalid", ("min", min), ("max", PlatformCompanyDataSettings.UnpaidKeepMaxDays));

    public static Error CloseAfterInvalid { get; } = Error.Create("platform.company_data.close_after_invalid",
        ("min", PlatformCompanyDataSettings.CloseAfterMinDays), ("max", PlatformCompanyDataSettings.CloseAfterMaxDays));

    public static Error ReminderInvalid { get; } = Error.Create("platform.company_data.reminder_invalid",
        ("min", PlatformCompanyDataSettings.ReminderMinDays), ("max", PlatformCompanyDataSettings.ReminderMaxDays));

    public static Error ReasonRequired { get; } = Error.Create("platform.company_data.hold_reason_required");

    public static Error CannotHold { get; } = Error.Create("platform.company_data.cannot_hold");

    public static Error NotHeld { get; } = Error.Create("platform.company_data.not_held");

    public static Error DeletionNotFound { get; } = Error.Create("platform.company_data.deletion_not_found");
}
