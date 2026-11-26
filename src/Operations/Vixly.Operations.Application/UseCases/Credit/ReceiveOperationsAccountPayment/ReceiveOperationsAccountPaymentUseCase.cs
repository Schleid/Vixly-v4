using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.Settings;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;
using OperationsInvoice = Vixly.Operations.Domain.Billing.OperationsInvoice;

namespace Vixly.Operations.Application.UseCases.Credit.ReceiveOperationsAccountPayment;

// =========================================================
// FILE: ReceiveOperationsAccountPaymentUseCase.cs
//
// PURPOSE:
// Receive a payment of any amount on a customer's credit account (credit accounts, owner, 2026-11-11, A-3, A-4, section 4).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
// - Record the payment with its own receipt number, then one payment on each invoice it goes to: interest first, then the oldest due date
//
// IMPORTANT NOTES:
// - ops.payments.take, at the warehouse chosen, never for a partner agent (R-8); cash only into the person's open drawer there
// - Up to the balance: paying more than is owed is refused for now (A-6 waits for a later package)
// - Zelle and bank transfer wait in Payments to verify, as for invoices
// =========================================================
public sealed class ReceiveOperationsAccountPaymentUseCase
{
    private readonly OperationsBillingDesk _desk;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsPaymentRepository _payments;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAccountTaking _taking;

    private readonly OperationsOutboxWriter _outbox;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    private readonly Vixly.Operations.Application.EmployeeDiscounts.OperationsEmployeeDiscounting _employees;

    public ReceiveOperationsAccountPaymentUseCase(
        Vixly.Operations.Application.EmployeeDiscounts.OperationsEmployeeDiscounting employees,
        OperationsBillingDesk desk,
        IOperationsCustomerRepository customers,
        IOperationsCreditRepository credit,
        IOperationsPaymentRepository payments,
        IOperationsSettingsRepository settings,
        OperationsAccountTaking taking,
        OperationsOutboxWriter outbox,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _employees = employees ?? throw new ArgumentNullException(nameof(employees));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _taking = taking ?? throw new ArgumentNullException(nameof(taking));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ReceiveOperationsAccountPaymentResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        ReceiveOperationsAccountPaymentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> warehouses, Error? refused) = await _desk.OpenAsync(context, OperationsPermissions.PaymentsTake, cancellationToken);

        if (refused is not null)
        {
            return ReceiveOperationsAccountPaymentResponse.Failure(refused);
        }

        if (request.RequestKey != Guid.Empty && await _payments.FindAccountPaymentByKeyAsync(request.RequestKey, cancellationToken) is { } already)
        {
            return ReceiveOperationsAccountPaymentResponse.Success(already.Id);
        }

        if (access!.IsPartnerAgent || warehouses.All(warehouse => warehouse.Id != request.WarehouseId))
        {
            return ReceiveOperationsAccountPaymentResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _customers.GetAsync(request.CustomerId, cancellationToken) is not { } customer || await _credit.FindByCustomerAsync(customer.Id, cancellationToken) is null)
        {
            return ReceiveOperationsAccountPaymentResponse.Failure(OperationsCreditErrors.NotFound);
        }

        // Owner, 2026-11-05 (E-7): a colleague takes an employee's payment for their own account.
        if (await _employees.IsOwnAsync(access!.User.Id, customer.Id, cancellationToken))
        {
            return ReceiveOperationsAccountPaymentResponse.Failure(Vixly.Operations.Domain.EmployeeDiscounts.OperationsEmployeeDiscountErrors.OwnAccount);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        OperationsTenantSettings settings = await _settings.FindAsync(cancellationToken) ?? OperationsTenantSettings.CreateDefault(context.RequiredTenantId, utcNow);

        // A card at the desk goes through the card page, for an invoice only, for now (package 2).
        if (request.Tenders.Any(tender => tender.Amount != 0m && (!settings.Accepts(tender.Method) || tender.Method == OperationsPaymentMethod.Card)))
        {
            return ReceiveOperationsAccountPaymentResponse.Failure(OperationsPaymentErrors.MethodNotAccepted);
        }

        OperationsCashDrawer? drawer = await _payments.FindOpenDrawerAsync(access.User.Id, request.WarehouseId, cancellationToken);
        Guid key = request.RequestKey == Guid.Empty ? Guid.NewGuid() : request.RequestKey;
        OperationsAccountPayment payment;
        IReadOnlyList<OperationsPayment> parts;

        try
        {
            (payment, parts) = await _taking.TakeAsync(context.RequiredTenantId, customer.Id, settings.CurrencyCode, request.WarehouseId, request.Tenders, drawer,
                request.ZelleTermsAccepted, OperationsAccountPaymentChannel.Staff, access.User.Id, key, utcNow, cancellationToken);
        }
        catch (DomainException exception)
        {
            return ReceiveOperationsAccountPaymentResponse.Failure(exception.Error);
        }

        _outbox.Write(OperationsAccountPaymentNotice.MessageType, context.RequiredTenantId, payment.Id, new OperationsAccountPaymentNotice(customer.Id, payment.Id, request.PortalSlug));
        _audit.Record(access.User.Id, "ops.credit.payment_received", nameof(OperationsAccountPayment), payment.Id,
            after: new
            {
                customer = customer.Code,
                number = payment.Number,
                total = payment.Total,
                balance = payment.BalanceBefore,
                tenders = payment.Tenders.Select(tender => new { method = tender.Method.ToString(), tender.Amount }),
                invoices = parts.Select(part => new { part.Number, part.InvoiceId, part.Total })
            });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return ReceiveOperationsAccountPaymentResponse.Success(payment.Id);
        }

        // Sent twice at the same instant: the first took it; otherwise the account changed meanwhile.
        _unitOfWork.DiscardChanges();
        return await _payments.FindAccountPaymentByKeyAsync(key, cancellationToken) is { } made
            ? ReceiveOperationsAccountPaymentResponse.Success(made.Id)
            : ReceiveOperationsAccountPaymentResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
