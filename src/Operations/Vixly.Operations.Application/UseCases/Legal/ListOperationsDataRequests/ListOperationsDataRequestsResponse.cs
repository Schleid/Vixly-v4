using Vixly.Operations.Application.Legal;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.ListOperationsDataRequests;

// =========================================================
// FILE: ListOperationsDataRequestsResponse.cs
//
// PURPOSE:
// The result of: pages the company's data requests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListOperationsDataRequestsResponse
{
    private ListOperationsDataRequestsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsDataRequestRow> Items { get; private init; } = Array.Empty<OperationsDataRequestRow>();

    public int Total { get; private init; }

    public DateOnly Today { get; private init; }

    public int AnswerDays { get; private init; }

    public bool CanHandle { get; private init; }

    public static ListOperationsDataRequestsResponse Success(IReadOnlyList<OperationsDataRequestRow> items, int total, DateOnly today, int answerDays, bool canHandle)
    {
        return new ListOperationsDataRequestsResponse { Succeeded = true, Items = items, Total = total, Today = today, AnswerDays = answerDays, CanHandle = canHandle };
    }

    public static ListOperationsDataRequestsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListOperationsDataRequestsResponse { Error = error };
    }
}
