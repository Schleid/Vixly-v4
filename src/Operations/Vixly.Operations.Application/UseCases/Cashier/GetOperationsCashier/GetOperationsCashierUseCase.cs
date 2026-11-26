using OperationsInvoice = Vixly.Operations.Domain.Billing.OperationsInvoice;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Cashier.GetOperationsCashier;

// =========================================================
// FILE: GetOperationsCashierUseCase.cs
//
// PURPOSE:
// The cashier (Slice 5F, C-2): find a customer by phone, email or code, or an invoice by its number or its shipment's or order's; their invoices to pay; the person's open drawers.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.payments.take, per warehouse
// - Invoices of the warehouses where the person takes payments only
// =========================================================
public sealed class GetOperationsCashierUseCase
{
    private readonly OperationsBillingDesk _desk;

    private readonly IOperationsBillingRepository _billing;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsPaymentRepository _payments;

    private readonly Vixly.Operations.Application.Customers.OperationsCustomerLookups _lookups;

    private readonly IOperationsCreditRepository _credit;

    public GetOperationsCashierUseCase(
        IOperationsCreditRepository credit,
        OperationsBillingDesk desk,
        IOperationsBillingRepository billing,
        IOperationsCustomerRepository customers,
        IOperationsPaymentRepository payments,
        Vixly.Operations.Application.Customers.OperationsCustomerLookups lookups)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _billing = billing ?? throw new ArgumentNullException(nameof(billing));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
        _lookups = lookups ?? throw new ArgumentNullException(nameof(lookups));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
    }

    public async Task<GetOperationsCashierResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsCashierRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> warehouses, Error? refused) = await _desk.OpenAsync(context, OperationsPermissions.PaymentsTake, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsCashierResponse.Failure(refused);
        }

        List<Guid> ids = warehouses.Select(warehouse => warehouse.Id).ToList();
        IReadOnlyList<OperationsCashDrawer> drawers = (await _payments.ListOpenDrawersAsync(access!.User.Id, cancellationToken)).Where(drawer => ids.Contains(drawer.WarehouseId)).ToList();
        IReadOnlyList<Vixly.Operations.Domain.Customers.OperationsCustomer> matches = Array.Empty<Vixly.Operations.Domain.Customers.OperationsCustomer>();
        Vixly.Operations.Domain.Customers.OperationsCustomer? customer = request.CustomerId is { } chosen ? await _customers.GetAsync(chosen, cancellationToken) : null;

        if (customer is null && request.Find?.Trim() is { Length: > 0 and <= 80 } find)
        {
            // An invoice, shipment or order number finds its customer; otherwise phone, email or customer code.
            // Found where it is paid: a freight-collect invoice at its destination (owner, 2026-11-05).
            if (await _billing.FindByNumberAsync(find.ToUpperInvariant(), cancellationToken) is { } invoice && ids.Contains(await _desk.PayingWarehouseAsync(invoice, cancellationToken)))
            {
                customer = await _customers.GetAsync(invoice.CustomerId, cancellationToken);
            }
            else if (!access.IsPartnerAgent)
            {
                // A partner agent finds only by a number of its own warehouse: never another customer by phone or email (R-8).
                // Owner, 2026-10-29: recorded, and limited per hour (design 4.4).
                (matches, Error? limit) = await _lookups.FindAsync(access, find, 10, cancellationToken);

                if (limit is not null)
                {
                    return GetOperationsCashierResponse.Failure(limit);
                }

                customer = matches.Count == 1 ? matches[0] : null;
            }
        }

        IReadOnlyList<OperationsInvoice> open = customer is null ? Array.Empty<OperationsInvoice>() : await _billing.ListOpenInvoicesAsync(customer.Id, ids, cancellationToken);

        // A partner agent sees a customer only while something is owed at its warehouse (R-8).
        if (access.IsPartnerAgent && open.Count == 0)
        {
            customer = null;
        }
        // Credit accounts (owner, 2026-11-11): the balance, to receive a payment on the account; never shown to a partner agent (R-8).
        decimal? balance = customer is not null && !access.IsPartnerAgent && await _credit.FindByCustomerAsync(customer.Id, cancellationToken) is not null
            ? (await _credit.ListAccountInvoicesAsync(new[] { customer.Id }, cancellationToken)).Where(invoice => invoice.ChargedToAccount).Sum(invoice => invoice.Owed)
            : null;
        return GetOperationsCashierResponse.Success(matches, customer, open, drawers, warehouses, balance);
    }
}
