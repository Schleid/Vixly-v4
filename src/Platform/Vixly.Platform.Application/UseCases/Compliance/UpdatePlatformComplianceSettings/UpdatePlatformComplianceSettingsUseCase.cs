using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.UpdatePlatformComplianceSettings;

// =========================================================
// FILE: UpdatePlatformComplianceSettingsUseCase.cs
//
// PURPOSE:
// Changes the legal periods Control works with (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs the second factor; applies to records opened after the change
// =========================================================
public sealed class UpdatePlatformComplianceSettingsUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public UpdatePlatformComplianceSettingsUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<UpdatePlatformComplianceSettingsResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        UpdatePlatformComplianceSettingsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: true, cancellationToken) is { } refused)
        {
            return UpdatePlatformComplianceSettingsResponse.Failure(refused);
        }

        PlatformComplianceSettings? settings = await _compliance.Store.GetSettingsAsync(cancellationToken);

        if (settings is null)
        {
            settings = PlatformComplianceSettings.Defaults(_compliance.UtcNow);
            _compliance.Store.AddSettings(settings);
        }

        try
        {
            settings.Change(request.ProviderNoticeDays, request.DataRequestDays, request.IncidentCompanyHours, request.IncidentAuthorityDays, _compliance.UtcNow);
        }
        catch (DomainException exception)
        {
            return UpdatePlatformComplianceSettingsResponse.Failure(exception.Error);
        }

        _compliance.Audit(context.PlatformUserId, "platform.compliance.settings_changed", nameof(PlatformComplianceSettings), settings.Id,
            new { request.ProviderNoticeDays, request.DataRequestDays, request.IncidentCompanyHours, request.IncidentAuthorityDays });

        return await _compliance.SaveAsync(cancellationToken)
            ? UpdatePlatformComplianceSettingsResponse.Success()
            : UpdatePlatformComplianceSettingsResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
