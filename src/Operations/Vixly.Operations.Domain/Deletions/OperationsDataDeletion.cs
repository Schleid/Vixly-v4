using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Deletions;

// =========================================================
// FILE: OperationsDataDeletion.cs
//
// PURPOSE:
// Control’s request to delete a closed company’s data, and how far it went (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Record the request once; count the rows and files deleted; record the last problem and finish
//
// IMPORTANT NOTES:
// - This record is the one row of the company that is kept: it says when its data was deleted
// - The deletion runs in small rounds and resumes after a restart; a problem is retried on the next round
// =========================================================
public sealed class OperationsDataDeletion : OperationsEntity
{
    public const int ErrorMaxLength = 200;

    private OperationsDataDeletion()
    {
    }

    private OperationsDataDeletion(Guid tenantId, Guid platformRequestId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        PlatformRequestId = platformRequestId;
        Status = OperationsDataDeletionStatus.Waiting;
    }

    public Guid PlatformRequestId { get; private set; }

    public OperationsDataDeletionStatus Status { get; private set; }

    public DateTimeOffset? StartedUtc { get; private set; }

    public DateTimeOffset? DoneUtc { get; private set; }

    public long Rows { get; private set; }

    public int Files { get; private set; }

    public int Rounds { get; private set; }

    public string? LastError { get; private set; }

    public bool IsOpen => Status != OperationsDataDeletionStatus.Done;

    public static OperationsDataDeletion Request(Guid tenantId, Guid platformRequestId, DateTimeOffset utcNow)
    {
        if (platformRequestId == Guid.Empty)
        {
            throw new DomainException(OperationsCommonErrors.TenantRequired);
        }

        return new OperationsDataDeletion(tenantId, platformRequestId, utcNow);
    }

    // One round: rows deleted in it; a problem is kept until a round goes through.
    public void Round(long rows, string? error, DateTimeOffset utcNow)
    {
        Status = OperationsDataDeletionStatus.Running;
        StartedUtc ??= utcNow;
        Rows += Math.Max(0, rows);
        Rounds++;
        LastError = error is null ? null : error.Length > ErrorMaxLength ? error[..ErrorMaxLength] : error;
        MarkAsModified(utcNow);
    }

    public void Finish(int files, DateTimeOffset utcNow)
    {
        Files = Math.Max(0, files);
        Status = OperationsDataDeletionStatus.Done;
        DoneUtc = utcNow;
        LastError = null;
        MarkAsModified(utcNow);
    }
}
