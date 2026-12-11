using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.AddOperationsDataRequestStep;

// =========================================================
// FILE: AddOperationsDataRequestStepUseCase.cs
//
// PURPOSE:
// Adds a note to a data request, or marks it answered, closed or reopened (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Lines are never edited
// =========================================================
public sealed class AddOperationsDataRequestStepUseCase
{
    private readonly OperationsLegalDesk _legal;

    public AddOperationsDataRequestStepUseCase(OperationsLegalDesk legal)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
    }

    public async Task<AddOperationsDataRequestStepResponse> ExecuteAsync(OperationsAuthorizationContext context, AddOperationsDataRequestStepRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.RequireAsync(context, OperationsPermissions.DataRequestsHandle, false, cancellationToken);

        if (refused is not null)
        {
            return AddOperationsDataRequestStepResponse.Failure(refused);
        }

        if (request.Step is not (OperationsDataRequestStep.Note or OperationsDataRequestStep.Answered or OperationsDataRequestStep.Closed or OperationsDataRequestStep.Reopened))
        {
            return AddOperationsDataRequestStepResponse.Failure(OperationsPrivacyErrors.StepInvalid);
        }

        if (await _legal.Requests.GetAsync(request.RequestId, cancellationToken) is not { } logged)
        {
            return AddOperationsDataRequestStepResponse.Failure(OperationsPrivacyErrors.RequestNotFound);
        }

        try
        {
            logged.Step(request.Step, _legal.UtcNow);
            _legal.Requests.AddEntry(OperationsDataRequestEntry.Write(logged, request.Step, request.Note, view!.User.Id, _legal.UtcNow));
        }
        catch (DomainException exception)
        {
            _legal.Discard();
            return AddOperationsDataRequestStepResponse.Failure(exception.Error);
        }

        _legal.Audit(view.User.Id, "ops.legal.request_step", logged.Id, new { step = request.Step.ToString() });
        return await _legal.SaveAsync(cancellationToken) ? AddOperationsDataRequestStepResponse.Success() : AddOperationsDataRequestStepResponse.Failure(OperationsPrivacyErrors.StepInvalid);
    }
}
