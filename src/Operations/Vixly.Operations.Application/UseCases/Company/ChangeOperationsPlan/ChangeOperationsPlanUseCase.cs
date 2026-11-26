using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Devices;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Common;

namespace Vixly.Operations.Application.UseCases.Company.ChangeOperationsPlan;

// =========================================================
// FILE: ChangeOperationsPlanUseCase.cs
//
// PURPOSE:
// The company buys licences or changes its plan or term (owner, 2026-11-19, P-2 to P-4, P-8).
//
// RESPONSIBILITIES:
// - Owner and Administrators only
// - Preview: Platform's quote, nothing changes
// - Confirm: a fresh second-factor code, then the change; Platform invoices what is charged now
//
// IMPORTANT NOTES:
// - Platform applies a change charged now once its invoice is paid; less is scheduled for the renewal
// - The limit (plan or Control's override) is enforced by Platform; Operations only translates the refusal
// =========================================================
public sealed class ChangeOperationsPlanUseCase
{
    public static IReadOnlyList<string> Terms { get; } = new[] { "monthly", "annual" };

    private readonly OperationsAccess _access;

    private readonly OperationsActors _actors;

    private readonly OperationsStepUp _stepUp;

    private readonly IOperationsCompanyClient _company;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public ChangeOperationsPlanUseCase(
        OperationsAccess access,
        OperationsActors actors,
        OperationsStepUp stepUp,
        IOperationsCompanyClient company,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _actors = actors ?? throw new ArgumentNullException(nameof(actors));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _company = company ?? throw new ArgumentNullException(nameof(company));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ChangeOperationsPlanResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        ChangeOperationsPlanRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return ChangeOperationsPlanResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.IsOwner && !access.IsAdministrator)
        {
            return ChangeOperationsPlanResponse.Failure(OperationsCompanyErrors.OwnerOrAdministrator);
        }

        if (request.PlanId == Guid.Empty || !Terms.Contains(request.Term, StringComparer.Ordinal) || request.Licences is < 1 or > 10000)
        {
            return ChangeOperationsPlanResponse.Failure(OperationsCompanyErrors.PlanInvalid);
        }

        if (!request.Confirm)
        {
            OperationsPlatformCall<OperationsPlanQuote> preview = await _company.PreviewPlanChangeAsync(_actors.For(context, access.User), request.PlanId, request.Term, request.Licences, cancellationToken);
            return preview.Succeeded ? ChangeOperationsPlanResponse.Success(preview.Value!) : ChangeOperationsPlanResponse.Failure(preview.Error!);
        }

        if (await _stepUp.CheckAsync(access.User, request.Code, cancellationToken) is { } stepUpRefused)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ChangeOperationsPlanResponse.Failure(stepUpRefused);
        }

        OperationsPlatformCall<OperationsPlanQuote> call = await _company.ChangePlanAsync(_actors.For(context, access.User, stepUp: true), request.PlanId, request.Term, request.Licences, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!call.Succeeded)
        {
            return ChangeOperationsPlanResponse.Failure(call.Error!);
        }

        _audit.Record(access.User.Id, "ops.billing.plan_changed", "Subscription", null,
            arguments: new { plan = call.Value!.PlanCode, term = call.Value.Term, licences = call.Value.Licences, timing = call.Value.Timing, charge = call.Value.ChargeNow });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ChangeOperationsPlanResponse.Success(call.Value);
    }
}
