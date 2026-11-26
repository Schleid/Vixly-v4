using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Errors;
using OperationsInvoice = Vixly.Operations.Domain.Billing.OperationsInvoice;

namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsAccountPaymentDesk;

// =========================================================
// FILE: GetOperationsAccountPaymentDeskUseCase.cs
//
// PURPOSE:
// Read what the cashier needs to receive a payment on a credit account (credit accounts, owner, 2026-11-11, section 4).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
// - The balance, what is overdue, the charges in the order a payment goes to them, the ways to pay, the person's warehouses and drawers, the latest payments
//
// IMPORTANT NOTES:
// - ops.payments.take; never for a partner agent (R-8)
// - A card at the desk is not offered here yet (package 2)
// =========================================================
public sealed class GetOperationsAccountPaymentDeskUseCase
{
    private const int RecentPayments = 10;

    private readonly OperationsBillingDesk _desk;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsPaymentRepository _payments;

    private readonly OperationsCreditBook _book;

    private readonly IOperationsSettingsRepository _settings;

    private readonly TimeProvider _timeProvider;

    public GetOperationsAccountPaymentDeskUseCase(
        OperationsBillingDesk desk,
        IOperationsCustomerRepository customers,
        IOperationsCreditRepository credit,
        IOperationsPaymentRepository payments,
        OperationsCreditBook book,
        IOperationsSettingsRepository settings,
        TimeProvider timeProvider)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
        _book = book ?? throw new ArgumentNullException(nameof(book));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsAccountPaymentDeskResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsAccountPaymentDeskRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> warehouses, Error? refused) = await _desk.OpenAsync(context, OperationsPermissions.PaymentsTake, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsAccountPaymentDeskResponse.Failure(refused);
        }

        if (access!.IsPartnerAgent)
        {
            return GetOperationsAccountPaymentDeskResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _customers.GetAsync(request.CustomerId, cancellationToken) is not { } customer
            || await _credit.FindByCustomerAsync(customer.Id, cancellationToken) is not { } account)
        {
            return GetOperationsAccountPaymentDeskResponse.Failure(OperationsCreditErrors.NotFound);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        OperationsTenantSettings settings = await _settings.FindAsync(cancellationToken) ?? OperationsTenantSettings.CreateDefault(context.RequiredTenantId, utcNow);
        DateOnly today = OperationsCreditBook.Today(settings, utcNow);
        (IReadOnlyList<OperationsInvoice> items, OperationsCreditPosition position) = await _book.ReadAsync(account, customer.Id, today, cancellationToken);
        List<OperationsInvoice> charged = items.Where(item => item.ChargedToAccount).ToList();
        IReadOnlyList<OperationsInvoice> ordered = OperationsAccountPayment.Allocate(charged.Sum(item => item.Owed), charged).Select(share => share.Invoice).ToList();
        List<Guid> ids = warehouses.Select(warehouse => warehouse.Id).ToList();
        IReadOnlyList<OperationsCashDrawer> drawers = (await _payments.ListOpenDrawersAsync(access.User.Id, cancellationToken)).Where(drawer => ids.Contains(drawer.WarehouseId)).ToList();
        return GetOperationsAccountPaymentDeskResponse.Success(customer, account, ordered, position, settings,
            OperationsPaymentNames.Accepted(settings).Where(method => method != OperationsPaymentMethod.Card).ToList(), warehouses, drawers,
            await _payments.ListAccountPaymentsAsync(customer.Id, RecentPayments, cancellationToken), today);
    }
}
