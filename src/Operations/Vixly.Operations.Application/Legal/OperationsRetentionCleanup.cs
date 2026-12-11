using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Legal;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsRetentionCleanup.cs
//
// PURPOSE:
// Applies one company's keeping periods: anonymises closed accounts, removes photos and signatures, conversation words and the text message log (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Run at most once in 20 hours per company
// - Skip a closed account that still has something open (counted as waiting)
// - Record the run with its counts and in the audit
//
// IMPORTANT NOTES:
// - Runs in the company's scope (the nightly job enters it)
// - A batch per kind per run; what is left goes the next night
// - Files are deleted only once the rows are saved
// =========================================================
public sealed class OperationsRetentionCleanup
{
    public const int Batch = 500;

    public static readonly TimeSpan Pause = TimeSpan.FromHours(20);

    private readonly IOperationsRetentionStore _store;

    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsPersonData _person;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OperationsRetentionCleanup(IOperationsRetentionStore store, IOperationsSettingsRepository settings, IOperationsCustomerRepository customers, IOperationsPersonData person,
        IOperationsFileStore files, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _person = person ?? throw new ArgumentNullException(nameof(person));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    // Null when the company keeps everything or already ran in the last 20 hours.
    public async Task<OperationsRetentionCounts?> RunAsync(Guid tenantId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        if (await _settings.FindAsync(cancellationToken) is not { KeepsAnyPeriod: true } settings
            || (await _store.LastRunAsync(cancellationToken) is { } last && utcNow - last < Pause))
        {
            return null;
        }

        (int accounts, int waiting) = settings.KeepClosedAccountsMonths is { } closed ? await AccountsAsync(utcNow.AddMonths(-closed), utcNow, cancellationToken) : (0, 0);
        int photos = 0;

        if (settings.KeepPhotosMonths is { } photoMonths)
        {
            IReadOnlyList<string> keys = await _store.ForgetPhotosAsync(utcNow.AddMonths(-photoMonths), Batch, utcNow, cancellationToken);

            if (keys.Count > 0 && await _unitOfWork.SaveChangesAsync(cancellationToken))
            {
                foreach (string key in keys)
                {
                    await _files.DeleteAsync(tenantId, key, cancellationToken);
                }

                photos = keys.Count;
            }
        }

        int conversations = settings.KeepConversationsMonths is { } talkMonths
            ? await _store.ForgetConversationsAsync(utcNow.AddMonths(-talkMonths), Batch, utcNow, cancellationToken)
            : 0;
        int texts = settings.KeepTextLogMonths is { } textMonths ? await _store.DeleteTextLogAsync(utcNow.AddMonths(-textMonths), cancellationToken) : 0;

        OperationsRetentionRun run = OperationsRetentionRun.Record(tenantId, accounts, waiting, photos, conversations, texts, utcNow);
        _store.AddRun(run);
        _audit.Record(null, "ops.legal.retention_run", nameof(OperationsRetentionRun), run.Id, after: new { accounts, waiting, photos, conversations, texts });

        if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            _unitOfWork.DiscardChanges();
        }

        return new OperationsRetentionCounts(accounts, waiting, photos, conversations, texts);
    }

    private async Task<(int Accounts, int Waiting)> AccountsAsync(DateTimeOffset closedBefore, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        int accounts = 0;
        int waiting = 0;

        foreach (Guid customerId in await _store.ClosedAccountsAsync(closedBefore, Batch, cancellationToken))
        {
            // Something still open with the person (a shipment on its way, money owed, a claim): kept until it ends.
            if ((await _person.BlockersAsync(customerId, cancellationToken)).Count > 0 || await _customers.GetAsync(customerId, cancellationToken) is not { } customer)
            {
                waiting++;
                continue;
            }

            try
            {
                customer.Anonymise(utcNow);
            }
            catch (DomainException)
            {
                waiting++;
                continue;
            }

            if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
            {
                _unitOfWork.DiscardChanges();
                waiting++;
                continue;
            }

            await _person.RemoveTracesAsync(customerId, cancellationToken);
            accounts++;
        }

        return (accounts, waiting);
    }
}
