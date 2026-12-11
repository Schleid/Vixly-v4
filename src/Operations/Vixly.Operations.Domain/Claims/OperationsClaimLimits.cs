namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimLimits.cs
//
// PURPOSE:
// The sizes and counts of claims (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06)).
//
// RESPONSIBILITIES:
// - Lengths of texts, counts of messages, files and recoveries, the largest amount
//
// IMPORTANT NOTES:
// - The table columns use the same lengths
// =========================================================
public static class OperationsClaimLimits
{
    public const int TextMaxLength = 2000;

    public const int ReasonMaxLength = 1000;

    public const int NameMaxLength = 200;

    public const int ReferenceMaxLength = 60;

    public const int MaxEntries = 200;

    public const int MaxFiles = 20;

    public const int MaxRecoveries = 10;

    public const int MaxParcels = 50;

    // Claims shown per page of the list.
    public const int PageSize = 25;

    public const decimal MaxAmount = 10_000_000m;

    // A deadline to claim, in days (blank: none).
    public const int MaxDeadlineDays = 730;
}
