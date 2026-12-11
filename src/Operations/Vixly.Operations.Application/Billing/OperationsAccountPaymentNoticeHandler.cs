using System.Globalization;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Messaging;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsAccountPaymentNoticeHandler.cs
//
// PURPOSE:
// Emails the customer the receipt of a payment on its credit account (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - The amount, the receipt number and the balance left; the receipt attached; a link to the account on the portal
//
// IMPORTANT NOTES:
// - Only an active customer, never the company's own account
// =========================================================
public sealed class OperationsAccountPaymentNoticeHandler : IOperationsOutboxHandler
{
    private readonly IOperationsCustomerRepository _customers;

    private readonly OperationsCustomerAccounts _accounts;

    private readonly OperationsAccountReceipts _receipts;

    private readonly IOperationsPlatformClient _platform;

    public OperationsAccountPaymentNoticeHandler(IOperationsCustomerRepository customers, OperationsCustomerAccounts accounts, OperationsAccountReceipts receipts,
        IOperationsPlatformClient platform)
    {
        _platform = platform ?? throw new ArgumentNullException(nameof(platform));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _receipts = receipts ?? throw new ArgumentNullException(nameof(receipts));
    }

    public string MessageType => OperationsAccountPaymentNotice.MessageType;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        OperationsAccountPaymentNotice notice = OperationsOutboxWriter.Read<OperationsAccountPaymentNotice>(message);

        // Paid by card (Stripe's webhook has no portal address): the company's own (package 2).
        string? slug = string.IsNullOrWhiteSpace(notice.PortalSlug) && message.TenantId is { } tenantId
            ? (await _platform.GetTenantAsync(tenantId, cancellationToken))?.Slug
            : notice.PortalSlug;

        if (string.IsNullOrWhiteSpace(slug)
            || await _customers.GetAsync(notice.CustomerId, cancellationToken) is not { Status: OperationsCustomerStatus.Active, IsCompanyAccount: false } customer
            || await _receipts.ReadAsync(message.TenantId ?? Guid.Empty, notice.AccountPaymentId, cancellationToken) is not { } receipt)
        {
            return;
        }

        CultureInfo culture = CultureInfo.GetCultureInfo(customer.PreferredLanguage.Value);
        string Money(decimal amount) => amount.ToString("N2", culture) + " " + receipt.Payment.CurrencyCode;
        Dictionary<string, string> extra = new(StringComparer.Ordinal)
        {
            ["amount"] = Money(receipt.Payment.Total),
            ["number"] = receipt.Payment.Number,
            ["balance"] = Money(receipt.BalanceAfter)
        };
        await _accounts.SendAsync(customer, OperationsAccountPaymentNotice.Kind, _accounts.PortalPage(slug, "/customer/account"), extra,
            new Dictionary<string, string>(StringComparer.Ordinal), cancellationToken, (receipt.Payment.Number + ".pdf", "application/pdf", _receipts.Render(receipt)));
    }
}
