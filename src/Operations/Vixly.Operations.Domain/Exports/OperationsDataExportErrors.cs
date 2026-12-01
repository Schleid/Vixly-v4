using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Domain.Exports;

// =========================================================
// FILE: OperationsDataExportErrors.cs
//
// PURPOSE:
// Error codes of the company data export (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Name every refusal
//
// IMPORTANT NOTES:
// - Codes, never text (L-1)
// =========================================================
public static class OperationsDataExportErrors
{
    public static Error Running { get; } = Error.Create("ops.exports.running");

    public static Error NotReady { get; } = Error.Create("ops.exports.not_ready");

    public static Error NotFound { get; } = Error.Create("ops.exports.not_found");

    public static Error Failed { get; } = Error.Create("ops.exports.failed");

    // Owner, 2026-11-27: the payment rule; amount lists what is overdue, per currency.
    public static Error Overdue(string amount) => Error.Create("ops.exports.overdue", ("amount", amount));

    public static Error NotChecked { get; } = Error.Create("ops.exports.not_checked");
}
