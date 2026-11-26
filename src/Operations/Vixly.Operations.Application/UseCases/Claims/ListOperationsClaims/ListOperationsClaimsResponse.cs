using Vixly.Operations.Application.Claims;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.ListOperationsClaims;

// =========================================================
// FILE: ListOperationsClaimsResponse.cs
//
// PURPOSE:
// The claims at the warehouses where the person handles claims, by step (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ListOperationsClaimsResponse
{
    private ListOperationsClaimsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<OperationsClaim> Items { get; private init; } = Array.Empty<OperationsClaim>();

    public int TotalCount { get; private init; }

    public IReadOnlyList<OperationsWarehouse> Warehouses { get; private init; } = Array.Empty<OperationsWarehouse>();

    // The customer code of each claim's customer.
    public IReadOnlyDictionary<Guid, string> Customers { get; private init; } = new Dictionary<Guid, string>();

    // The company's approval amount (none: every settlement is approved), and whether the person approves.
    public decimal? ApprovalLimit { get; private init; }

    public bool CanApprove { get; private init; }

    public static ListOperationsClaimsResponse Success(IReadOnlyList<OperationsClaim> items, int totalCount, IReadOnlyList<OperationsWarehouse> warehouses, IReadOnlyDictionary<Guid, string> customers, decimal? approvalLimit, bool canApprove)
    {
        return new ListOperationsClaimsResponse { Succeeded = true, Items = items, TotalCount = totalCount, Warehouses = warehouses, Customers = customers, ApprovalLimit = approvalLimit, CanApprove = canApprove };
    }

    public static ListOperationsClaimsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListOperationsClaimsResponse { Error = error };
    }
}
