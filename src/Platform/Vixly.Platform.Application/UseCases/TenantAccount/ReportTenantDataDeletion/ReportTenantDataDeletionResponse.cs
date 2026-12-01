using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.ReportTenantDataDeletion;

// =========================================================
// FILE: ReportTenantDataDeletionResponse.cs
//
// PURPOSE:
// Operations reports that a closed company’s data is deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class ReportTenantDataDeletionResponse
{
    private ReportTenantDataDeletionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ReportTenantDataDeletionResponse Success() => new() { Succeeded = true };

    public static ReportTenantDataDeletionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ReportTenantDataDeletionResponse { Error = error };
    }
}
