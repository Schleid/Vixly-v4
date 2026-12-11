using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.CompanyData.ReleasePlatformTenantDeletion;

// =========================================================
// FILE: ReleasePlatformTenantDeletionResponse.cs
//
// PURPOSE:
// Lifts the hold on the deletion of a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class ReleasePlatformTenantDeletionResponse
{
    private ReleasePlatformTenantDeletionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static ReleasePlatformTenantDeletionResponse Success() => new() { Succeeded = true };

    public static ReleasePlatformTenantDeletionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ReleasePlatformTenantDeletionResponse { Error = error };
    }
}
