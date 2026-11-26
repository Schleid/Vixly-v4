using Vixly.Operations.Application.Cards;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCardPayment;

// =========================================================
// FILE: GetMyOperationsCardPaymentUseCase.cs
//
// PURPOSE:
// A customer's card payment as it now stands, when they come back from Stripe's page (Slice 5F step 4).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Only the customer’s own charge; another’s answers "not found" (S-3)
// =========================================================
public sealed class GetMyOperationsCardPaymentUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly OperationsCardDesk _cards;

    private readonly IOperationsCardRepository _store;

    private readonly IOperationsBillingRepository _billing;

    private readonly IOperationsPaymentRepository _payments;

    public GetMyOperationsCardPaymentUseCase(
        IOperationsPaymentRepository payments,
        OperationsCustomerAccounts accounts,
        OperationsCardDesk cards,
        IOperationsCardRepository store,
        IOperationsBillingRepository billing)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _cards = cards ?? throw new ArgumentNullException(nameof(cards));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _billing = billing ?? throw new ArgumentNullException(nameof(billing));
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
    }

    public async Task<GetMyOperationsCardPaymentResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetMyOperationsCardPaymentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return GetMyOperationsCardPaymentResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _store.GetChargeAsync(request.ChargeId, cancellationToken) is not { } charge || charge.CustomerId != signedIn.Customer.Id)
        {
            return GetMyOperationsCardPaymentResponse.Failure(OperationsCardErrors.ChargeNotFound);
        }

        Vixly.Operations.Domain.Billing.OperationsInvoice? invoice = charge.InvoiceId is { } invoiceId ? await _billing.GetInvoiceAsync(invoiceId, cancellationToken) : null;

        if (invoice is null && !charge.OnAccount)
        {
            return GetMyOperationsCardPaymentResponse.Failure(OperationsCardErrors.ChargeNotFound);
        }

        if (charge.Status == OperationsCardChargeStatus.Started && await _cards.SecretKeyAsync(cancellationToken) is { } secret)
        {
            await _cards.RefreshAsync(secret, charge, cancellationToken);
        }

        // Credit accounts (owner, 2026-11-11): a card payment on the account names the customer's code, and leads to its receipt once paid.
        Guid? receipt = charge.OnAccount && charge.PaymentId is { } part ? (await _payments.GetPaymentAsync(part, cancellationToken))?.AccountPaymentId : null;
        return GetMyOperationsCardPaymentResponse.Success(invoice?.Id ?? Guid.Empty, invoice?.Number ?? signedIn.Customer.Code ?? string.Empty, charge.Status, charge.Amount,
            charge.CurrencyCode, charge.Status == OperationsCardChargeStatus.Started ? charge.PageUrl : null, charge.OnAccount, receipt);
    }
}
