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

namespace Vixly.Operations.Application.UseCases.Claims.GetOperationsClaimFile;

// =========================================================
// FILE: GetOperationsClaimFileUseCase.cs
//
// PURPOSE:
// A claim's evidence file, for its handler (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The person handles claims at the claim's warehouse
// - A download, never shown as a page of the site
// =========================================================
public sealed class GetOperationsClaimFileUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsFileStore _files;

    public GetOperationsClaimFileUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, IOperationsFileStore files)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _files = files ?? throw new ArgumentNullException(nameof(files));
    }

    public async Task<GetOperationsClaimFileResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsClaimFileRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetOperationsClaimFileResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (await _claims.GetAsync(request.ClaimId, cancellationToken) is not { } claim || await _desk.SeenAsync(access, claim, cancellationToken) is null
            || claim.Files.FirstOrDefault(item => item.Id == request.FileId) is not { } file
            || await _files.ReadAsync(context.RequiredTenantId, file.Key, cancellationToken) is not { } content)
        {
            return GetOperationsClaimFileResponse.Failure(OperationsClaimErrors.NotFound);
        }

        return GetOperationsClaimFileResponse.Success(content, file.ContentType, file.Name);
    }
}
