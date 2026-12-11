using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Paging;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.ListPlatformDataRequests;

// =========================================================
// FILE: ListPlatformDataRequestsResponse.cs
//
// PURPOSE:
// The result of: pages the data requests that reached TechCrafters (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListPlatformDataRequestsResponse
{
    private ListPlatformDataRequestsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public PagedResult<PlatformDataRequestItem>? Requests { get; private init; }

    public DateOnly Today { get; private init; }

    public int AnswerDays { get; private init; }

    public bool CanManage { get; private init; }

    public static ListPlatformDataRequestsResponse Success(PagedResult<PlatformDataRequestItem> requests, DateOnly today, int answerDays, bool canManage)
    {
        return new ListPlatformDataRequestsResponse { Succeeded = true, Requests = requests, Today = today, AnswerDays = answerDays, CanManage = canManage };
    }

    public static ListPlatformDataRequestsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListPlatformDataRequestsResponse { Error = error };
    }
}
