using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsNotices.cs
//
// PURPOSE:
// Tells the active customers by email that new terms took effect, when the company asked for it at publishing (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Write one outbox notice per active customer, a batch per run
// - Keep the last customer done on the version, and mark the end
//
// IMPORTANT NOTES:
// - Run by the hourly reminder job for each company
// - A restart resumes after the last customer done: nobody gets it twice, except a batch that failed half way
// =========================================================
public sealed class OperationsCustomerTermsNotices
{
    private const int Batch = 500;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly OperationsOutboxWriter _outbox;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OperationsCustomerTermsNotices(IOperationsCustomerTermsRepository terms, OperationsOutboxWriter outbox, IOperationsUnitOfWork unitOfWork)
    {
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<int> SendAsync(Guid tenantId, string portalSlug, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(portalSlug);
        int sent = 0;

        foreach (OperationsCustomerTermsDocument document in await _terms.ListEmailDueAsync(utcNow, cancellationToken))
        {
            IReadOnlyList<Guid> customers = await _terms.ListActiveCustomerIdsAsync(document.EmailCursor, Batch, cancellationToken);

            foreach (Guid customerId in customers)
            {
                _outbox.Write(OperationsCustomerTermsMessages.Changed, tenantId, customerId, new OperationsCustomerTermsNotice(customerId, document.Id, portalSlug));
            }

            document.EmailProgress(customers.Count > 0 ? customers[^1] : null, customers.Count < Batch, utcNow);
            sent += customers.Count;

            if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
            {
                _unitOfWork.DiscardChanges();
                return 0;
            }
        }

        return sent;
    }
}
