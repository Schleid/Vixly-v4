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

namespace Vixly.Operations.Application.UseCases.Claims.SettleOperationsClaim;

// =========================================================
// FILE: SettleOperationsClaimUseCase.cs
//
// PURPOSE:
// The customer is paid what was decided (recorded: credit on account, refund or another way), or the settlement is approved first (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Up to the company's approval amount a handler settles alone; above it, or with no amount set, someone with ops.claims.approve (company-wide) approves or settles (owner, I-2)
// - The money itself goes through Finance (design section 7): recorded here only
// =========================================================
public sealed class SettleOperationsClaimUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SettleOperationsClaimUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, IOperationsSettingsRepository settings, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SettleOperationsClaimResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        SettleOperationsClaimRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return SettleOperationsClaimResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (await _claims.GetAsync(request.ClaimId, cancellationToken) is not { } claim || await _desk.SeenAsync(access, claim, cancellationToken) is null)
        {
            return SettleOperationsClaimResponse.Failure(OperationsClaimErrors.NotFound);
        }

        if (claim.Repeats(request.CommandKey))
        {
            return SettleOperationsClaimResponse.Success();
        }

        bool mayApprove = access.HasTenantWide(OperationsPermissions.ClaimsApprove);

        if (request.Approve && !mayApprove)
        {
            return SettleOperationsClaimResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        decimal? limit = (await _settings.FindAsync(cancellationToken))?.ClaimApprovalLimit;
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        try
        {
            if (request.Approve)
            {
                claim.Approve(access.User.Id, utcNow);
            }
            else
            {
                claim.Settle(request.Method, request.Amount, request.Reference, limit, mayApprove, access.User.Id, utcNow);
            }
        }
        catch (DomainException exception)
        {
            return SettleOperationsClaimResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);
        _audit.Record(access.User.Id, "" + (request.Approve ? "ops.claims.approved" : "ops.claims.settled") + "", nameof(OperationsClaim), claim.Id, after: new { approved = claim.ApprovedAmount, settled = claim.SettledAmount, method = claim.SettlementMethod?.ToString() });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? SettleOperationsClaimResponse.Success()
            : SettleOperationsClaimResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
