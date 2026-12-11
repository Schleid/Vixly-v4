using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Paging;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceFile;

// =========================================================
// FILE: GetPlatformComplianceFileUseCase.cs
//
// PURPOSE:
// Gives a file kept in a data request or incident record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only; sent as a download
// =========================================================
public sealed class GetPlatformComplianceFileUseCase
{
    private readonly PlatformComplianceAdministration _compliance;

    public GetPlatformComplianceFileUseCase(PlatformComplianceAdministration compliance)
    {
        _compliance = compliance ?? throw new ArgumentNullException(nameof(compliance));
    }

    public async Task<GetPlatformComplianceFileResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        GetPlatformComplianceFileRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _compliance.AuthorizeAsync(context, PlatformPermissions.ComplianceView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return GetPlatformComplianceFileResponse.Failure(refused);
        }

        return await _compliance.Records.GetFileAsync(request.EntryId, cancellationToken) is { } file
            ? GetPlatformComplianceFileResponse.Success(file)
            : GetPlatformComplianceFileResponse.Failure(PlatformComplianceErrors.NotFound);
    }
}
