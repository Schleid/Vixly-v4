namespace Vixly.Operations.Application.UseCases.Company.RemoveOperationsSavedCard;

// =========================================================
// FILE: RemoveOperationsSavedCardRequest.cs
//
// PURPOSE:
// The company's Owner removes a card it saved (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class RemoveOperationsSavedCardRequest
{
    // The second factor (authenticator code, or the password when the company allows it).
    public string Code { get; init; } = string.Empty;

    public Guid CardId { get; init; }
}
