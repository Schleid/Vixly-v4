using Vixly.Operations.Application.Legal;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.SaveOperationsRetention;

// =========================================================
// FILE: SaveOperationsRetentionResponse.cs
//
// PURPOSE:
// The result of: saves the company's keeping periods, first showing what a new or shorter period would remove today (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SaveOperationsRetentionResponse
{
    private SaveOperationsRetentionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    // False when the counts are shown for confirmation and nothing is saved yet.
    public bool Saved { get; private init; }

    public OperationsRetentionCounts? Preview { get; private init; }

    public static SaveOperationsRetentionResponse Success(bool saved, OperationsRetentionCounts? preview)
    {
        return new SaveOperationsRetentionResponse { Succeeded = true, Saved = saved, Preview = preview };
    }

    public static SaveOperationsRetentionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SaveOperationsRetentionResponse { Error = error };
    }
}
