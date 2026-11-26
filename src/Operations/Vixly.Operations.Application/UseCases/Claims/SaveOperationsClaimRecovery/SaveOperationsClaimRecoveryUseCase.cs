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

namespace Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimRecovery;

// =========================================================
// FILE: SaveOperationsClaimRecoveryUseCase.cs
//
// PURPOSE:
// A handler adds a claim the company makes on the case (its insurer, the customer's cover, a carrier, a partner), adds the ones Vixly proposes, or records where one stands (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The person handles claims at the claim's warehouse
// - No one is paid twice: what each party paid is kept on the case, and a recovery the insurer pursues itself is not the company's
// =========================================================
public sealed class SaveOperationsClaimRecoveryUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SaveOperationsClaimRecoveryUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SaveOperationsClaimRecoveryResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        SaveOperationsClaimRecoveryRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return SaveOperationsClaimRecoveryResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (await _claims.GetAsync(request.ClaimId, cancellationToken) is not { } claim || await _desk.SeenAsync(access, claim, cancellationToken) is null)
        {
            return SaveOperationsClaimRecoveryResponse.Failure(OperationsClaimErrors.NotFound);
        }

        if (claim.Repeats(request.CommandKey))
        {
            return SaveOperationsClaimRecoveryResponse.Success();
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<OperationsClaimProposal> proposals = Array.Empty<OperationsClaimProposal>();

        if (request.Propose && await _desk.ShipmentAsync(claim.ShipmentId, cancellationToken) is { } shipment)
        {
            IReadOnlyList<Vixly.Operations.Domain.Tracking.OperationsParcel> concerned = (await _desk.ParcelsAsync(shipment.Id, cancellationToken))
                .Where(parcel => claim.ParcelIds.Count == 0 || claim.ParcelIds.Contains(parcel.Id)).ToList();
            proposals = await _desk.ProposeAsync(claim, await _desk.CoverAsync(shipment, concerned, cancellationToken), concerned, cancellationToken);
        }

        try
        {
            if (request.Propose)
            {
                foreach (OperationsClaimProposal proposal in proposals)
                {
                    claim.AddRecovery(proposal.Party, proposal.PolicyId, proposal.PartyName, null, proposal.Asked, proposal.NoticeBy, access.User.Id, utcNow);
                }
            }
            else if (request.RecoveryId is { } recoveryId)
            {
                claim.ChangeRecovery(recoveryId, request.Status, request.Reference, request.Received, request.PursuedByInsurer, request.NoticeBy, access.User.Id, utcNow);
            }
            else
            {
                claim.AddRecovery(request.Party, request.PolicyId, request.PartyName, request.Reference, request.Asked, request.NoticeBy, access.User.Id, utcNow);
            }
        }
        catch (DomainException exception)
        {
            return SaveOperationsClaimRecoveryResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);
        _audit.Record(access.User.Id, "ops.claims.recovery_saved", nameof(OperationsClaim), claim.Id, after: new { recoveries = claim.Recoveries.Count, recovered = claim.Recovered });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? SaveOperationsClaimRecoveryResponse.Success()
            : SaveOperationsClaimRecoveryResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
