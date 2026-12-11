using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Devices;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;

namespace Vixly.Operations.Application.UseCases.Company.TurnOffOperationsAutoCharge;

// =========================================================
// FILE: TurnOffOperationsAutoChargeUseCase.cs
//
// PURPOSE:
// The company's Owner turns off automatic charging of the saved card; invoices are then paid by link (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The Owner only, with a fresh second factor; turning it back on is done on the payment page, with the consent
// =========================================================
public sealed class TurnOffOperationsAutoChargeUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsActors _actors;

    private readonly OperationsStepUp _stepUp;

    private readonly IOperationsCompanyClient _client;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public TurnOffOperationsAutoChargeUseCase(OperationsAccess access, OperationsActors actors, OperationsStepUp stepUp, IOperationsCompanyClient client, OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _actors = actors ?? throw new ArgumentNullException(nameof(actors));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<TurnOffOperationsAutoChargeResponse> ExecuteAsync(OperationsAuthorizationContext context, TurnOffOperationsAutoChargeRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return TurnOffOperationsAutoChargeResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        // Design 1.7 #4: the Owner only.
        if (!access.IsOwner)
        {
            return TurnOffOperationsAutoChargeResponse.Failure(OperationsCompanyErrors.OwnerOnly);
        }

        if (await _stepUp.CheckAsync(access.User, request.Code, cancellationToken) is { } stepUpRefused)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return TurnOffOperationsAutoChargeResponse.Failure(stepUpRefused);
        }

        OperationsPlatformCall<bool> call = await _client.TurnOffAutoChargeAsync(_actors.For(context, access.User, stepUp: true), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!call.Succeeded)
        {
            return TurnOffOperationsAutoChargeResponse.Failure(call.Error!);
        }

        _audit.Record(access.User.Id, "ops.billing.auto_charge_off", "Subscription", null);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return TurnOffOperationsAutoChargeResponse.Success();
    }
}
