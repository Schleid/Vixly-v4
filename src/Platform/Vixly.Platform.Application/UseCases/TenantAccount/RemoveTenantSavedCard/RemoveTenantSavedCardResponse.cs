using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.RemoveTenantSavedCard;

// =========================================================
// FILE: RemoveTenantSavedCardResponse.cs
//
// PURPOSE:
// The result of: the company's Owner removes a card it saved; the next newest becomes the default (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class RemoveTenantSavedCardResponse
{
    private RemoveTenantSavedCardResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static RemoveTenantSavedCardResponse Success()
    {
        return new RemoveTenantSavedCardResponse { Succeeded = true };
    }

    public static RemoveTenantSavedCardResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new RemoveTenantSavedCardResponse { Error = error };
    }
}
