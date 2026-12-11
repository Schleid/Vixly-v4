using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Legal.GetPlatformEmailCatalogue;

// =========================================================
// FILE: GetPlatformEmailCatalogueResponse.cs
//
// PURPOSE:
// The result of: lists every email and text message Vixly sends, with its wording and review state (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPlatformEmailCatalogueResponse
{
    private GetPlatformEmailCatalogueResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<PlatformEmailCatalogueRow> Rows { get; private init; } = Array.Empty<PlatformEmailCatalogueRow>();

    public bool CanReview { get; private init; }

    public static GetPlatformEmailCatalogueResponse Success(IReadOnlyList<PlatformEmailCatalogueRow> rows, bool canReview)
    {
        return new GetPlatformEmailCatalogueResponse { Succeeded = true, Rows = rows, CanReview = canReview };
    }

    public static GetPlatformEmailCatalogueResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPlatformEmailCatalogueResponse { Error = error };
    }
}
