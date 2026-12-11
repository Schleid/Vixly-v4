using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.LogOperationsDataRequest;

// =========================================================
// FILE: LogOperationsDataRequestUseCase.cs
//
// PURPOSE:
// Logs a customer's request about their data, with its deadline (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The customer is found by code, email, or a phone that matches one customer only
// =========================================================
public sealed class LogOperationsDataRequestUseCase
{
    private readonly OperationsLegalDesk _legal;

    public LogOperationsDataRequestUseCase(OperationsLegalDesk legal)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
    }

    public async Task<LogOperationsDataRequestResponse> ExecuteAsync(OperationsAuthorizationContext context, LogOperationsDataRequestRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.RequireAsync(context, OperationsPermissions.DataRequestsHandle, false, cancellationToken);

        if (refused is not null)
        {
            return LogOperationsDataRequestResponse.Failure(refused);
        }

        if (await _legal.FindCustomerAsync(request.Customer, cancellationToken) is not { } customer)
        {
            return LogOperationsDataRequestResponse.Failure(OperationsPrivacyErrors.CustomerNotFound);
        }

        OperationsDataRequest logged;

        try
        {
            logged = OperationsDataRequest.Log(context.RequiredTenantId, customer.Id, request.Kind, request.ReceivedOn, request.Details, await _legal.AnswerDaysAsync(cancellationToken),
                view!.User.Id, _legal.UtcNow);
        }
        catch (DomainException exception)
        {
            return LogOperationsDataRequestResponse.Failure(exception.Error);
        }

        _legal.Requests.Add(logged);
        _legal.Audit(view.User.Id, "ops.legal.request_logged", logged.Id, new { kind = logged.Kind.ToString(), customer = customer.Code, due = logged.DueOn.ToString("O") });
        return await _legal.SaveAsync(cancellationToken)
            ? LogOperationsDataRequestResponse.Success(logged.Id)
            : LogOperationsDataRequestResponse.Failure(OperationsPrivacyErrors.StepInvalid);
    }
}
