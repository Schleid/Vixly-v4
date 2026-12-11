using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceSettings;

// =========================================================
// FILE: GetPlatformComplianceSettingsUseCase.cs
//
// PURPOSE:
// Reads the legal periods Control works with (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Defaults until the legal team saves its own
// =========================================================
public sealed class GetPlatformComplianceSettingsUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public GetPlatformComplianceSettingsUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<GetPlatformComplianceSettingsResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        GetPlatformComplianceSettingsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return GetPlatformComplianceSettingsResponse.Failure(refused);
        }

        PlatformComplianceSettings settings = await _compliance.SettingsAsync(cancellationToken);
        return GetPlatformComplianceSettingsResponse.Success(settings.ProviderNoticeDays, settings.DataRequestDays, settings.IncidentCompanyHours, settings.IncidentAuthorityDays,
            await _compliance.CanManageAsync(context, cancellationToken));
    }
}
