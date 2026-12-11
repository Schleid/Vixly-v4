using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformServiceProvider;

// =========================================================
// FILE: AddPlatformServiceProviderUseCase.cs
//
// PURPOSE:
// Adds a service provider to the register, and tells every company when it will handle their data (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs the second factor; a provider is never deleted, only ended
// =========================================================
public sealed class AddPlatformServiceProviderUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public AddPlatformServiceProviderUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<AddPlatformServiceProviderResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        AddPlatformServiceProviderRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceManage, requireStepUp: true, cancellationToken) is { } refused)
        {
            return AddPlatformServiceProviderResponse.Failure(refused);
        }

        PlatformServiceProvider provider;

        try
        {
            provider = PlatformServiceProvider.Add(request.Name, request.Purpose, request.DataReceived, request.Country, request.Account, request.ContractLink, request.ProcessesCompanyData,
                request.StartsOn, request.AlreadyInUse, (await _compliance.SettingsAsync(cancellationToken)).ProviderNoticeDays, context.PlatformUserId, _compliance.UtcNow);
        }
        catch (DomainException exception)
        {
            return AddPlatformServiceProviderResponse.Failure(exception.Error);
        }

        _compliance.Store.AddProvider(provider);
        int told = 0;

        // A new provider of company data: every active company's owner is told, in their language (legal.provider_change).
        if (provider.ProcessesCompanyData && !request.AlreadyInUse)
        {
            foreach (Guid tenantId in await _compliance.Records.ListActiveTenantIdsAsync(cancellationToken))
            {
                _compliance.Notice(PlatformComplianceNotice.ProviderChange, tenantId, provider.Id);
                told++;
            }

            provider.NoticeSent(_compliance.UtcNow);
        }

        _compliance.Audit(context.PlatformUserId, "platform.compliance.provider_added", nameof(PlatformServiceProvider), provider.Id,
            new { name = provider.Name, companyData = provider.ProcessesCompanyData, starts = provider.StartsOn.ToString("O"), alreadyInUse = request.AlreadyInUse, told });

        return await _compliance.SaveAsync(cancellationToken)
            ? AddPlatformServiceProviderResponse.Success(provider.Id, told)
            : AddPlatformServiceProviderResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
