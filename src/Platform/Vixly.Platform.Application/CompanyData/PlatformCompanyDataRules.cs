using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Tenants;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataRules.cs
//
// PURPOSE:
// The rules on a company’s data: who may export it and when (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Read the settings (their defaults until someone saves them)
// - Say why a closed company’s export cannot be prepared now
// - Say whether an open company’s Owner may export
//
// IMPORTANT NOTES:
// - The payment rule, once on: an open company exports only with nothing overdue; a closed one only once everything is paid
// - After a late payment the export window runs from the day the account was settled
// =========================================================
public sealed class PlatformCompanyDataRules
{
    private readonly IPlatformCompanyDataSettingsRepository _settings;

    private readonly IPlatformTenantDebtQueries _debt;

    public PlatformCompanyDataRules(IPlatformCompanyDataSettingsRepository settings, IPlatformTenantDebtQueries debt)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _debt = debt ?? throw new ArgumentNullException(nameof(debt));
    }

    // The saved row, or the defaults (not saved) until someone changes them.
    public async Task<PlatformCompanyDataSettings> SettingsAsync(DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        await _settings.FindAsync(cancellationToken) ?? PlatformCompanyDataSettings.Create(utcNow);

    public Task<PlatformTenantDebt> DebtAsync(Guid platformTenantId, DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        _debt.ForTenantAsync(platformTenantId, utcNow, cancellationToken);

    // Why a closed company's export cannot be prepared now, or null.
    public async Task<Error?> ClosedExportRefusalAsync(PlatformTenant tenant, IReadOnlyList<PlatformTenantDataExport> newest, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(newest);

        if (tenant.Status is not (PlatformTenantStatus.Deactivated or PlatformTenantStatus.Banned))
        {
            return PlatformTenantDataExportErrors.NotClosed;
        }

        PlatformCompanyDataSettings settings = await SettingsAsync(utcNow, cancellationToken);
        DateTimeOffset windowStart = tenant.StatusChangedUtc;

        if (settings.PaymentRuleOn)
        {
            PlatformTenantDebt debt = await DebtAsync(tenant.Id, utcNow, cancellationToken);

            if (debt.OwesAnything)
            {
                return PlatformTenantDataExportErrors.BalanceOwed(PlatformTenantDebt.Text(debt.Owed));
            }

            if (debt.LastSettledUtc > windowStart)
            {
                windowStart = debt.LastSettledUtc.Value;
            }
        }

        if (windowStart.AddDays(settings.ExportWindowDays) < utcNow)
        {
            return PlatformTenantDataExportErrors.WindowOverAfter(settings.ExportWindowDays);
        }

        return newest.Any(item => item.IsOpen(utcNow)) ? PlatformTenantDataExportErrors.AlreadyOpen : null;
    }

    // Whether an open company's Owner may export now, and what is overdue when not.
    public async Task<(bool Allowed, IReadOnlyList<PlatformMoneyItem> Overdue)> OpenExportAllowanceAsync(Guid platformTenantId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        if (!(await SettingsAsync(utcNow, cancellationToken)).PaymentRuleOn)
        {
            return (true, Array.Empty<PlatformMoneyItem>());
        }

        PlatformTenantDebt debt = await DebtAsync(platformTenantId, utcNow, cancellationToken);
        return (!debt.HasOverdue, debt.Overdue);
    }
}
