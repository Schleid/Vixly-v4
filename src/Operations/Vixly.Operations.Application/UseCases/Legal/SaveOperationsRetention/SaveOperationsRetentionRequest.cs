namespace Vixly.Operations.Application.UseCases.Legal.SaveOperationsRetention;

// =========================================================
// FILE: SaveOperationsRetentionRequest.cs
//
// PURPOSE:
// Saves the company's keeping periods, first showing what a new or shorter period would remove today (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsRetentionRequest
{
    public int? ClosedAccounts { get; init; }

    public int? Photos { get; init; }

    public int? Conversations { get; init; }

    public int? TextLog { get; init; }

    // The person saw the counts and confirmed.
    public bool Confirmed { get; init; }
}
