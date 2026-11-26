using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsAccountPayment;

// =========================================================
// FILE: GetOperationsAccountPaymentUseCase.cs
//
// PURPOSE:
// Read a payment on a credit account, its receipt, or the receipt as a PDF (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.payments.take, ops.invoices.view or ops.customers.credit, at the payment's warehouse
// =========================================================
public sealed class GetOperationsAccountPaymentUseCase
{
    private readonly OperationsBillingDesk _desk;

    private readonly OperationsAccountReceipts _receipts;

    public GetOperationsAccountPaymentUseCase(OperationsBillingDesk desk, OperationsAccountReceipts receipts)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _receipts = receipts ?? throw new ArgumentNullException(nameof(receipts));
    }

    public async Task<GetOperationsAccountPaymentResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsAccountPaymentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> take, Error? _) = await _desk.OpenAsync(context, OperationsPermissions.PaymentsTake, cancellationToken);

        if (access is null)
        {
            return GetOperationsAccountPaymentResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        IReadOnlyList<OperationsWarehouse> seen = take.Concat(await _desk.WarehousesAsync(access, OperationsPermissions.InvoicesView, cancellationToken))
            .Concat(await _desk.WarehousesAsync(access, OperationsPermissions.CustomersCredit, cancellationToken)).ToList();

        if (await _receipts.ReadAsync(context.RequiredTenantId, request.AccountPaymentId, cancellationToken) is not { } receipt || seen.All(warehouse => warehouse.Id != receipt.Payment.WarehouseId))
        {
            return GetOperationsAccountPaymentResponse.Failure(OperationsCreditErrors.PaymentNotFound);
        }

        return GetOperationsAccountPaymentResponse.Success(receipt, request.Pdf ? _receipts.Render(receipt) : null);
    }
}
