using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.Claims;

// =========================================================
// FILE: OperationsClaimFilter.cs
//
// PURPOSE:
// What the claims list shows (Slice 5B step 2 (built 2026-11-06)).
//
// RESPONSIBILITIES:
// - The group of steps, a warehouse, a customer
//
// IMPORTANT NOTES:
// - Groups: open (every step before settled), decided, settled, closed, or all
// =========================================================
public sealed record OperationsClaimFilter(string Group, Guid? WarehouseId, Guid? CustomerId)
{
    public const string Open = "open";

    public const string Decided = "decided";

    public const string Settled = "settled";

    public const string Closed = "closed";

    public const string All = "all";

    public static IReadOnlyList<string> Groups { get; } = new[] { Open, Decided, Settled, Closed, All };

    public IReadOnlyList<OperationsClaimStatus> Statuses => Group switch
    {
        Decided => new[] { OperationsClaimStatus.Decided },
        Settled => new[] { OperationsClaimStatus.Settled },
        Closed => new[] { OperationsClaimStatus.Closed },
        All => Enum.GetValues<OperationsClaimStatus>(),
        _ => new[] { OperationsClaimStatus.Open, OperationsClaimStatus.WaitingForCustomer, OperationsClaimStatus.UnderReview, OperationsClaimStatus.FiledWithInsurer }
    };
}
