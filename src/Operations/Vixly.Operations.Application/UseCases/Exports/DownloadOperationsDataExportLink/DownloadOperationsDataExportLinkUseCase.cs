using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Exports;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Exports;

namespace Vixly.Operations.Application.UseCases.Exports.DownloadOperationsDataExportLink;

// =========================================================
// FILE: DownloadOperationsDataExportLinkUseCase.cs
//
// PURPOSE:
// The Owner of a closed company downloads its data with the emailed link (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Enter the company the link names, find the export by the link’s hash, return the file and count the download
//
// IMPORTANT NOTES:
// - No sign-in: the account is closed; the link is long, random and works 7 days
// - The request scope has no company yet (the company site is closed); this enters the one the link names
// - Unknown, expired and wrong links all get the same answer
// =========================================================
public sealed class DownloadOperationsDataExportLinkUseCase
{
    private readonly IOperationsTenantScope _scope;

    private readonly IOperationsDataExportRepository _exports;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public DownloadOperationsDataExportLinkUseCase(IOperationsTenantScope scope, IOperationsDataExportRepository exports, IOperationsFileStore files, OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        _exports = exports ?? throw new ArgumentNullException(nameof(exports));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<DownloadOperationsDataExportLinkResponse> ExecuteAsync(OperationsAuthorizationContext context, DownloadOperationsDataExportLinkRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (OperationsDataExports.TenantOf(request.Token) is not { } tenantId || _scope.IsSystem || (_scope.TenantId is { } entered && entered != tenantId))
        {
            return DownloadOperationsDataExportLinkResponse.Failure(OperationsDataExportErrors.NotFound);
        }

        if (_scope.TenantId is null)
        {
            _scope.Enter(tenantId);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (await _exports.FindByLinkHashAsync(OperationsDataExports.Hash(request.Token), cancellationToken) is not { PlatformRequestId: not null } export || !export.IsAvailable(utcNow)
            || await _files.ReadAsync(tenantId, export.FileKey!, cancellationToken) is not { Length: > 0 } content)
        {
            return DownloadOperationsDataExportLinkResponse.Failure(OperationsDataExportErrors.NotFound);
        }

        export.Downloaded(utcNow);
        _audit.Record(null, "ops.exports.downloaded", nameof(OperationsDataExport), export.Id, after: new { link = true });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return DownloadOperationsDataExportLinkResponse.Success(content, export.ReadyUtc ?? utcNow);
    }
}
