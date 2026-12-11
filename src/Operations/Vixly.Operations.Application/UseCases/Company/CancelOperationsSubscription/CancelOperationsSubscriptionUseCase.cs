using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Devices;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;

namespace Vixly.Operations.Application.UseCases.Company.CancelOperationsSubscription;

// =========================================================
// FILE: CancelOperationsSubscriptionUseCase.cs
//
// PURPOSE:
// The company's Owner cancels the subscription by itself: it ends at the end of the period, or at once during a trial (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only, with a fresh second factor; Platform checks both again
// - Can be undone until the end of the period (ResumeOperationsSubscription)
// =========================================================
public sealed class CancelOperationsSubscriptionUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsActors _actors;

    private readonly OperationsStepUp _stepUp;

    private readonly IOperationsCompanyClient _client;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public CancelOperationsSubscriptionUseCase(OperationsAccess access, OperationsActors actors, OperationsStepUp stepUp, IOperationsCompanyClient client, OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _actors = actors ?? throw new ArgumentNullException(nameof(actors));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<CancelOperationsSubscriptionResponse> ExecuteAsync(OperationsAuthorizationContext context, CancelOperationsSubscriptionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return CancelOperationsSubscriptionResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        // Design 1.7 #4: the Owner only.
        if (!access.IsOwner)
        {
            return CancelOperationsSubscriptionResponse.Failure(OperationsCompanyErrors.OwnerOnly);
        }

        if (await _stepUp.CheckAsync(access.User, request.Code, cancellationToken) is { } stepUpRefused)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return CancelOperationsSubscriptionResponse.Failure(stepUpRefused);
        }

        OperationsPlatformCall<OperationsCancellation> call = await _client.CancelSubscriptionAsync(_actors.For(context, access.User, stepUp: true), request.Reason?.Trim(), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!call.Succeeded)
        {
            return CancelOperationsSubscriptionResponse.Failure(call.Error!);
        }

        _audit.Record(access.User.Id, "ops.billing.cancelled", "Subscription", null, after: new { endedNow = call.Value!.EndedNow, ends = call.Value.EndsUtc });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CancelOperationsSubscriptionResponse.Success(call.Value!.EndedNow, call.Value.EndsUtc);
    }
}
