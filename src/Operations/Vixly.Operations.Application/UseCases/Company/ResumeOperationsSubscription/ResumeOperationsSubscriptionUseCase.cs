using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Devices;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;

namespace Vixly.Operations.Application.UseCases.Company.ResumeOperationsSubscription;

// =========================================================
// FILE: ResumeOperationsSubscriptionUseCase.cs
//
// PURPOSE:
// The company's Owner keeps the subscription after asking to cancel it (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only, with a fresh second factor; Platform checks both again
// =========================================================
public sealed class ResumeOperationsSubscriptionUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsActors _actors;

    private readonly OperationsStepUp _stepUp;

    private readonly IOperationsCompanyClient _client;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public ResumeOperationsSubscriptionUseCase(OperationsAccess access, OperationsActors actors, OperationsStepUp stepUp, IOperationsCompanyClient client, OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _actors = actors ?? throw new ArgumentNullException(nameof(actors));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ResumeOperationsSubscriptionResponse> ExecuteAsync(OperationsAuthorizationContext context, ResumeOperationsSubscriptionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return ResumeOperationsSubscriptionResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        // Design 1.7 #4: the Owner only.
        if (!access.IsOwner)
        {
            return ResumeOperationsSubscriptionResponse.Failure(OperationsCompanyErrors.OwnerOnly);
        }

        if (await _stepUp.CheckAsync(access.User, request.Code, cancellationToken) is { } stepUpRefused)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ResumeOperationsSubscriptionResponse.Failure(stepUpRefused);
        }

        OperationsPlatformCall<bool> call = await _client.ResumeSubscriptionAsync(_actors.For(context, access.User, stepUp: true), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!call.Succeeded)
        {
            return ResumeOperationsSubscriptionResponse.Failure(call.Error!);
        }

        _audit.Record(access.User.Id, "ops.billing.resumed", "Subscription", null);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResumeOperationsSubscriptionResponse.Success();
    }
}
