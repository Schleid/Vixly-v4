using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantDataExport;

// =========================================================
// FILE: ReportTenantDataExportResponse.cs
//
// PURPOSE:
// The outcome of a data export report from Operations (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Never thrown for an expected refusal
// =========================================================
public sealed class ReportTenantDataExportResponse
{
    private ReportTenantDataExportResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ReportTenantDataExportResponse Success()
    {
        return new ReportTenantDataExportResponse { Succeeded = true };
    }

    public static ReportTenantDataExportResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ReportTenantDataExportResponse { Error = error };
    }
}
