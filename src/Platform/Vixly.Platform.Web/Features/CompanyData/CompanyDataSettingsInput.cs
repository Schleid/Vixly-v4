namespace Vixly.Platform.Web.Features.CompanyData;

// =========================================================
// FILE: CompanyDataSettingsInput.cs
//
// PURPOSE:
// What is typed on the company data settings page (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Hold the payment rule switch and the export window
//
// IMPORTANT NOTES:
// - The domain checks the bounds
// =========================================================
public sealed class CompanyDataSettingsInput
{
    public bool PaymentRuleOn { get; set; }

    public int ExportWindowDays { get; set; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultExportWindowDays;

    public bool DeletionOn { get; set; }

    public int DeleteAfterDays { get; set; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultDeleteAfterDays;

    public int UnpaidKeepDays { get; set; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultUnpaidKeepDays;

    public int CloseAfterDays { get; set; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultCloseAfterDays;

    public int ReminderDays { get; set; } = Vixly.Platform.Domain.CompanyData.PlatformCompanyDataSettings.DefaultReminderDays;
}
