using System.Globalization;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformComplianceErrors.cs
//
// PURPOSE:
// The refusals of the legal and compliance records (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - One stable code per refusal; texts live in PlatformText
//
// IMPORTANT NOTES:
// - Codes are part of the contract with the UI; never rename
// =========================================================
public static class PlatformComplianceErrors
{
    public static Error NameRequired { get; } = Error.Create("platform.compliance.name_required");

    public static Error TextTooLong { get; } = Error.Create("platform.compliance.text_too_long", ("max", PlatformComplianceLimits.LongTextMaxLength.ToString(CultureInfo.InvariantCulture)));

    public static Error CountryInvalid { get; } = Error.Create("platform.compliance.country_invalid");

    public static Error LinkInvalid { get; } = Error.Create("platform.compliance.link_invalid");

    public static Error NoticeTooShort { get; } = Error.Create("platform.compliance.notice_too_short");

    public static Error EndDateInvalid { get; } = Error.Create("platform.compliance.end_date_invalid");

    public static Error AlreadyEnded { get; } = Error.Create("platform.compliance.already_ended");

    public static Error RequesterRequired { get; } = Error.Create("platform.compliance.requester_required");

    public static Error CompanyRequired { get; } = Error.Create("platform.compliance.company_required");

    public static Error NoteRequired { get; } = Error.Create("platform.compliance.note_required");

    public static Error StepInvalid { get; } = Error.Create("platform.compliance.step_invalid");

    public static Error Closed { get; } = Error.Create("platform.compliance.closed");

    public static Error FileInvalid { get; } = Error.Create("platform.compliance.file_invalid", ("max", PlatformComplianceLimits.MaxFileMegabytes.ToString(CultureInfo.InvariantCulture)));

    public static Error TitleRequired { get; } = Error.Create("platform.compliance.title_required");

    public static Error FoundInFuture { get; } = Error.Create("platform.compliance.found_in_future");

    public static Error NoticeRequired { get; } = Error.Create("platform.compliance.notice_required");

    public static Error NobodyToNotify { get; } = Error.Create("platform.compliance.nobody_to_notify");

    public static Error PeriodInvalid { get; } = Error.Create("platform.compliance.period_invalid");

    public static Error NotFound { get; } = Error.Create("platform.compliance.not_found");

    public static Error CompanyAlreadyListed { get; } = Error.Create("platform.compliance.company_already_listed");
}
