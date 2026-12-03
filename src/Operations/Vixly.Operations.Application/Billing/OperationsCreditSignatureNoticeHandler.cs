using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Messaging;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsCreditSignatureNoticeHandler.cs
//
// PURPOSE:
// Emails the customer: please sign your account terms, a reminder, or the signed copy (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - A link to the signing page, or to the account with the signed copy attached
//
// IMPORTANT NOTES:
// - Only an active customer, never the company's own account
// - Without a portal address in the message, the company's own
// =========================================================
public sealed class OperationsCreditSignatureNoticeHandler : IOperationsOutboxHandler
{
    private readonly IOperationsCustomerRepository _customers;

    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsFileStore _files;

    private readonly IOperationsPlatformClient _platform;

    public OperationsCreditSignatureNoticeHandler(IOperationsCustomerRepository customers, OperationsCustomerAccounts accounts, IOperationsCreditRepository credit, IOperationsFileStore files,
        IOperationsPlatformClient platform)
    {
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _platform = platform ?? throw new ArgumentNullException(nameof(platform));
    }

    public string MessageType => OperationsCreditSignatureNotice.MessageType;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        OperationsCreditSignatureNotice notice = OperationsOutboxWriter.Read<OperationsCreditSignatureNotice>(message);
        string? slug = string.IsNullOrWhiteSpace(notice.PortalSlug) && message.TenantId is { } tenantId
            ? (await _platform.GetTenantAsync(tenantId, cancellationToken))?.Slug
            : notice.PortalSlug;

        if (string.IsNullOrWhiteSpace(slug)
            || await _customers.GetAsync(notice.CustomerId, cancellationToken) is not { Status: OperationsCustomerStatus.Active, IsCompanyAccount: false } customer)
        {
            return;
        }

        (string Name, string ContentType, byte[] Content)? attachment = null;

        if (notice.Kind == OperationsCreditSignatureNotice.SignedKind && notice.SignatureId is { } signatureId
            && await _credit.GetSignatureAsync(signatureId, cancellationToken) is { SignedFileKey: { } key }
            && await _files.ReadAsync(customer.TenantId, key, cancellationToken) is { } signed)
        {
            attachment = ("account-terms.pdf", "application/pdf", signed);
        }

        string path = notice.Kind == OperationsCreditSignatureNotice.SignedKind ? "/customer/account" : "/customer/account/sign";
        await _accounts.SendAsync(customer, notice.MailKind, _accounts.PortalPage(slug, path), new Dictionary<string, string>(StringComparer.Ordinal),
            new Dictionary<string, string>(StringComparer.Ordinal), cancellationToken, attachment);
    }
}
