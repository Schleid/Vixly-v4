using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformCompanyDataMailer.cs
//
// PURPOSE:
// Sends the emails about a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Send one email to one contact of the company, in the company’s language
//
// IMPORTANT NOTES:
// - Implemented by SMTP in Infrastructure
// =========================================================
public interface IPlatformCompanyDataMailer
{
    Task SendAsync(PlatformTenant tenant, PlatformTenantContact recipient, PlatformCompanyDataMail mail, CancellationToken cancellationToken);
}
