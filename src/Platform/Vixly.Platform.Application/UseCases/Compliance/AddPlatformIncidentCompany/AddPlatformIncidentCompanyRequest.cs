namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentCompany;

// =========================================================
// FILE: AddPlatformIncidentCompanyRequest.cs
//
// PURPOSE:
// Adds a company to those affected by an incident (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AddPlatformIncidentCompanyRequest
{
    public Guid IncidentId { get; init; }

    public string? TenantCode { get; init; }
}
