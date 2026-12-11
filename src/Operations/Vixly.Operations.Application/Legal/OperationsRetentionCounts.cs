namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsRetentionCounts.cs
//
// PURPOSE:
// How many records a clean-up removed, or would remove today (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Carry the values between the pages, the use cases and the clean-up
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record OperationsRetentionCounts(int Accounts, int Waiting, int Photos, int Conversations, int TextLog)
{
    public int Total => Accounts + Photos + Conversations + TextLog;
}
