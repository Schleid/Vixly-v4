using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Domain.Tenants;

// =========================================================
// FILE: PlatformTenantDataExportErrors.cs
//
// PURPOSE:
// Refusals of the data export of a closed company (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Name each refusal once
//
// IMPORTANT NOTES:
// - Each has text in PlatformText
// =========================================================
public static class PlatformTenantDataExportErrors
{
    public static Error NotClosed { get; } = Error.Create("platform.tenants.export_not_closed");

    // Owner, 2026-11-27: the window comes from the company data settings.
    public static Error WindowOverAfter(int days) => Error.Create("platform.tenants.export_window_over", ("days", days));

    // Owner, 2026-11-27: the payment rule; amount lists what is owed, per currency.
    public static Error BalanceOwed(string amount) => Error.Create("platform.tenants.export_balance_owed", ("amount", amount));

    public static Error AlreadyOpen { get; } = Error.Create("platform.tenants.export_open");

    public static Error NotFound { get; } = Error.Create("platform.tenants.export_not_found");

    public static Error ResultInvalid { get; } = Error.Create("platform.tenants.export_result_invalid");
}
