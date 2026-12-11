using System.Globalization;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.UseCases.Compliance;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Messaging;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Messaging;

// =========================================================
// FILE: PlatformComplianceNoticeHandler.cs
//
// PURPOSE:
// Emails a company's owner about a new service provider, an incident, or a data request about its data (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load the company and the record; build the email's values in the company's language; send it
//
// IMPORTANT NOTES:
// - A company with no contact, or a record gone, sends nothing
// - Dates are written in the company's language
// =========================================================
public sealed class PlatformComplianceNoticeHandler : IPlatformOutboxHandler
{
    private readonly PlatformComplianceAdministration _compliance;

    private readonly IPlatformComplianceMailer _mailer;

    public PlatformComplianceNoticeHandler(PlatformComplianceAdministration compliance, IPlatformComplianceMailer mailer)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
        _mailer = mailer ?? throw new ArgumentNullException(nameof(mailer));
    }

    public string MessageType => PlatformMessageTypes.ComplianceNotice;

    public async Task HandleAsync(PlatformOutboxMessage message, CancellationToken cancellationToken)
    {
        PlatformComplianceNotice notice = PlatformOutboxWriter.Read<PlatformComplianceNotice>(message);
        PlatformTenant? tenant = await _compliance.Legal.Tenants.GetAsync(notice.PlatformTenantId, cancellationToken);

        if (tenant is null || tenant.Contacts.Count == 0)
        {
            return;
        }

        CultureInfo culture = CultureInfo.GetCultureInfo(tenant.DefaultLanguage.Value);
        PlatformComplianceMail? mail = notice.Kind switch
        {
            PlatformComplianceNotice.ProviderChange => await ProviderAsync(notice.RecordId, culture, cancellationToken),
            PlatformComplianceNotice.IncidentNotice => await IncidentAsync(notice.RecordId, tenant.Id, cancellationToken),
            PlatformComplianceNotice.RequestForwarded => await RequestAsync(notice.RecordId, culture, cancellationToken),
            _ => null
        };

        if (mail is not null)
        {
            await _mailer.SendAsync(tenant, tenant.ContactFor(PlatformTenantContactRole.Owner), mail, cancellationToken);
        }
    }

    private async Task<PlatformComplianceMail?> ProviderAsync(Guid providerId, CultureInfo culture, CancellationToken cancellationToken)
    {
        PlatformServiceProvider? provider = await _compliance.Store.GetProviderAsync(providerId, cancellationToken);
        return provider is null ? null : new PlatformComplianceMail(PlatformComplianceNotice.ProviderChange,
            new Dictionary<string, string>
            {
                ["provider"] = provider.Name,
                ["purpose"] = provider.Purpose,
                ["data"] = provider.DataReceived ?? "-",
                ["country"] = Country(provider.Country),
                ["date"] = provider.StartsOn.ToString("D", culture)
            },
            new Dictionary<string, string>());
    }

    private static string Country(string code)
    {
        try
        {
            return new RegionInfo(code).DisplayName;
        }
        catch (ArgumentException)
        {
            return code;
        }
    }

    private async Task<PlatformComplianceMail?> IncidentAsync(Guid incidentId, Guid tenantId, CancellationToken cancellationToken)
    {
        PlatformIncident? incident = await _compliance.Store.GetIncidentAsync(incidentId, cancellationToken);
        PlatformIncidentCompany? company = (await _compliance.Store.ListIncidentCompaniesAsync(incidentId, cancellationToken)).FirstOrDefault(item => item.PlatformTenantId == tenantId);
        return incident is null || company?.NoticeText is null ? null : new PlatformComplianceMail(PlatformComplianceNotice.IncidentNotice,
            new Dictionary<string, string> { ["title"] = incident.Title, ["text"] = company.NoticeText }, new Dictionary<string, string>());
    }

    private async Task<PlatformComplianceMail?> RequestAsync(Guid requestId, CultureInfo culture, CancellationToken cancellationToken)
    {
        PlatformDataRequest? request = await _compliance.Store.GetRequestAsync(requestId, cancellationToken);
        return request is null ? null : new PlatformComplianceMail(PlatformComplianceNotice.RequestForwarded,
            new Dictionary<string, string>
            {
                ["requester"] = request.RequesterName + (request.RequesterContact is { } contact ? " (" + contact + ")" : string.Empty),
                ["details"] = request.Details,
                ["date"] = request.ReceivedOn.ToString("D", culture)
            },
            new Dictionary<string, string> { ["kind"] = "ui.compliance.request_kind." + request.Kind.ToString().ToLowerInvariant() });
    }
}
