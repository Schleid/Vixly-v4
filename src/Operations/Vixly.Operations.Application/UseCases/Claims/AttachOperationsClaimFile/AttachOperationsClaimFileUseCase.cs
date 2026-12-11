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

namespace Vixly.Operations.Application.UseCases.Claims.AttachOperationsClaimFile;

// =========================================================
// FILE: AttachOperationsClaimFileUseCase.cs
//
// PURPOSE:
// A handler adds evidence to a claim: photos, the purchase invoice, the receipt signed at delivery (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - PDF, PNG or JPEG, checked by their first bytes, never their name, up to 10 MB (as the answers to holds)
// - Kept in the company's file store
// =========================================================
public sealed class AttachOperationsClaimFileUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsFileStore _files;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public AttachOperationsClaimFileUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, IOperationsFileStore files, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<AttachOperationsClaimFileResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        AttachOperationsClaimFileRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return AttachOperationsClaimFileResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (await _claims.GetAsync(request.ClaimId, cancellationToken) is not { } claim || await _desk.SeenAsync(access, claim, cancellationToken) is null)
        {
            return AttachOperationsClaimFileResponse.Failure(OperationsClaimErrors.NotFound);
        }

        if (claim.Repeats(request.CommandKey))
        {
            return AttachOperationsClaimFileResponse.Success();
        }

        string? type = request.Content is { Length: > 0 and <= Vixly.Operations.Domain.Holds.OperationsHoldLimits.MaxDocumentBytes } content
            ? Vixly.Operations.Application.Holds.OperationsDocumentInspector.TypeOf(content)
            : null;

        if (type is null)
        {
            return AttachOperationsClaimFileResponse.Failure(OperationsClaimErrors.FileInvalid);
        }

        string key = await _files.SaveAsync(context.RequiredTenantId, "claims", request.Content!, type, cancellationToken);
        string sha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(request.Content!)).ToLowerInvariant();
        OperationsClaimFile file;

        try
        {
            file = claim.Attach(key, type, sha, System.IO.Path.GetFileName(request.FileName ?? string.Empty), request.Content!.Length, false, access.User.Id, _timeProvider.GetUtcNow());
        }
        catch (DomainException exception)
        {
            return AttachOperationsClaimFileResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);
        _audit.Record(access.User.Id, "ops.claims.file_added", nameof(OperationsClaim), claim.Id, after: new { file = file.Id, type, bytes = file.Bytes });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? AttachOperationsClaimFileResponse.Success()
            : AttachOperationsClaimFileResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
