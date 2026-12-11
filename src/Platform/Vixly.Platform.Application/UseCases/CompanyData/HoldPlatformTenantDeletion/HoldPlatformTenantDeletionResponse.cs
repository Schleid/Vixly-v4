using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.CompanyData.HoldPlatformTenantDeletion;

// =========================================================
// FILE: HoldPlatformTenantDeletionResponse.cs
//
// PURPOSE:
// Puts the deletion of a closed company’s data on hold, with a reason (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class HoldPlatformTenantDeletionResponse
{
    private HoldPlatformTenantDeletionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static HoldPlatformTenantDeletionResponse Success() => new() { Succeeded = true };

    public static HoldPlatformTenantDeletionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new HoldPlatformTenantDeletionResponse { Error = error };
    }
}
