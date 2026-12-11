using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.AnonymiseOperationsPerson;

// =========================================================
// FILE: AnonymiseOperationsPersonUseCase.cs
//
// PURPOSE:
// Anonymises one customer at their request: names, email, phone and address replaced, traces removed, account closed (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs the second factor; recorded in the audit
// - Kept: customer code, shipment and invoice numbers, amounts, dates, taxes, payments and the terms acceptances (the law needs them)
// =========================================================
public sealed class AnonymiseOperationsPersonUseCase
{
    private readonly OperationsLegalDesk _legal;

    public AnonymiseOperationsPersonUseCase(OperationsLegalDesk legal)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
    }

    public async Task<AnonymiseOperationsPersonResponse> ExecuteAsync(OperationsAuthorizationContext context, AnonymiseOperationsPersonRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.RequireAsync(context, OperationsPermissions.DataRequestsHandle, true, cancellationToken);

        if (refused is not null)
        {
            return AnonymiseOperationsPersonResponse.Failure(refused);
        }

        if (await _legal.Requests.GetAsync(request.RequestId, cancellationToken) is not { } logged
            || await _legal.Customers.GetAsync(logged.CustomerId, cancellationToken) is not { } customer)
        {
            return AnonymiseOperationsPersonResponse.Failure(OperationsPrivacyErrors.RequestNotFound);
        }

        // Refused while something is still open with the person: a shipment on its way, money owed, a claim (design 2.2).
        if ((await _legal.Person.BlockersAsync(customer.Id, cancellationToken)).FirstOrDefault() is { } blocker)
        {
            return AnonymiseOperationsPersonResponse.Failure(blocker);
        }

        try
        {
            customer.Anonymise(_legal.UtcNow);
            logged.Step(OperationsDataRequestStep.Anonymised, _legal.UtcNow);
            _legal.Requests.AddEntry(OperationsDataRequestEntry.Write(logged, OperationsDataRequestStep.Anonymised, OperationsLegalLimits.Removed, view!.User.Id, _legal.UtcNow));
        }
        catch (DomainException exception)
        {
            _legal.Discard();
            return AnonymiseOperationsPersonResponse.Failure(exception.Error);
        }

        _legal.Audit(view.User.Id, "ops.legal.person_anonymised", logged.Id, new { customer = customer.Id, code = customer.Code });

        if (!await _legal.SaveAsync(cancellationToken))
        {
            return AnonymiseOperationsPersonResponse.Failure(OperationsPrivacyErrors.StepInvalid);
        }

        await _legal.Person.RemoveTracesAsync(customer.Id, cancellationToken);
        return AnonymiseOperationsPersonResponse.Success();
    }
}
