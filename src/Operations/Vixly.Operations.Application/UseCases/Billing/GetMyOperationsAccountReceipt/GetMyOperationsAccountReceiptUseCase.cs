using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;

namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsAccountReceipt;

// =========================================================
// FILE: GetMyOperationsAccountReceiptUseCase.cs
//
// PURPOSE:
// The receipt of a payment on the customer's own credit account, as a PDF (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Only the customer's own payment; another's answers "not found" (S-3)
// =========================================================
public sealed class GetMyOperationsAccountReceiptUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly OperationsAccountReceipts _receipts;

    public GetMyOperationsAccountReceiptUseCase(OperationsCustomerAccounts accounts, OperationsAccountReceipts receipts)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _receipts = receipts ?? throw new ArgumentNullException(nameof(receipts));
    }

    public async Task<GetMyOperationsAccountReceiptResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetMyOperationsAccountReceiptRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return GetMyOperationsAccountReceiptResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        return await _receipts.ReadAsync(signedIn.Customer.TenantId, request.AccountPaymentId, cancellationToken) is { } receipt && receipt.Customer.Id == signedIn.Customer.Id
            ? GetMyOperationsAccountReceiptResponse.Success(_receipts.Render(receipt), receipt.Payment.Number + ".pdf")
            : GetMyOperationsAccountReceiptResponse.Failure(OperationsCreditErrors.PaymentNotFound);
    }
}
