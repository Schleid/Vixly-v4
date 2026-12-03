using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Exports;

namespace Vixly.Operations.Application.UseCases.Exports.StartOperationsDataExport;

// =========================================================
// FILE: StartOperationsDataExportUseCase.cs
//
// PURPOSE:
// The Owner asks for an export of the company's data (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only (owner, 2026-11-26)
// - The authenticator is asked again first (step-up)
// - One at a time; prepared in the background
// =========================================================
public sealed class StartOperationsDataExportUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsDataExportRepository _exports;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    private readonly IOperationsDataExportAllowance _allowance;

    public StartOperationsDataExportUseCase(OperationsAccess access, IOperationsDataExportRepository exports, IOperationsFileStore files, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider, IOperationsDataExportAllowance allowance)
    {
        _allowance = allowance ?? throw new ArgumentNullException(nameof(allowance));
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _exports = exports ?? throw new ArgumentNullException(nameof(exports));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<StartOperationsDataExportResponse> ExecuteAsync(OperationsAuthorizationContext context, StartOperationsDataExportRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        // Owner, 2026-11-26: the company's Owner only, hidden from everyone else as well as refused.
        if (await _access.LoadAsync(context, cancellationToken) is not { IsOwner: true } access)
        {
            return StartOperationsDataExportResponse.Failure(OperationsAccessErrors.OwnerOnly);
        }

        if (!await _access.IsFreshAsync(context, cancellationToken))
        {
            return StartOperationsDataExportResponse.Failure(OperationsAccessErrors.StepUpRequired);
        }

        if ((await _exports.ListOpenAsync(cancellationToken)).Count > 0)
        {
            return StartOperationsDataExportResponse.Failure(OperationsDataExportErrors.Running);
        }

        // Owner, 2026-11-27: the payment rule, decided by Control: nothing overdue.
        OperationsDataExportAllowance allowed = await _allowance.CheckAsync(context.RequiredTenantId, cancellationToken);

        if (!allowed.Allowed)
        {
            return StartOperationsDataExportResponse.Failure(allowed.Unavailable ? OperationsDataExportErrors.NotChecked : OperationsDataExportErrors.Overdue(allowed.OverdueText));
        }

        OperationsDataExport export = OperationsDataExport.ForOwner(context.RequiredTenantId, access.User.Id, _timeProvider.GetUtcNow());
        _exports.Add(export);
        _audit.Record(access.User.Id, "ops.exports.asked", nameof(OperationsDataExport), export.Id);
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? StartOperationsDataExportResponse.Success()
            : StartOperationsDataExportResponse.Failure(OperationsDataExportErrors.Running);
    }
}
