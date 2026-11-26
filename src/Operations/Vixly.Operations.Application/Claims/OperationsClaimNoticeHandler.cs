using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Messaging;

namespace Vixly.Operations.Application.Claims;

// =========================================================
// FILE: OperationsClaimNoticeHandler.cs
//
// PURPOSE:
// Sends the customer the email that staff wrote on its claim or decided it, with a link to the claim on the portal (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Read the notice, find the active customer, send the email in its language
//
// IMPORTANT NOTES:
// - No email for a customer no longer active, the company's own account, or without a portal address
// - The email says only that there is news and links to the claim; the words stay on the portal
// =========================================================
public sealed class OperationsClaimNoticeHandler : IOperationsOutboxHandler
{
    private readonly IOperationsCustomerRepository _customers;

    private readonly OperationsCustomerAccounts _accounts;

    public OperationsClaimNoticeHandler(IOperationsCustomerRepository customers, OperationsCustomerAccounts accounts)
    {
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
    }

    public string MessageType => OperationsClaimNotice.MessageType;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        OperationsClaimNotice notice = OperationsOutboxWriter.Read<OperationsClaimNotice>(message);

        if (string.IsNullOrWhiteSpace(notice.PortalSlug)
            || await _customers.GetAsync(notice.CustomerId, cancellationToken) is not { Status: OperationsCustomerStatus.Active, IsCompanyAccount: false } customer)
        {
            return;
        }

        await _accounts.SendAsync(customer, notice.Kind, _accounts.PortalPage(notice.PortalSlug, "/customer/claims/" + notice.ClaimId), cancellationToken);
    }
}
