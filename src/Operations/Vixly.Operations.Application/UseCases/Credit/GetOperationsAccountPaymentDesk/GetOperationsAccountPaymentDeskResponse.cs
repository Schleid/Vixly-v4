using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Errors;
using OperationsInvoice = Vixly.Operations.Domain.Billing.OperationsInvoice;

namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsAccountPaymentDesk;

// =========================================================
// FILE: GetOperationsAccountPaymentDeskResponse.cs
//
// PURPOSE:
// Read what the cashier needs to receive a payment on a credit account (credit accounts, owner, 2026-11-11, section 4).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsAccountPaymentDeskResponse
{
    private GetOperationsAccountPaymentDeskResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCustomer Customer { get; private init; } = null!;

    public OperationsCreditAccount Account { get; private init; } = null!;

    // What the payment goes to, in the order it is paid (A-4).
    public IReadOnlyList<OperationsInvoice> Items { get; private init; } = Array.Empty<OperationsInvoice>();

    public OperationsCreditPosition Position { get; private init; } = null!;

    public OperationsTenantSettings Settings { get; private init; } = null!;

    public IReadOnlyList<OperationsPaymentMethod> Methods { get; private init; } = Array.Empty<OperationsPaymentMethod>();

    // Where the person takes payments, and their open drawers there.
    public IReadOnlyList<OperationsWarehouse> Warehouses { get; private init; } = Array.Empty<OperationsWarehouse>();

    public IReadOnlyList<OperationsCashDrawer> Drawers { get; private init; } = Array.Empty<OperationsCashDrawer>();

    public IReadOnlyList<OperationsAccountPayment> Payments { get; private init; } = Array.Empty<OperationsAccountPayment>();

    public DateOnly Today { get; private init; }

    public static GetOperationsAccountPaymentDeskResponse Success(OperationsCustomer customer, OperationsCreditAccount account, IReadOnlyList<OperationsInvoice> items,
        OperationsCreditPosition position, OperationsTenantSettings settings, IReadOnlyList<OperationsPaymentMethod> methods, IReadOnlyList<OperationsWarehouse> warehouses,
        IReadOnlyList<OperationsCashDrawer> drawers, IReadOnlyList<OperationsAccountPayment> payments, DateOnly today)
    {
        return new GetOperationsAccountPaymentDeskResponse
        {
            Succeeded = true, Customer = customer, Account = account, Items = items, Position = position, Settings = settings, Methods = methods, Warehouses = warehouses,
            Drawers = drawers, Payments = payments, Today = today
        };
    }

    public static GetOperationsAccountPaymentDeskResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsAccountPaymentDeskResponse { Error = error };
    }
}
