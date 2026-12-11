using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.LogPlatformDataRequest;

// =========================================================
// FILE: LogPlatformDataRequestUseCase.cs
//
// PURPOSE:
// Logs a data request that reached TechCrafters, with its deadline (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The deadline uses the answer period in Control's settings
// =========================================================
public sealed class LogPlatformDataRequestUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public LogPlatformDataRequestUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<LogPlatformDataRequestResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        LogPlatformDataRequestRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: false, cancellationToken) is { } refused)
        {
            return LogPlatformDataRequestResponse.Failure(refused);
        }

        Guid? tenantId = null;

        if (!string.IsNullOrWhiteSpace(request.TenantCode))
        {
            if (await _compliance.Records.FindTenantAsync(request.TenantCode, cancellationToken) is not { } tenant)
            {
                return LogPlatformDataRequestResponse.Failure(PlatformComplianceErrors.CompanyRequired);
            }

            tenantId = tenant.Id;
        }

        PlatformDataRequest logged;

        try
        {
            logged = PlatformDataRequest.Log(request.ReceivedOn, request.RequesterName, request.RequesterContact, request.Channel, request.Kind, tenantId, request.Details,
                (await _compliance.SettingsAsync(cancellationToken)).DataRequestDays, context.PlatformUserId, _compliance.UtcNow);
        }
        catch (DomainException exception)
        {
            return LogPlatformDataRequestResponse.Failure(exception.Error);
        }

        _compliance.Store.AddRequest(logged);
        _compliance.Audit(context.PlatformUserId, "platform.compliance.request_logged", nameof(PlatformDataRequest), logged.Id,
            new { kind = logged.Kind.ToString(), company = request.TenantCode, due = logged.DueOn.ToString("O") });

        return await _compliance.SaveAsync(cancellationToken)
            ? LogPlatformDataRequestResponse.Success(logged.Id)
            : LogPlatformDataRequestResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
