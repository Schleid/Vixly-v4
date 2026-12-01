namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: IPlatformTenantDebtQueries.cs
//
// PURPOSE:
// Reads what a company owes Vixly (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Sum the unpaid and overdue invoices of one company
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public interface IPlatformTenantDebtQueries
{
    Task<PlatformTenantDebt> ForTenantAsync(Guid platformTenantId, DateTimeOffset utcNow, CancellationToken cancellationToken);
}
