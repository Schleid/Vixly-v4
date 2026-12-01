using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.CompanyData.ListPlatformTenantDeletions;

// =========================================================
// FILE: ListPlatformTenantDeletionsUseCase.cs
//
// PURPOSE:
// The deletion of a closed company’s data, as its page in Control shows it (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - platform.tenants.delete; hidden from everyone else as well as refused
// - Says whether automatic deletion is on, and what is owed with the payment rule on
// =========================================================
public sealed class ListPlatformTenantDeletionsUseCase
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly IPlatformTenantRepository _tenants;

    private readonly IPlatformTenantDeletionRepository _deletions;

    private readonly PlatformCompanyDataRules _rules;

    private readonly TimeProvider _timeProvider;

    public ListPlatformTenantDeletionsUseCase(IPlatformAuthorizationGate gate, IPlatformTenantRepository tenants, IPlatformTenantDeletionRepository deletions, PlatformCompanyDataRules rules, TimeProvider timeProvider)
    {
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _deletions = deletions ?? throw new ArgumentNullException(nameof(deletions));
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ListPlatformTenantDeletionsResponse> ExecuteAsync(PlatformAuthorizationContext context, ListPlatformTenantDeletionsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _gate.AuthorizeAsync(context, PlatformPermissions.TenantsDelete, cancellationToken);

        if (await _tenants.GetAsync(request.PlatformTenantId, cancellationToken) is not { } tenant)
        {
            return ListPlatformTenantDeletionsResponse.Failure(PlatformCommonErrors.NotFound);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        PlatformCompanyDataSettings settings = await _rules.SettingsAsync(utcNow, cancellationToken);
        PlatformTenantDebt debt = await _rules.DebtAsync(tenant.Id, utcNow, cancellationToken);
        return ListPlatformTenantDeletionsResponse.Success(await _deletions.ListAsync(tenant.Id, 10, cancellationToken), settings.DeletionOn,
            settings.PaymentRuleOn && debt.OwesAnything ? PlatformTenantDebt.Text(debt.Owed) : null);
    }
}
