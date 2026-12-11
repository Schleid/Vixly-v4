using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.CompanyData.GetPlatformCompanyDataSettings;

// =========================================================
// FILE: GetPlatformCompanyDataSettingsUseCase.cs
//
// PURPOSE:
// Company data settings in Control: the payment rule and the export window (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - platform.tenants.delete only; hidden from everyone else as well as refused
// =========================================================
public sealed class GetPlatformCompanyDataSettingsUseCase
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly PlatformCompanyDataRules _rules;

    private readonly TimeProvider _timeProvider;

    public GetPlatformCompanyDataSettingsUseCase(IPlatformAuthorizationGate gate, PlatformCompanyDataRules rules, TimeProvider timeProvider)
    {
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetPlatformCompanyDataSettingsResponse> ExecuteAsync(PlatformAuthorizationContext context, GetPlatformCompanyDataSettingsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _gate.AuthorizeAsync(context, PlatformPermissions.TenantsDelete, cancellationToken);
        return GetPlatformCompanyDataSettingsResponse.Success(await _rules.SettingsAsync(_timeProvider.GetUtcNow(), cancellationToken));
    }
}
