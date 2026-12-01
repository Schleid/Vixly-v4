using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Tenants.RequestPlatformTenantDataExport;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.UseCases.Tenants.ListPlatformTenantDataExports;

// =========================================================
// FILE: ListPlatformTenantDataExportsUseCase.cs
//
// PURPOSE:
// Shows the data exports asked for a company whose account ended (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Check platform.tenants.deactivate
// - Return the newest ten and why a new one cannot be asked now, if so
//
// IMPORTANT NOTES:
// - The records only: where it was sent and until when, never the data or the link
// =========================================================
public sealed class ListPlatformTenantDataExportsUseCase
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly IPlatformTenantRepository _tenants;

    private readonly IPlatformTenantDataExportRepository _exports;

    private readonly TimeProvider _timeProvider;

    private readonly Vixly.Platform.Application.CompanyData.PlatformCompanyDataRules _rules;

    public ListPlatformTenantDataExportsUseCase(IPlatformAuthorizationGate gate, IPlatformTenantRepository tenants, IPlatformTenantDataExportRepository exports, TimeProvider timeProvider,
        Vixly.Platform.Application.CompanyData.PlatformCompanyDataRules rules)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _exports = exports ?? throw new ArgumentNullException(nameof(exports));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ListPlatformTenantDataExportsResponse> ExecuteAsync(PlatformAuthorizationContext context, ListPlatformTenantDataExportsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _gate.AuthorizeAsync(context, PlatformPermissions.TenantsDeactivate, cancellationToken);

        if (await _tenants.GetAsync(request.PlatformTenantId, cancellationToken) is not { } tenant)
        {
            return ListPlatformTenantDataExportsResponse.Failure(PlatformCommonErrors.NotFound);
        }

        IReadOnlyList<PlatformTenantDataExport> items = await _exports.ListAsync(tenant.Id, 10, cancellationToken);
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        return ListPlatformTenantDataExportsResponse.Success(items, await _rules.ClosedExportRefusalAsync(tenant, items, utcNow, cancellationToken),
            tenant.Status is PlatformTenantStatus.Deactivated or PlatformTenantStatus.Banned);
    }
}
