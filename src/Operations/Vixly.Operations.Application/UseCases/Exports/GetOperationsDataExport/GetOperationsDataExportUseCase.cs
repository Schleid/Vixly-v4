using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Exports;

namespace Vixly.Operations.Application.UseCases.Exports.GetOperationsDataExport;

// =========================================================
// FILE: GetOperationsDataExportUseCase.cs
//
// PURPOSE:
// The Owner's page for exporting the company's data (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only (owner, 2026-11-26)
// =========================================================
public sealed class GetOperationsDataExportUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsDataExportRepository _exports;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    private readonly IOperationsDataExportAllowance _allowance;

    public GetOperationsDataExportUseCase(OperationsAccess access, IOperationsDataExportRepository exports, IOperationsFileStore files, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork,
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

    public async Task<GetOperationsDataExportResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsDataExportRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        // Owner, 2026-11-26: the company's Owner only, hidden from everyone else as well as refused.
        if (await _access.LoadAsync(context, cancellationToken) is not { IsOwner: true } access)
        {
            return GetOperationsDataExportResponse.Failure(OperationsAccessErrors.OwnerOnly);
        }

        _ = access;
        return GetOperationsDataExportResponse.Success(await _exports.LatestAsync(cancellationToken), await _allowance.CheckAsync(context.RequiredTenantId, cancellationToken));
    }
}
