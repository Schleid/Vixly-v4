using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Tenants.RequestPlatformTenantDataExport;

// =========================================================
// FILE: RequestPlatformTenantDataExportResponse.cs
//
// PURPOSE:
// The outcome of asking for a closed company’s data export (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Never thrown for an expected refusal
// =========================================================
public sealed class RequestPlatformTenantDataExportResponse
{
    private RequestPlatformTenantDataExportResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid ExportId { get; private init; }

    public static RequestPlatformTenantDataExportResponse Success(Guid exportId)
    {
        return new RequestPlatformTenantDataExportResponse { Succeeded = true, ExportId = exportId };
    }

    public static RequestPlatformTenantDataExportResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new RequestPlatformTenantDataExportResponse { Error = error };
    }
}
