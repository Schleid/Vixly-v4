using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsRow.cs
//
// PURPOSE:
// One version on the terms and privacy page (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry what the list shows
//
// IMPORTANT NOTES:
// - Accepted is the number of customers who accepted that version
// =========================================================
public sealed record OperationsCustomerTermsRow(
    Guid Id,
    OperationsCustomerTermsKind Kind,
    string Version,
    OperationsCustomerTermsState State,
    bool AcceptanceRequired,
    DateTimeOffset? EffectiveUtc,
    DateTimeOffset? PublishedUtc,
    int Accepted);
