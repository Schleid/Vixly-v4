using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Devices;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;

namespace Vixly.Operations.Application.UseCases.Company.RemoveOperationsSavedCard;

// =========================================================
// FILE: RemoveOperationsSavedCardUseCase.cs
//
// PURPOSE:
// The company's Owner removes a card it saved (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only, with a fresh second factor; Platform detaches the card at the payment provider
// =========================================================
public sealed class RemoveOperationsSavedCardUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsActors _actors;

    private readonly OperationsStepUp _stepUp;

    private readonly IOperationsCompanyClient _client;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public RemoveOperationsSavedCardUseCase(OperationsAccess access, OperationsActors actors, OperationsStepUp stepUp, IOperationsCompanyClient client, OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _actors = actors ?? throw new ArgumentNullException(nameof(actors));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<RemoveOperationsSavedCardResponse> ExecuteAsync(OperationsAuthorizationContext context, RemoveOperationsSavedCardRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return RemoveOperationsSavedCardResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        // Design 1.7 #4: the Owner only.
        if (!access.IsOwner)
        {
            return RemoveOperationsSavedCardResponse.Failure(OperationsCompanyErrors.OwnerOnly);
        }

        if (await _stepUp.CheckAsync(access.User, request.Code, cancellationToken) is { } stepUpRefused)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RemoveOperationsSavedCardResponse.Failure(stepUpRefused);
        }

        OperationsPlatformCall<bool> call = await _client.RemoveCardAsync(_actors.For(context, access.User, stepUp: true), request.CardId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!call.Succeeded)
        {
            return RemoveOperationsSavedCardResponse.Failure(call.Error!);
        }

        _audit.Record(access.User.Id, "ops.billing.card_removed", "Subscription", request.CardId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RemoveOperationsSavedCardResponse.Success();
    }
}
