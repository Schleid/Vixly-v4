using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.GetTenantDataExportAllowance;

// =========================================================
// FILE: GetTenantDataExportAllowanceResponse.cs
//
// PURPOSE:
// Whether an open company’s Owner may export its data now (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the answer and what is overdue
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetTenantDataExportAllowanceResponse
{
    private GetTenantDataExportAllowanceResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public bool Allowed { get; private init; }

    public IReadOnlyList<PlatformMoneyItem> Overdue { get; private init; } = Array.Empty<PlatformMoneyItem>();

    public static GetTenantDataExportAllowanceResponse Success(bool allowed, IReadOnlyList<PlatformMoneyItem> overdue) => new() { Succeeded = true, Allowed = allowed, Overdue = overdue };

    public static GetTenantDataExportAllowanceResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetTenantDataExportAllowanceResponse { Error = error };
    }
}
