namespace Vixly.Platform.Application.UseCases.Tenants.ListPlatformTenantDataExports;

// =========================================================
// FILE: ListPlatformTenantDataExportsRequest.cs
//
// PURPOSE:
// The data exports asked for one company (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the company
//
// IMPORTANT NOTES:
// - The newest ten
// =========================================================
public sealed class ListPlatformTenantDataExportsRequest
{
    public Guid PlatformTenantId { get; init; }
}
