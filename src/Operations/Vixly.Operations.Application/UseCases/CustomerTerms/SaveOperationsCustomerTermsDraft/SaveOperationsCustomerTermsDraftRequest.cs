namespace Vixly.Operations.Application.UseCases.CustomerTerms.SaveOperationsCustomerTermsDraft;

// =========================================================
// FILE: SaveOperationsCustomerTermsDraftRequest.cs
//
// PURPOSE:
// Save a draft: its version, dates and one language's text (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsCustomerTermsDraftRequest
{
    public Guid DocumentId { get; init; }

    public string? Version { get; init; }

    public bool AcceptanceRequired { get; init; }

    // The day it takes effect, in the company's time zone; none: when it is published.
    public DateOnly? EffectiveDate { get; init; }

    public string? Language { get; init; }

    public string? Body { get; init; }

    public string? Summary { get; init; }
}
