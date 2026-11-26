using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Claims.AttachMyOperationsClaimFile;

// =========================================================
// FILE: AttachMyOperationsClaimFileUseCase.cs
//
// PURPOSE:
// The customer adds a file to one of its claims: photos, the purchase invoice, the receipt signed at delivery (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Another customer's claim answers "not found" (S-3)
// - PDF, PNG or JPEG, checked by their first bytes, never their name, up to 10 MB; at most 20 files on a claim
// =========================================================
public sealed class AttachMyOperationsClaimFileUseCase
{
    private readonly OperationsMyClaims _my;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public AttachMyOperationsClaimFileUseCase(
        OperationsMyClaims my,
        IOperationsFileStore files,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _my = my ?? throw new ArgumentNullException(nameof(my));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<AttachMyOperationsClaimFileResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        AttachMyOperationsClaimFileRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _my.CustomerAsync(request.SessionToken, cancellationToken) is not { } customer)
        {
            return AttachMyOperationsClaimFileResponse.Failure(Vixly.Operations.Application.Customers.OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _my.OwnAsync(customer, request.ClaimId, cancellationToken) is not { } claim)
        {
            return AttachMyOperationsClaimFileResponse.Failure(OperationsClaimErrors.NotFound);
        }

        if (!Vixly.Operations.Application.Receiving.OperationsCommandKey.IsValid(request.CommandKey))
        {
            return AttachMyOperationsClaimFileResponse.Failure(Vixly.Operations.Domain.Tracking.OperationsTrackingErrors.IdempotencyKeyInvalid);
        }

        if (claim.Repeats(request.CommandKey))
        {
            return AttachMyOperationsClaimFileResponse.Success();
        }

        string? type = request.Content is { Length: > 0 and <= Vixly.Operations.Domain.Holds.OperationsHoldLimits.MaxDocumentBytes } content
            ? Vixly.Operations.Application.Holds.OperationsDocumentInspector.TypeOf(content)
            : null;

        if (type is null)
        {
            return AttachMyOperationsClaimFileResponse.Failure(OperationsClaimErrors.FileInvalid);
        }

        // Refused before the file is kept: a closed claim, or one with its files already.
        if (claim.Status == OperationsClaimStatus.Closed || claim.Files.Count >= OperationsClaimLimits.MaxFiles)
        {
            return AttachMyOperationsClaimFileResponse.Failure(claim.Status == OperationsClaimStatus.Closed ? OperationsClaimErrors.Closed : OperationsClaimErrors.TooMany);
        }

        string key = await _files.SaveAsync(context.RequiredTenantId, "claims", request.Content!, type, cancellationToken);
        OperationsClaimFile file;

        try
        {
            file = claim.Attach(key, type, Vixly.Operations.Application.Holds.OperationsDocumentInspector.Sha256(request.Content!), System.IO.Path.GetFileName(request.FileName ?? string.Empty),
                request.Content!.Length, true, null, _my.UtcNow);
        }
        catch (DomainException exception)
        {
            return AttachMyOperationsClaimFileResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);
        _audit.Record(null, "ops.claims.file_added_by_customer", nameof(OperationsClaim), claim.Id, after: new { file = file.Id, customer = customer.Id, type, bytes = file.Bytes });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? AttachMyOperationsClaimFileResponse.Success()
            : AttachMyOperationsClaimFileResponse.Failure(Vixly.Operations.Domain.Common.OperationsCommonErrors.ConcurrencyConflict);
    }
}
