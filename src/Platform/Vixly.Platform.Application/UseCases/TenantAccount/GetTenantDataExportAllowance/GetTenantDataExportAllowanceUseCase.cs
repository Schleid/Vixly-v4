using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Security;

namespace Vixly.Platform.Application.UseCases.TenantAccount.GetTenantDataExportAllowance;

// =========================================================
// FILE: GetTenantDataExportAllowanceUseCase.cs
//
// PURPOSE:
// Tells Operations whether an open company’s Owner may export its data now (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Apply the payment rule to the company named by the token
//
// IMPORTANT NOTES:
// - Allowed while the payment rule is off, or with nothing overdue
// - The company comes from the token, never from the caller
// =========================================================
public sealed class GetTenantDataExportAllowanceUseCase
{
    private readonly PlatformCompanyDataRules _rules;

    private readonly TimeProvider _timeProvider;

    public GetTenantDataExportAllowanceUseCase(PlatformCompanyDataRules rules, TimeProvider timeProvider)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetTenantDataExportAllowanceResponse> ExecuteAsync(PlatformTenantAuthorizationContext context, GetTenantDataExportAllowanceRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (bool allowed, IReadOnlyList<Vixly.Platform.Application.Queries.PlatformMoneyItem> overdue) =
            await _rules.OpenExportAllowanceAsync(context.PlatformTenantId, _timeProvider.GetUtcNow(), cancellationToken);
        return GetTenantDataExportAllowanceResponse.Success(allowed, overdue);
    }
}
