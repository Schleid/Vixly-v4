namespace Vixly.Platform.Application.UseCases.CompanyData.UpdatePlatformCompanyDataSettings;

// =========================================================
// FILE: UpdatePlatformCompanyDataSettingsRequest.cs
//
// PURPOSE:
// Changes the company data settings in Control (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class UpdatePlatformCompanyDataSettingsRequest
{
    public bool PaymentRuleOn { get; init; }

    public int ExportWindowDays { get; init; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultExportWindowDays;

    public bool DeletionOn { get; init; }

    public int DeleteAfterDays { get; init; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultDeleteAfterDays;

    public int UnpaidKeepDays { get; init; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultUnpaidKeepDays;

    public int CloseAfterDays { get; init; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultCloseAfterDays;

    public int ReminderDays { get; init; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultReminderDays;
}
