using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount;

// =========================================================
// FILE: PayMyOperationsAccountUseCase.cs
//
// PURPOSE:
// The customer pays its credit account by Zelle or bank transfer on the portal (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
// - The details to pay with; then the payment the customer reports, recorded on the account and waiting in Payments to verify
//
// IMPORTANT NOTES:
// - The signed-in customer's own account only; any amount up to the balance
// - Only the ways the company offers on the portal
// =========================================================
public sealed class PayMyOperationsAccountUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsPaymentRepository _payments;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAccountTaking _taking;

    private readonly OperationsOutboxWriter _outbox;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public PayMyOperationsAccountUseCase(OperationsCustomerAccounts accounts, IOperationsCreditRepository credit, IOperationsPaymentRepository payments, IOperationsSettingsRepository settings,
        OperationsAccountTaking taking, OperationsOutboxWriter outbox, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _taking = taking ?? throw new ArgumentNullException(nameof(taking));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<PayMyOperationsAccountResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        PayMyOperationsAccountRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return PayMyOperationsAccountResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        OperationsCustomer customer = signedIn.Customer;

        if (await _credit.FindByCustomerAsync(customer.Id, cancellationToken) is null)
        {
            return PayMyOperationsAccountResponse.Failure(OperationsCreditErrors.NotFound);
        }

        // Sent twice: what the first did.
        if (request.Report && request.RequestKey != Guid.Empty && await _payments.FindAccountPaymentByKeyAsync(request.RequestKey, cancellationToken) is { } already
            && already.CustomerId == customer.Id)
        {
            return PayMyOperationsAccountResponse.Reported(already.Id, already.Number);
        }

        OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);

        if (request.Method is not (OperationsPaymentMethod.Zelle or OperationsPaymentMethod.BankTransfer) || settings?.OffersOnPortal(request.Method, false) != true)
        {
            return PayMyOperationsAccountResponse.Failure(OperationsPaymentErrors.MethodNotAccepted);
        }

        (IReadOnlyList<Domain.Billing.OperationsInvoice> _, decimal balance) = await _taking.BalanceAsync(customer.Id, cancellationToken);

        if (request.Amount <= 0m || decimal.Round(request.Amount, 2) != request.Amount)
        {
            return PayMyOperationsAccountResponse.Failure(balance <= 0m ? OperationsPaymentErrors.NothingOwed : OperationsPaymentErrors.AmountInvalid);
        }

        if (request.Amount > balance)
        {
            return PayMyOperationsAccountResponse.Failure(OperationsCreditErrors.PaymentAboveBalance);
        }

        string language = customer.PreferredLanguage.Value;
        string memo = customer.Code ?? customer.FullName;

        if (!request.Report)
        {
            return request.Method == OperationsPaymentMethod.Zelle
                ? PayMyOperationsAccountResponse.Success(memo, request.Amount, settings.CurrencyCode, settings.ZelleTerms(language), settings.ZelleTag, settings.ZelleContact,
                    settings.ZelleName, settings.ZelleQrKey is not null)
                : PayMyOperationsAccountResponse.Success(memo, request.Amount, settings.CurrencyCode, settings.BankTransferInstructions(language), null, null, null, false);
        }

        if (string.IsNullOrWhiteSpace(request.Reference))
        {
            return PayMyOperationsAccountResponse.Failure(OperationsPaymentErrors.ReferenceRequired);
        }

        OperationsAccountPayment payment;

        try
        {
            (payment, IReadOnlyList<OperationsPayment> _) = await _taking.TakeAsync(customer.TenantId, customer.Id, settings.CurrencyCode, null,
                new[] { new OperationsTenderDraft(request.Method, request.Amount, null, request.Reference) }, null, request.TermsAccepted, OperationsAccountPaymentChannel.Portal, null,
                request.RequestKey == Guid.Empty ? Guid.NewGuid() : request.RequestKey, _accounts.UtcNow, cancellationToken);
        }
        catch (DomainException exception)
        {
            return PayMyOperationsAccountResponse.Failure(exception.Error);
        }

        _outbox.Write(OperationsAccountPaymentNotice.MessageType, customer.TenantId, payment.Id, new OperationsAccountPaymentNotice(customer.Id, payment.Id, string.Empty));
        _audit.Record(null, "ops.credit.payment_reported_by_customer", nameof(OperationsAccountPayment), payment.Id,
            after: new { customer = customer.Code, number = payment.Number, method = request.Method.ToString(), payment.Total });

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? PayMyOperationsAccountResponse.Reported(payment.Id, payment.Number)
            : PayMyOperationsAccountResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
