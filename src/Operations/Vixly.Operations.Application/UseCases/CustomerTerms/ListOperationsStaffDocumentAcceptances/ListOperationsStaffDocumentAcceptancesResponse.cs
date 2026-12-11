using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.ListOperationsStaffDocumentAcceptances;

// =========================================================
// FILE: ListOperationsStaffDocumentAcceptancesResponse.cs
//
// PURPOSE:
// The result of: lists who read each version of the staff notice and who accepted each version of the partner agreement, and who has not yet (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListOperationsStaffDocumentAcceptancesResponse
{
    private ListOperationsStaffDocumentAcceptancesResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsCustomerTermsDocument> Versions { get; private init; } = Array.Empty<OperationsCustomerTermsDocument>();

    public OperationsCustomerTermsDocument? Selected { get; private init; }

    public IReadOnlyList<OperationsStaffDocumentLine> Accepted { get; private init; } = Array.Empty<OperationsStaffDocumentLine>();

    // Expected people who have not read or accepted the selected version, when it is the one in effect.
    public IReadOnlyList<OperationsStaffDocumentLine> Waiting { get; private init; } = Array.Empty<OperationsStaffDocumentLine>();

    public static ListOperationsStaffDocumentAcceptancesResponse Success(IReadOnlyList<OperationsCustomerTermsDocument> versions, OperationsCustomerTermsDocument? selected, IReadOnlyList<OperationsStaffDocumentLine> accepted, IReadOnlyList<OperationsStaffDocumentLine> waiting)
    {
        return new ListOperationsStaffDocumentAcceptancesResponse { Succeeded = true, Versions = versions, Selected = selected, Accepted = accepted, Waiting = waiting };
    }

    public static ListOperationsStaffDocumentAcceptancesResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListOperationsStaffDocumentAcceptancesResponse { Error = error };
    }
}
