using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Devices;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Common;

namespace Vixly.Operations.Application.UseCases.Company.CancelOperationsScheduledChange;

// =========================================================
// FILE: CancelOperationsScheduledChangeUseCase.cs
//
// PURPOSE:
// The company cancels the plan change scheduled for its renewal (owner, 2026-11-19, P-4).
//
// RESPONSIBILITIES:
// - Check the role or permission, then a fresh second-factor code, then ask Platform
//
// IMPORTANT NOTES:
// - Owner and Administrators only, as for the change itself
// =========================================================
public sealed class CancelOperationsScheduledChangeUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsActors _actors;

    private readonly OperationsStepUp _stepUp;

    private readonly IOperationsCompanyClient _client;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public CancelOperationsScheduledChangeUseCase(
        OperationsAccess access,
        OperationsActors actors,
        OperationsStepUp stepUp,
        IOperationsCompanyClient client,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _actors = actors ?? throw new ArgumentNullException(nameof(actors));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<CancelOperationsScheduledChangeResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        CancelOperationsScheduledChangeRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return CancelOperationsScheduledChangeResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.IsOwner && !access.IsAdministrator)
        {
            return CancelOperationsScheduledChangeResponse.Failure(OperationsCompanyErrors.OwnerOrAdministrator);
        }

        if (await _stepUp.CheckAsync(access.User, request.Code, cancellationToken) is { } stepUpRefused)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return CancelOperationsScheduledChangeResponse.Failure(stepUpRefused);
        }

        OperationsPlatformCall<bool> call = await _client.CancelScheduledChangeAsync(_actors.For(context, access.User, stepUp: true), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!call.Succeeded)
        {
            return CancelOperationsScheduledChangeResponse.Failure(call.Error!);
        }

        _audit.Record(access.User.Id, "ops.billing.scheduled_change_cancelled", "Subscription", null);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CancelOperationsScheduledChangeResponse.Success();
    }
}
