using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.RecordPlatformProviderObjection;

// =========================================================
// FILE: RecordPlatformProviderObjectionUseCase.cs
//
// PURPOSE:
// Records a company's objection to a service provider (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The company is found by its code
// =========================================================
public sealed class RecordPlatformProviderObjectionUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public RecordPlatformProviderObjectionUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<RecordPlatformProviderObjectionResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        RecordPlatformProviderObjectionRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: false, cancellationToken) is { } refused)
        {
            return RecordPlatformProviderObjectionResponse.Failure(refused);
        }

        if (await _compliance.Store.GetProviderAsync(request.ProviderId, cancellationToken) is not { } provider)
        {
            return RecordPlatformProviderObjectionResponse.Failure(PlatformComplianceErrors.NotFound);
        }

        if (await _compliance.Records.FindTenantAsync(request.TenantCode, cancellationToken) is not { } tenant)
        {
            return RecordPlatformProviderObjectionResponse.Failure(PlatformComplianceErrors.CompanyRequired);
        }

        PlatformProviderObjection objection;

        try
        {
            objection = PlatformProviderObjection.Record(provider.Id, tenant.Id, request.Note, context.PlatformUserId, _compliance.UtcNow);
        }
        catch (DomainException exception)
        {
            return RecordPlatformProviderObjectionResponse.Failure(exception.Error);
        }

        _compliance.Store.AddObjection(objection);
        _compliance.Audit(context.PlatformUserId, "platform.compliance.objection_recorded", nameof(PlatformServiceProvider), provider.Id, new { tenant = tenant.Code }, objection.Note);

        return await _compliance.SaveAsync(cancellationToken)
            ? RecordPlatformProviderObjectionResponse.Success()
            : RecordPlatformProviderObjectionResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
