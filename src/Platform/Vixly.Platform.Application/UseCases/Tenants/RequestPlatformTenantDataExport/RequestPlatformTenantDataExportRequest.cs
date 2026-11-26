namespace Vixly.Platform.Application.UseCases.Tenants.RequestPlatformTenantDataExport;

// =========================================================
// FILE: RequestPlatformTenantDataExportRequest.cs
//
// PURPOSE:
// Ask for the data export of a company whose account ended (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the company
//
// IMPORTANT NOTES:
// - Nothing else: Operations finds the Owner on file
// =========================================================
public sealed class RequestPlatformTenantDataExportRequest
{
    public Guid PlatformTenantId { get; init; }
}
