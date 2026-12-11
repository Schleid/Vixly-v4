using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsReaders.cs
//
// PURPOSE:
// Who may see a customer's acceptance of the company's terms (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Say whether a staff member reads it
//
// IMPORTANT NOTES:
// - Those who serve the counter or look after customers; nobody else
// =========================================================
public static class OperationsCustomerTermsReaders
{
    public static bool May(OperationsAccessView access)
    {
        ArgumentNullException.ThrowIfNull(access);
        return access.Has(OperationsPermissions.CounterServe) || access.HasTenantWide(OperationsPermissions.CustomersView) || access.Has(OperationsPermissions.CustomersManage);
    }
}
