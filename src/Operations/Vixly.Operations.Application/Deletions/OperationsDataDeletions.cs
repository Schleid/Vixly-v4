using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Deletions;

namespace Vixly.Operations.Application.Deletions;

// =========================================================
// FILE: OperationsDataDeletions.cs
//
// PURPOSE:
// Runs the deletion of one closed company’s data, a round at a time (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Delete a round of rows; once none is left, delete its files, finish and report to Control
//
// IMPORTANT NOTES:
// - Runs in the company’s scope; one round per minute keeps the server free
// - A problem is kept on the record and the round runs again a minute later
// =========================================================
public sealed class OperationsDataDeletions
{
    public const int RowsPerRound = 20_000;

    private readonly IOperationsDataDeletionRepository _deletions;

    private readonly IOperationsTenantDataEraser _eraser;

    private readonly IOperationsFileStore _files;

    private readonly OperationsOutboxWriter _outbox;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public OperationsDataDeletions(IOperationsDataDeletionRepository deletions, IOperationsTenantDataEraser eraser, IOperationsFileStore files, OperationsOutboxWriter outbox,
        IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _deletions = deletions ?? throw new ArgumentNullException(nameof(deletions));
        _eraser = eraser ?? throw new ArgumentNullException(nameof(eraser));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    // One round for the company in scope; true when it finished.
    public async Task<bool> RunAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        if (await _deletions.FindOpenAsync(cancellationToken) is not { } deletion)
        {
            return false;
        }

        (long rows, bool finished) round;

        try
        {
            round = await _eraser.EraseAsync(tenantId, RowsPerRound, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            deletion.Round(0, exception.GetType().Name + ": " + exception.Message, _timeProvider.GetUtcNow());
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw;
        }

        deletion.Round(round.rows, null, _timeProvider.GetUtcNow());

        if (round.finished)
        {
            int files = await _files.DeleteAllAsync(tenantId, cancellationToken);
            deletion.Finish(files, _timeProvider.GetUtcNow());
            _outbox.Write(OperationsDataDeletionMessages.Report, tenantId, deletion.PlatformRequestId,
                new OperationsDataDeletionReport(deletion.PlatformRequestId, deletion.Rows, files));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return round.finished;
    }
}
