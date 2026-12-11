using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Domain.Usage;

// =========================================================
// FILE: PlatformUsageErrors.cs
//
// PURPOSE:
// Why a report of daily counts is refused (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Name each refusal with its arguments
//
// IMPORTANT NOTES:
// - Text lives in PlatformText
// =========================================================
public static class PlatformUsageErrors
{
    public static Error TenantRequired { get; } = Error.Create("platform.usage.tenant_required");

    public static Error DaysInvalid { get; } = Error.Create("platform.usage.days_invalid", ("max", PlatformTenantUsageDay.MaxDaysPerReport));

    public static Error DayInvalid { get; } = Error.Create("platform.usage.day_invalid");

    public static Error RangeInvalid { get; } = Error.Create("platform.usage.range_invalid", ("years", PlatformTenantUsageDay.KeepYears));

    public static Error AlertDaysInvalid { get; } = Error.Create("platform.usage.alert_days_invalid", ("min", PlatformUsageSettings.DaysMin), ("max", PlatformUsageSettings.DaysMax));

    public static Error AlertCustomersInvalid { get; } = Error.Create("platform.usage.alert_customers_invalid", ("min", PlatformUsageSettings.CustomersMin), ("max", PlatformUsageSettings.CustomersMax));

    public static Error SummaryHourInvalid { get; } = Error.Create("platform.usage.summary_hour_invalid");

    public static Error CountInvalid { get; } = Error.Create("platform.usage.count_invalid", ("max", PlatformTenantUsageDay.MaxCount));
}
