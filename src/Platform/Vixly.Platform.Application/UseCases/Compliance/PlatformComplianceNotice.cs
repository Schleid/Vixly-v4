namespace Vixly.Platform.Application.UseCases.Compliance;

// =========================================================
// FILE: PlatformComplianceNotice.cs
//
// PURPOSE:
// The outbox message behind a compliance email to one company (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the kind, the company and the record the email is about
//
// IMPORTANT NOTES:
// - Sent once per company by PlatformComplianceNoticeHandler
// =========================================================
public sealed record PlatformComplianceNotice(string Kind, Guid PlatformTenantId, Guid RecordId, DateTimeOffset OccurredUtc)
{
    public const string ProviderChange = "provider_change";

    public const string IncidentNotice = "incident_notice";

    public const string RequestForwarded = "data_request_forwarded";
}
