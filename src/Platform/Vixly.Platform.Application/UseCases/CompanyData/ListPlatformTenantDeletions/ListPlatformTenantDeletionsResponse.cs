using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.CompanyData.ListPlatformTenantDeletions;

// =========================================================
// FILE: ListPlatformTenantDeletionsResponse.cs
//
// PURPOSE:
// The deletion of a closed company’s data, as its page in Control shows it (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class ListPlatformTenantDeletionsResponse
{
    private ListPlatformTenantDeletionsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<PlatformTenantDeletion> Items { get; private init; } = Array.Empty<PlatformTenantDeletion>();

    public bool DeletionOn { get; private init; }

    // With the payment rule on: what the company owes, else null.
    public string? Owed { get; private init; }

    public static ListPlatformTenantDeletionsResponse Success(IReadOnlyList<PlatformTenantDeletion> items, bool deletionOn, string? owed) =>
        new() { Succeeded = true, Items = items, DeletionOn = deletionOn, Owed = owed };

    public static ListPlatformTenantDeletionsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ListPlatformTenantDeletionsResponse { Error = error };
    }
}
