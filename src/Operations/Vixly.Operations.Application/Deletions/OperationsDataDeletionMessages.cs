namespace Vixly.Operations.Application.Deletions;

// =========================================================
// FILE: OperationsDataDeletionMessages.cs
//
// PURPOSE:
// The outbox messages of the deletion of a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Name each message
//
// IMPORTANT NOTES:
// - Versioned names; never rename
// =========================================================
public static class OperationsDataDeletionMessages
{
    public const string ControlRequested = "ops.deletions.control_requested.v1";

    public const string Report = "ops.deletions.report.v1";
}
