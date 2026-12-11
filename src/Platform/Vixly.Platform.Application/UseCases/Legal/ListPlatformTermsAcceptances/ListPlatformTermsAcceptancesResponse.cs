using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Legal.ListPlatformTermsAcceptances;

// =========================================================
// FILE: ListPlatformTermsAcceptancesResponse.cs
//
// PURPOSE:
// The result of: pages every company's acceptances of Vixly's Terms, with the companies Missing one (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListPlatformTermsAcceptancesResponse
{
    private ListPlatformTermsAcceptancesResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Vixly.Shared.Kernel.Paging.PagedResult<PlatformAcceptanceRow>? Acceptances { get; private init; }

    public IReadOnlyList<PlatformMissingAcceptanceItem> Missing { get; private init; } = Array.Empty<PlatformMissingAcceptanceItem>();

    public IReadOnlyList<string> Versions { get; private init; } = Array.Empty<string>();

    public static ListPlatformTermsAcceptancesResponse Success(Vixly.Shared.Kernel.Paging.PagedResult<PlatformAcceptanceRow> acceptances, IReadOnlyList<PlatformMissingAcceptanceItem> missing, IReadOnlyList<string> versions)
    {
        return new ListPlatformTermsAcceptancesResponse { Succeeded = true, Acceptances = acceptances, Missing = missing, Versions = versions };
    }

    public static ListPlatformTermsAcceptancesResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListPlatformTermsAcceptancesResponse { Error = error };
    }
}
