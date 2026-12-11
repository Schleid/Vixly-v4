namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsRetentionPeriods.cs
//
// PURPOSE:
// The months the company keeps each kind of data; empty means kept (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Carry the values between the pages, the use cases and the clean-up
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record OperationsRetentionPeriods(int? ClosedAccounts, int? Photos, int? Conversations, int? TextLog)
{
    // True when a period is set for the first time or made shorter: more data would go than before.
    public bool RemovesMoreThan(OperationsRetentionPeriods before)
    {
        ArgumentNullException.ThrowIfNull(before);

        return Shorter(ClosedAccounts, before.ClosedAccounts) || Shorter(Photos, before.Photos) || Shorter(Conversations, before.Conversations) || Shorter(TextLog, before.TextLog);
    }

    private static bool Shorter(int? now, int? before) => now is { } months && (before is null || months < before);
}
