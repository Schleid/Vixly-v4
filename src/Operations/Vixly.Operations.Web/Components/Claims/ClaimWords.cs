using System.Globalization;
using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Web.Components.Claims;

// =========================================================
// FILE: ClaimWords.cs
//
// PURPOSE:
// How the claims pages show a claim's step and money (Slice 5B step 2).
//
// RESPONSIBILITIES:
// - The tone of a step's pill, whether a decided amount waits for approval, an amount with its currency
//
// IMPORTANT NOTES:
// - Display only; the rules are in OperationsClaim and the use cases
// =========================================================
public static class ClaimWords
{
    public static string Tone(OperationsClaimStatus status) => status switch
    {
        OperationsClaimStatus.Settled or OperationsClaimStatus.Closed => "active",
        OperationsClaimStatus.Decided => "invited",
        _ => "pending"
    };

    // Decided above the company's approval amount (or with none set), and not approved yet.
    public static bool WaitsForApproval(OperationsClaim claim, decimal? limit)
    {
        ArgumentNullException.ThrowIfNull(claim);
        return claim.Status == OperationsClaimStatus.Decided && claim.Offered is > 0 && !(limit is { } amount && claim.Offered <= amount) && claim.ApprovedAmount is null;
    }

    public static string Money(decimal? amount, string currency) =>
        amount is { } value ? value.ToString("N2", CultureInfo.CurrentCulture) + " " + currency : "—";

    // An amount as a form field shows it (a plain number with a dot).
    public static string Field(decimal? amount) => amount?.ToString("0.00", CultureInfo.InvariantCulture) ?? string.Empty;
}
