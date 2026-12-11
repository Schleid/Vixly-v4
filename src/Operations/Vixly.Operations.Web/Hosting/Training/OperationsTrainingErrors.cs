using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingErrors.cs
//
// PURPOSE:
// Why a training load or reset is refused (owner, 2026-11-06).
//
// RESPONSIBILITIES:
// - Name each refusal by a code; the text lives in OperationsText
//
// IMPORTANT NOTES:
// - Codes, never text (L-1)
// =========================================================
public static class OperationsTrainingErrors
{
    public static Error Closed { get; } = Error.Create("ops.training.closed");

    public static Error NotAllowed { get; } = Error.Create("ops.training.not_allowed");

    public static Error Running { get; } = Error.Create("ops.training.running");

    public static Error NotEmpty { get; } = Error.Create("ops.training.not_empty");

    public static Error SlugMismatch { get; } = Error.Create("ops.training.slug_mismatch");

    public static Error Stopped { get; } = Error.Create("ops.training.stopped");

    // A branch and a warehouse share one list of codes: the company's own location already holds one the training needs (owner, 2026-11-06).
    public static Error CodeInUse { get; } = Error.Create("ops.training.code_in_use");

    // The reset's own login (ConnectionStrings:OperationsTrainingReset, staging only) and why it could not be used (owner, 2026-11-06).
    public static Error ResetNotAllowed { get; } = Error.Create("ops.training.reset_not_allowed");

    public static Error ResetLoginRefused { get; } = Error.Create("ops.training.reset_login_refused");

    public static Error ResetLoginFailed { get; } = Error.Create("ops.training.reset_login_failed");

    public static Error ResetOtherDatabase { get; } = Error.Create("ops.training.reset_other_database");

    // Owner, 2026-12-10: the company's plan leaves out a module the story fills; nothing is emptied or loaded.
    public static Error PlanMissing { get; } = Error.Create("ops.training.plan_missing");
}
