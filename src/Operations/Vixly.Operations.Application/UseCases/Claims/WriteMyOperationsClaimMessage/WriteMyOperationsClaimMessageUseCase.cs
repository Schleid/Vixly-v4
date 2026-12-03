using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Claims.WriteMyOperationsClaimMessage;

// =========================================================
// FILE: WriteMyOperationsClaimMessageUseCase.cs
//
// PURPOSE:
// The customer writes on one of its claims; a claim waiting for the customer goes back to the handler (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Another customer's claim answers "not found" (S-3)
// - A closed claim takes no more messages
// =========================================================
public sealed class WriteMyOperationsClaimMessageUseCase
{
    private readonly OperationsMyClaims _my;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public WriteMyOperationsClaimMessageUseCase(
        OperationsMyClaims my,
        IOperationsUnitOfWork unitOfWork)
    {
        _my = my ?? throw new ArgumentNullException(nameof(my));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<WriteMyOperationsClaimMessageResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        WriteMyOperationsClaimMessageRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _my.CustomerAsync(request.SessionToken, cancellationToken) is not { } customer)
        {
            return WriteMyOperationsClaimMessageResponse.Failure(Vixly.Operations.Application.Customers.OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _my.OwnAsync(customer, request.ClaimId, cancellationToken) is not { } claim)
        {
            return WriteMyOperationsClaimMessageResponse.Failure(OperationsClaimErrors.NotFound);
        }

        if (!Vixly.Operations.Application.Receiving.OperationsCommandKey.IsValid(request.CommandKey))
        {
            return WriteMyOperationsClaimMessageResponse.Failure(Vixly.Operations.Domain.Tracking.OperationsTrackingErrors.IdempotencyKeyInvalid);
        }

        if (claim.Repeats(request.CommandKey))
        {
            return WriteMyOperationsClaimMessageResponse.Success();
        }

        try
        {
            claim.Write(true, true, null, request.Text, _my.UtcNow);
        }
        catch (DomainException exception)
        {
            return WriteMyOperationsClaimMessageResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return WriteMyOperationsClaimMessageResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return await _my.OwnAsync(customer, request.ClaimId, cancellationToken) is { } saved && saved.Repeats(request.CommandKey)
            ? WriteMyOperationsClaimMessageResponse.Success()
            : WriteMyOperationsClaimMessageResponse.Failure(Vixly.Operations.Domain.Common.OperationsCommonErrors.ConcurrencyConflict);
    }
}
