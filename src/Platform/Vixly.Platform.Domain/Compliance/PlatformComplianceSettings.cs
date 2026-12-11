using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformComplianceSettings.cs
//
// PURPOSE:
// The legal periods Control works with (owner, 2026-12-03): notice of a new provider, answer to a data request, telling companies and authorities of an incident.
//
// RESPONSIBILITIES:
// - Hold one row of periods; defaults until the legal team changes them
//
// IMPORTANT NOTES:
// - (Legal): the defaults are proposals for TechCrafters' lawyer
// - A change applies to records opened after it
// =========================================================
public sealed class PlatformComplianceSettings : AuditableEntity
{
    public const string SingletonKey = "default";

    private PlatformComplianceSettings()
    {
        Key = SingletonKey;
    }

    private PlatformComplianceSettings(DateTimeOffset utcNow)
        : base(utcNow)
    {
        Key = SingletonKey;
        ProviderNoticeDays = PlatformComplianceLimits.DefaultProviderNoticeDays;
        DataRequestDays = PlatformComplianceLimits.DefaultDataRequestDays;
        IncidentCompanyHours = PlatformComplianceLimits.DefaultIncidentCompanyHours;
        IncidentAuthorityDays = PlatformComplianceLimits.DefaultIncidentAuthorityDays;
    }

    public string Key { get; private set; }

    public int ProviderNoticeDays { get; private set; }

    public int DataRequestDays { get; private set; }

    public int IncidentCompanyHours { get; private set; }

    public int IncidentAuthorityDays { get; private set; }

    public static PlatformComplianceSettings Defaults(DateTimeOffset utcNow) => new(utcNow);

    public void Change(int providerNoticeDays, int dataRequestDays, int incidentCompanyHours, int incidentAuthorityDays, DateTimeOffset utcNow)
    {
        if (providerNoticeDays < PlatformComplianceLimits.MinNoticeDays || providerNoticeDays > PlatformComplianceLimits.MaxPeriodDays
            || dataRequestDays < 1 || dataRequestDays > PlatformComplianceLimits.MaxPeriodDays
            || incidentCompanyHours < 1 || incidentCompanyHours > PlatformComplianceLimits.MaxPeriodHours
            || incidentAuthorityDays < 1 || incidentAuthorityDays > PlatformComplianceLimits.MaxPeriodDays)
        {
            throw new DomainException(PlatformComplianceErrors.PeriodInvalid);
        }

        ProviderNoticeDays = providerNoticeDays;
        DataRequestDays = dataRequestDays;
        IncidentCompanyHours = incidentCompanyHours;
        IncidentAuthorityDays = incidentAuthorityDays;
        MarkAsModified(utcNow);
    }
}
