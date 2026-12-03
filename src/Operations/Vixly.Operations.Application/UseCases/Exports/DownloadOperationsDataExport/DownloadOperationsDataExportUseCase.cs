using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Exports;

namespace Vixly.Operations.Application.UseCases.Exports.DownloadOperationsDataExport;

// =========================================================
// FILE: DownloadOperationsDataExportUseCase.cs
//
// PURPOSE:
// The Owner downloads the company's data (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only (owner, 2026-11-26)
// - The authenticator is asked again first (step-up)
// - Each download is in the activity history
// =========================================================
public sealed class DownloadOperationsDataExportUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsDataExportRepository _exports;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public DownloadOperationsDataExportUseCase(OperationsAccess access, IOperationsDataExportRepository exports, IOperationsFileStore files, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _exports = exports ?? throw new ArgumentNullException(nameof(exports));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<DownloadOperationsDataExportResponse> ExecuteAsync(OperationsAuthorizationContext context, DownloadOperationsDataExportRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        // Owner, 2026-11-26: the company's Owner only, hidden from everyone else as well as refused.
        if (await _access.LoadAsync(context, cancellationToken) is not { IsOwner: true } access)
        {
            return DownloadOperationsDataExportResponse.Failure(OperationsAccessErrors.OwnerOnly);
        }

        if (!await _access.IsFreshAsync(context, cancellationToken))
        {
            return DownloadOperationsDataExportResponse.Failure(OperationsAccessErrors.StepUpRequired);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (await _exports.GetAsync(request.ExportId, cancellationToken) is not { } export || !export.IsAvailable(utcNow)
            || export.PlatformRequestId is not null
            || await _files.ReadAsync(context.RequiredTenantId, export.FileKey!, cancellationToken) is not { Length: > 0 } content)
        {
            return DownloadOperationsDataExportResponse.Failure(OperationsDataExportErrors.NotFound);
        }

        export.Downloaded(utcNow);
        _audit.Record(access.User.Id, "ops.exports.downloaded", nameof(OperationsDataExport), export.Id);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return DownloadOperationsDataExportResponse.Success(content, export.ReadyUtc ?? utcNow);
    }
}
