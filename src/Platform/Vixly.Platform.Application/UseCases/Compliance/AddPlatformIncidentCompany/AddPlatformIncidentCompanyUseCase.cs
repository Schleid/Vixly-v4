using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentCompany;

// =========================================================
// FILE: AddPlatformIncidentCompanyUseCase.cs
//
// PURPOSE:
// Adds a company to those affected by an incident (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The company is found by its code
// =========================================================
public sealed class AddPlatformIncidentCompanyUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public AddPlatformIncidentCompanyUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<AddPlatformIncidentCompanyResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        AddPlatformIncidentCompanyRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: false, cancellationToken) is { } refused)
        {
            return AddPlatformIncidentCompanyResponse.Failure(refused);
        }

        if (await _compliance.Store.GetIncidentAsync(request.IncidentId, cancellationToken) is not { } incident)
        {
            return AddPlatformIncidentCompanyResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        if (await _compliance.Records.FindTenantAsync(request.TenantCode, cancellationToken) is not { } tenant)
        {
            return AddPlatformIncidentCompanyResponse.Failure(PlatformComplianceErrors.CompanyRequired);
        }

        if ((await _compliance.Store.ListIncidentCompaniesAsync(incident.Id, cancellationToken)).Any(item => item.PlatformTenantId == tenant.Id))
        {
            return AddPlatformIncidentCompanyResponse.Failure(PlatformComplianceErrors.CompanyAlreadyListed);
        }

        try
        {
            incident.EnsureOpen();
            _compliance.Store.AddIncidentCompany(PlatformIncidentCompany.Add(incident.Id, tenant.Id, _compliance.UtcNow));
        }
        catch (DomainException exception)
        {
            return AddPlatformIncidentCompanyResponse.Failure(exception.Error);
        }

        _compliance.Audit(context.PlatformUserId, "platform.compliance.incident_company", nameof(PlatformIncident), incident.Id, new { tenant = tenant.Code });

        return await _compliance.SaveAsync(cancellationToken)
            ? AddPlatformIncidentCompanyResponse.Success()
            : AddPlatformIncidentCompanyResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
