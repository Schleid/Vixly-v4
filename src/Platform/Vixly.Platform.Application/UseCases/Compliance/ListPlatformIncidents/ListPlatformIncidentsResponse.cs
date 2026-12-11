using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Paging;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.ListPlatformIncidents;

// =========================================================
// FILE: ListPlatformIncidentsResponse.cs
//
// PURPOSE:
// The result of: pages the security incidents, newest first (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListPlatformIncidentsResponse
{
    private ListPlatformIncidentsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public PagedResult<PlatformIncidentItem>? Incidents { get; private init; }

    public bool CanManage { get; private init; }

    public static ListPlatformIncidentsResponse Success(PagedResult<PlatformIncidentItem> incidents, bool canManage)
    {
        return new ListPlatformIncidentsResponse { Succeeded = true, Incidents = incidents, CanManage = canManage };
    }

    public static ListPlatformIncidentsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListPlatformIncidentsResponse { Error = error };
    }
}
