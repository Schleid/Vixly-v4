using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Billing;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsSignatureReminders.cs
//
// PURPOSE:
// Reminds customers who have not signed their account terms, 3 and 7 days after they were asked (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - Find the accounts asked to sign 3 or more days ago with fewer than two reminders
// - Send the reminder that is due and count it
//
// IMPORTANT NOTES:
// - Run every hour by the statement worker; each reminder is sent once
// =========================================================
public sealed class OperationsSignatureReminders
{
    private const int Batch = 500;

    private readonly IOperationsCreditRepository _credit;

    private readonly OperationsCreditContracts _contracts;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OperationsSignatureReminders(IOperationsCreditRepository credit, OperationsCreditContracts contracts, IOperationsUnitOfWork unitOfWork)
    {
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _contracts = contracts ?? throw new ArgumentNullException(nameof(contracts));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<int> SendAsync(Guid tenantId, string portalSlug, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        int sent = 0;

        foreach (OperationsCreditAccount account in await _credit.ListAskedToSignBeforeAsync(utcNow.AddDays(-3), Batch, cancellationToken))
        {
            // The first after 3 days, the second after 7.
            if (account.SignatureReminders == 1 && account.SignatureRequestedUtc > utcNow.AddDays(-7))
            {
                continue;
            }

            account.Reminded(utcNow);
            _contracts.Tell(tenantId, account, OperationsCreditSignatureNotice.Reminder, null, portalSlug);
            sent++;
        }

        if (sent > 0)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return sent;
    }
}
