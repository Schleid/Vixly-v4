using Vixly.Platform.Application.UseCases.Compliance;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformComplianceMailer.cs
//
// PURPOSE:
// Sends the legal team's notices to a company's owner (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Send a new-provider notice, an incident notice or a forwarded data request in the company's language
//
// IMPORTANT NOTES:
// - Through Vixly's mail server; the texts are email.legal.<kind>.*
// =========================================================
public interface IPlatformComplianceMailer
{
    Task SendAsync(PlatformTenant tenant, PlatformTenantContact recipient, PlatformComplianceMail mail, CancellationToken cancellationToken);
}
