using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Identity;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.DecideOperationsClaim;

// =========================================================
// FILE: DecideOperationsClaimUseCase.cs
//
// PURPOSE:
// A handler decides the customer's claim: accepted in full, in part, or denied, with the amounts and the reason the customer sees (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The customer is emailed about the decision on its own claim (owner, 2026-11-08)
// - The person handles claims at the claim's warehouse
// - A new amount asks for a new approval
// =========================================================
public sealed class DecideOperationsClaimUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly OperationsAuditTrail _audit;

    private readonly Vixly.Operations.Application.Messaging.OperationsOutboxWriter _outbox;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public DecideOperationsClaimUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, OperationsAuditTrail audit, Vixly.Operations.Application.Messaging.OperationsOutboxWriter outbox, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<DecideOperationsClaimResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        DecideOperationsClaimRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return DecideOperationsClaimResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (await _claims.GetAsync(request.ClaimId, cancellationToken) is not { } claim || await _desk.SeenAsync(access, claim, cancellationToken) is null)
        {
            return DecideOperationsClaimResponse.Failure(OperationsClaimErrors.NotFound);
        }

        if (claim.Repeats(request.CommandKey))
        {
            return DecideOperationsClaimResponse.Success();
        }

        try
        {
            claim.Decide(request.Outcome, request.Deductible, request.Reduction, request.Offered, request.Reason, access.User.Id, _timeProvider.GetUtcNow());
        }
        catch (DomainException exception)
        {
            return DecideOperationsClaimResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);

        // Claims step 3 (owner, 2026-11-08): the customer is emailed, with a link to the claim on the portal.
        if (claim.IsCustomerClaim && !string.IsNullOrWhiteSpace(request.PortalSlug))
        {
            _outbox.Write(Vixly.Operations.Application.Claims.OperationsClaimNotice.MessageType, context.RequiredTenantId, claim.Id,
                new Vixly.Operations.Application.Claims.OperationsClaimNotice(claim.CustomerId!.Value, claim.Id, request.PortalSlug, true));
        }
        _audit.Record(access.User.Id, "ops.claims.decided", nameof(OperationsClaim), claim.Id, after: new { outcome = claim.Outcome.ToString(), offered = claim.Offered, deductible = claim.Deductible, reduction = claim.Reduction });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? DecideOperationsClaimResponse.Success()
            : DecideOperationsClaimResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
