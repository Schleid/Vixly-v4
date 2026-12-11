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

namespace Vixly.Operations.Application.UseCases.Claims.ChangeOperationsClaim;

// =========================================================
// FILE: ChangeOperationsClaimUseCase.cs
//
// PURPOSE:
// A handler moves a claim on: waiting for the customer, under review, back to open, filed with the insurer, assessed (responsibility, reserve, cover note) or closed (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The person handles claims at the claim's warehouse
// - Closing needs the customer's claim settled or denied and no recovery pending
// =========================================================
public sealed class ChangeOperationsClaimUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public ChangeOperationsClaimUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ChangeOperationsClaimResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        ChangeOperationsClaimRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return ChangeOperationsClaimResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (await _claims.GetAsync(request.ClaimId, cancellationToken) is not { } claim || await _desk.SeenAsync(access, claim, cancellationToken) is null)
        {
            return ChangeOperationsClaimResponse.Failure(OperationsClaimErrors.NotFound);
        }

        if (claim.Repeats(request.CommandKey))
        {
            return ChangeOperationsClaimResponse.Success();
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        Guid by = access.User.Id;

        try
        {
            switch (request.Action)
            {
                case "open": claim.MoveTo(OperationsClaimStatus.Open, by, utcNow); break;
                case "waiting": claim.MoveTo(OperationsClaimStatus.WaitingForCustomer, by, utcNow); break;
                case "review": claim.MoveTo(OperationsClaimStatus.UnderReview, by, utcNow); break;
                case "file": claim.FileWithInsurer(request.Reference, request.Adjuster, by, utcNow); break;
                case "assess": claim.Assess(request.Responsibility, request.Note, request.Reserve, request.CoverNote, by, utcNow); break;
                case "close": claim.Close(by, utcNow); break;
                default: return ChangeOperationsClaimResponse.Failure(OperationsClaimErrors.StepInvalid);
            }
        }
        catch (DomainException exception)
        {
            return ChangeOperationsClaimResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);
        _audit.Record(access.User.Id, "" + "ops.claims." + request.Action + "", nameof(OperationsClaim), claim.Id, after: new { status = claim.Status.ToString(), responsibility = claim.Responsibility.ToString(), reserve = claim.Reserve, reference = claim.InsurerReference });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? ChangeOperationsClaimResponse.Success()
            : ChangeOperationsClaimResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
