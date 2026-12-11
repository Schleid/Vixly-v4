namespace Vixly.Platform.Application.UseCases.TenantAccount.RemoveTenantSavedCard;

// =========================================================
// FILE: RemoveTenantSavedCardRequest.cs
//
// PURPOSE:
// The company's Owner removes a card it saved; the next newest becomes the default (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class RemoveTenantSavedCardRequest
{
    public Guid SavedCardId { get; init; }
}
