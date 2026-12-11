using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Messaging;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsNoticeHandler.cs
//
// PURPOSE:
// Sends one customer the email that new terms took effect (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Read the notice and email the customer, with a link to the terms on the company's website
//
// IMPORTANT NOTES:
// - Runs from the outbox, so a mail outage never loses it
// - A customer who is no longer active gets nothing
// =========================================================
public sealed class OperationsCustomerTermsNoticeHandler : IOperationsOutboxHandler
{
    private readonly IOperationsCustomerRepository _customers;

    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCustomerTermsRepository? _terms;

    public OperationsCustomerTermsNoticeHandler(IOperationsCustomerRepository customers, OperationsCustomerAccounts accounts, IOperationsCustomerTermsRepository? terms = null)
    {
        _terms = terms;
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
    }

    public string MessageType => OperationsCustomerTermsMessages.Changed;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        OperationsCustomerTermsNotice notice = OperationsOutboxWriter.Read<OperationsCustomerTermsNotice>(message);

        if (string.IsNullOrWhiteSpace(notice.PortalSlug)
            || await _customers.GetAsync(notice.CustomerId, cancellationToken) is not { Status: OperationsCustomerStatus.Active } customer)
        {
            return;
        }

        // Owner, 2026-12-03 (email check E-2b): the date the terms apply from, in the customer's language.
        DateTimeOffset? effective = _terms is null ? null : (await _terms.GetAsync(notice.DocumentId, cancellationToken))?.EffectiveUtc;
        string date = (effective ?? message.CreatedUtc).UtcDateTime.ToString("D", System.Globalization.CultureInfo.GetCultureInfo(customer.PreferredLanguage.Value));
        await _accounts.SendAsync(customer, OperationsCustomerMailKind.TermsChanged, _accounts.PortalPage(notice.PortalSlug, "/" + customer.PreferredLanguage.Value + "/terms"),
            new Dictionary<string, string>(StringComparer.Ordinal) { ["date"] = date }, new Dictionary<string, string>(StringComparer.Ordinal), cancellationToken);
    }
}
