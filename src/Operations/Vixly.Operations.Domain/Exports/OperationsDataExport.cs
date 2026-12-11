using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Exports;

// =========================================================
// FILE: OperationsDataExport.cs
//
// PURPOSE:
// One export of the company's data (owner, 2026-11-26): asked by the Owner, or by Control after the account ended.
//
// RESPONSIBILITIES:
// - Follow the export from waiting to ready, failed or expired
// - Keep the file's key, size and counts, and every download
//
// IMPORTANT NOTES:
// - Kept 7 days once ready; then the file is deleted and the row stays as a record
// - Data only: never passwords, secrets, tokens, keys or files
// - A link to download without signing in (Control requests) is stored only as its hash
// =========================================================
public sealed class OperationsDataExport : OperationsEntity
{
    public const int KeepDays = 7;

    private OperationsDataExport()
    {
    }

    private OperationsDataExport(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Status = OperationsDataExportStatus.Waiting;
    }

    // The Owner who asked; null for a request from Control.
    public Guid? RequestedByUserId { get; private set; }

    // Control's request, for an account that ended; null for the Owner's.
    public Guid? PlatformRequestId { get; private set; }

    public string? RecipientEmail { get; private set; }

    public string? LinkHash { get; private set; }

    public OperationsDataExportStatus Status { get; private set; }

    public DateTimeOffset? StartedUtc { get; private set; }

    public DateTimeOffset? ReadyUtc { get; private set; }

    public DateTimeOffset? ExpiresUtc { get; private set; }

    public string? FileKey { get; private set; }

    public long SizeBytes { get; private set; }

    public int Tables { get; private set; }

    public long Rows { get; private set; }

    public int Downloads { get; private set; }

    public DateTimeOffset? LastDownloadUtc { get; private set; }

    public string? FailureCode { get; private set; }

    public bool IsOpen => Status is OperationsDataExportStatus.Waiting or OperationsDataExportStatus.Building;

    public bool IsAvailable(DateTimeOffset utcNow) => Status == OperationsDataExportStatus.Ready && FileKey is not null && ExpiresUtc > utcNow;

    public static OperationsDataExport ForOwner(Guid tenantId, Guid ownerUserId, DateTimeOffset utcNow)
    {
        if (ownerUserId == Guid.Empty)
        {
            throw new DomainException(OperationsDataExportErrors.NotFound);
        }

        return new OperationsDataExport(tenantId, utcNow) { RequestedByUserId = ownerUserId };
    }

    public static OperationsDataExport ForControl(Guid tenantId, Guid platformRequestId, string recipientEmail, DateTimeOffset utcNow)
    {
        if (platformRequestId == Guid.Empty || string.IsNullOrWhiteSpace(recipientEmail))
        {
            throw new DomainException(OperationsDataExportErrors.NotFound);
        }

        return new OperationsDataExport(tenantId, utcNow) { PlatformRequestId = platformRequestId, RecipientEmail = recipientEmail.Trim() };
    }

    // Control requests: the link is made once the file is ready and emailed at once; only its hash is kept.
    public void Link(string linkHash, DateTimeOffset utcNow)
    {
        if (PlatformRequestId is null || Status != OperationsDataExportStatus.Ready || string.IsNullOrWhiteSpace(linkHash))
        {
            throw new DomainException(OperationsDataExportErrors.NotReady);
        }

        LinkHash = linkHash;
        MarkAsModified(utcNow);
    }

    public void Start(DateTimeOffset utcNow)
    {
        if (Status != OperationsDataExportStatus.Waiting)
        {
            throw new DomainException(OperationsDataExportErrors.NotReady);
        }

        Status = OperationsDataExportStatus.Building;
        StartedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    public void Finish(string fileKey, long sizeBytes, int tables, long rows, DateTimeOffset utcNow)
    {
        if (Status != OperationsDataExportStatus.Building || string.IsNullOrWhiteSpace(fileKey))
        {
            throw new DomainException(OperationsDataExportErrors.NotReady);
        }

        Status = OperationsDataExportStatus.Ready;
        FileKey = fileKey;
        SizeBytes = sizeBytes;
        Tables = tables;
        Rows = rows;
        ReadyUtc = utcNow;
        ExpiresUtc = utcNow.AddDays(KeepDays);
        MarkAsModified(utcNow);
    }

    public void Fail(string code, DateTimeOffset utcNow)
    {
        Status = OperationsDataExportStatus.Failed;
        FailureCode = string.IsNullOrWhiteSpace(code) ? OperationsDataExportErrors.Failed.Code : code[..Math.Min(code.Length, 100)];
        MarkAsModified(utcNow);
    }

    // Returns the file to delete, if any; the row stays as the record.
    public string? Expire(DateTimeOffset utcNow)
    {
        string? file = FileKey;
        Status = OperationsDataExportStatus.Expired;
        FileKey = null;
        MarkAsModified(utcNow);
        return file;
    }

    public void Downloaded(DateTimeOffset utcNow)
    {
        if (!IsAvailable(utcNow))
        {
            throw new DomainException(OperationsDataExportErrors.NotReady);
        }

        Downloads++;
        LastDownloadUtc = utcNow;
        MarkAsModified(utcNow);
    }
}
