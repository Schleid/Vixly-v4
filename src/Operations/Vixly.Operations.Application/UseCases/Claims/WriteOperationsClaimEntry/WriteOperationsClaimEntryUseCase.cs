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

namespace Vixly.Operations.Application.UseCases.Claims.WriteOperationsClaimEntry;

// =========================================================
// FILE: WriteOperationsClaimEntryUseCase.cs
//
// PURPOSE:
// A handler writes to the customer (a message, on the customer's claim) or an internal note, never shown to the customer (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The customer is emailed about a message (never a note) on its own claim (owner, 2026-11-08)
// - The person handles claims at the claim's warehouse
// - Staff are never named to the customer
// =========================================================
public sealed class WriteOperationsClaimEntryUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly OperationsAuditTrail _audit;

    private readonly Vixly.Operations.Application.Messaging.OperationsOutboxWriter _outbox;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public WriteOperationsClaimEntryUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, OperationsAuditTrail audit, Vixly.Operations.Application.Messaging.OperationsOutboxWriter outbox, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<WriteOperationsClaimEntryResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        WriteOperationsClaimEntryRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return WriteOperationsClaimEntryResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (await _claims.GetAsync(request.ClaimId, cancellationToken) is not { } claim || await _desk.SeenAsync(access, claim, cancellationToken) is null)
        {
            return WriteOperationsClaimEntryResponse.Failure(OperationsClaimErrors.NotFound);
        }

        if (claim.Repeats(request.CommandKey))
        {
            return WriteOperationsClaimEntryResponse.Success();
        }

        try
        {
            claim.Write(request.Message, false, access.User.Id, request.Text, _timeProvider.GetUtcNow());
        }
        catch (DomainException exception)
        {
            return WriteOperationsClaimEntryResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);

        // Claims step 3 (owner, 2026-11-08): the customer is emailed, with a link to the claim on the portal.
        if (request.Message && claim.IsCustomerClaim && !string.IsNullOrWhiteSpace(request.PortalSlug))
        {
            _outbox.Write(Vixly.Operations.Application.Claims.OperationsClaimNotice.MessageType, context.RequiredTenantId, claim.Id,
                new Vixly.Operations.Application.Claims.OperationsClaimNotice(claim.CustomerId!.Value, claim.Id, request.PortalSlug, false));
        }
        _audit.Record(access.User.Id, "" + (request.Message ? "ops.claims.message_sent" : "ops.claims.note_added") + "", nameof(OperationsClaim), claim.Id, after: null);
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? WriteOperationsClaimEntryResponse.Success()
            : WriteOperationsClaimEntryResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
