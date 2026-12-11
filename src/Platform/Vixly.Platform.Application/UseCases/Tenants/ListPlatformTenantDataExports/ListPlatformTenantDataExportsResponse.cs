using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Tenants.ListPlatformTenantDataExports;

// =========================================================
// FILE: ListPlatformTenantDataExportsResponse.cs
//
// PURPOSE:
// The data exports asked for one company, and whether a new one may be asked (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Never thrown for an expected refusal
// =========================================================
public sealed class ListPlatformTenantDataExportsResponse
{
    private ListPlatformTenantDataExportsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<Vixly.Platform.Domain.Tenants.PlatformTenantDataExport> Items { get; private init; } = Array.Empty<Vixly.Platform.Domain.Tenants.PlatformTenantDataExport>();

    // Null when a new export may be asked now.
    public Error? Refusal { get; private init; }

    public bool IsClosed { get; private init; }

    public static ListPlatformTenantDataExportsResponse Success(IReadOnlyList<Vixly.Platform.Domain.Tenants.PlatformTenantDataExport> items, Error? refusal, bool isClosed)
    {
        return new ListPlatformTenantDataExportsResponse { Succeeded = true, Items = items, Refusal = refusal, IsClosed = isClosed };
    }

    public static ListPlatformTenantDataExportsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ListPlatformTenantDataExportsResponse { Error = error };
    }
}
