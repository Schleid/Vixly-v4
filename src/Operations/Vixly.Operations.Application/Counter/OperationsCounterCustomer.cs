using Vixly.Operations.Domain.Customers;

namespace Vixly.Operations.Application.Counter;

// =========================================================
// FILE: OperationsCounterCustomer.cs
//
// PURPOSE:
// The customer as the front-desk clerk sees them (Slice 5C, C-5).
//
// RESPONSIBILITIES:
// - Carry who they are and how to reach them
//
// IMPORTANT NOTES:
// - Contact details only: no credit, balances or notes (C-9)
// =========================================================
public sealed record OperationsCounterCustomer(Guid Id, string? Code, string Name, string? CompanyName, string Phone, string Email, OperationsCustomerStatus Status)
{
    public static OperationsCounterCustomer Of(OperationsCustomer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        return new OperationsCounterCustomer(customer.Id, customer.Code, customer.FullName, customer.CompanyName, customer.Phone, customer.Email.Value,
            customer.Status) { IsCompanyAccount = customer.IsCompanyAccount };
    }

    // Owner, 2026-11-05 (C-1, C-3): the company's own account, for company shipments.
    public bool IsCompanyAccount { get; init; }
}
