using System.Globalization;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsAccountReceipts.cs
//
// PURPOSE:
// Gathers and draws the receipt of a payment on a credit account (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - Load the payment, the customer, its parts on the invoices and the account's position now
// - Draw the PDF in the customer's language
//
// IMPORTANT NOTES:
// - No permission check here: the callers check (staff use cases, the notice handler)
// =========================================================
public sealed class OperationsAccountReceipts
{
    private readonly IOperationsPaymentRepository _payments;

    private readonly IOperationsBillingRepository _billing;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsLocationRepository _locations;

    private readonly OperationsCreditBook _book;

    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsBrandRepository _brands;

    private readonly IOperationsLabelRenderer _renderer;

    private readonly TimeProvider _timeProvider;

    public OperationsAccountReceipts(IOperationsPaymentRepository payments, IOperationsBillingRepository billing, IOperationsCustomerRepository customers, IOperationsCreditRepository credit,
        IOperationsLocationRepository locations, OperationsCreditBook book, IOperationsSettingsRepository settings, IOperationsBrandRepository brands, IOperationsLabelRenderer renderer,
        TimeProvider timeProvider)
    {
        _payments = payments ?? throw new ArgumentNullException(nameof(payments));
        _billing = billing ?? throw new ArgumentNullException(nameof(billing));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _book = book ?? throw new ArgumentNullException(nameof(book));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<OperationsAccountReceipt?> ReadAsync(Guid tenantId, Guid accountPaymentId, CancellationToken cancellationToken)
    {
        if (await _payments.GetAccountPaymentAsync(accountPaymentId, cancellationToken) is not { } payment
            || await _customers.GetAsync(payment.CustomerId, cancellationToken) is not { } customer)
        {
            return null;
        }

        OperationsTenantSettings settings = await _settings.FindAsync(cancellationToken) ?? OperationsTenantSettings.CreateDefault(tenantId, _timeProvider.GetUtcNow());
        List<OperationsAccountReceiptLine> lines = new();

        foreach (OperationsPayment part in await _payments.ListAccountPaymentPartsAsync(payment.Id, cancellationToken))
        {
            if (await _billing.GetInvoiceAsync(part.InvoiceId, cancellationToken) is { } invoice)
            {
                lines.Add(new OperationsAccountReceiptLine(invoice.Id, invoice.Number, invoice.Reference, invoice.Kind == OperationsInvoiceKind.Interest, part.Total, Math.Max(0m, invoice.Owed),
                    part.Tenders.Any(tender => tender.Status == OperationsTenderStatus.AwaitingConfirmation)));
            }
        }

        OperationsCreditAccount? account = await _credit.FindByCustomerAsync(customer.Id, cancellationToken);
        DateOnly today = OperationsCreditBook.Today(settings, _timeProvider.GetUtcNow());
        (IReadOnlyList<Domain.Billing.OperationsInvoice> _, OperationsCreditPosition position) = await _book.ReadAsync(account, customer.Id, today, cancellationToken);
        string warehouse = (await _locations.GetWarehouseAsync(payment.WarehouseId, cancellationToken))?.Name ?? string.Empty;
        return new OperationsAccountReceipt((await _brands.FindDisplayNameAsync(cancellationToken)) ?? string.Empty, warehouse, customer, payment, lines,
            Math.Max(0m, payment.BalanceBefore - payment.Total), account is null ? null : position.Available, OperationsTimeZones.Today(payment.TakenUtc, settings.TimeZone),
            OperationsPaymentNames.Others(settings));
    }

    public byte[] Render(OperationsAccountReceipt receipt)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        CultureInfo before = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(receipt.Customer.PreferredLanguage.Value);
            return _renderer.RenderAccountReceipt(receipt);
        }
        finally
        {
            CultureInfo.CurrentUICulture = before;
        }
    }
}
