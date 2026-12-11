using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Legal.GetPublicLegalVersions;

// =========================================================
// FILE: GetPublicLegalVersionsResponse.cs
//
// PURPOSE:
// The result of: lists the published and earlier versions of the Terms for the public legal page (owner, 2026-12-03, audit A1).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPublicLegalVersionsResponse
{
    private GetPublicLegalVersionsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<PlatformLegalVersionItem> Versions { get; private init; } = Array.Empty<PlatformLegalVersionItem>();

    public static GetPublicLegalVersionsResponse Success(IReadOnlyList<PlatformLegalVersionItem> versions)
    {
        return new GetPublicLegalVersionsResponse { Succeeded = true, Versions = versions };
    }

    public static GetPublicLegalVersionsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPublicLegalVersionsResponse { Error = error };
    }
}
