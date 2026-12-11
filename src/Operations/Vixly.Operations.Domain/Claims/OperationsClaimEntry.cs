namespace Vixly.Operations.Domain.Claims;

// =========================================================
// FILE: OperationsClaimEntry.cs
//
// PURPOSE:
// One line of a claim's history: a message with the customer, an internal note, or a step (Slice 5B step 2 (design approved by the owner, 2026-10-19; built 2026-11-06), section 5).
//
// RESPONSIBILITIES:
// - The words (or the step code), who wrote them and when
//
// IMPORTANT NOTES:
// - Kept inside its claim; staff are never named to the customer (as on tickets)
// =========================================================
public sealed class OperationsClaimEntry
{
    private OperationsClaimEntry()
    {
        Text = string.Empty;
    }

    internal OperationsClaimEntry(OperationsClaimEntryKind kind, bool fromCustomer, Guid? userId, string text, DateTimeOffset utc)
    {
        (Kind, FromCustomer, UserId, Text, Utc) = (kind, fromCustomer, userId, text, utc);
    }

    public OperationsClaimEntryKind Kind { get; private set; }

    public bool FromCustomer { get; private set; }

    public Guid? UserId { get; private set; }

    // The words; for a step, its code (the page says it in the reader's language).
    public string Text { get; private set; }

    public DateTimeOffset Utc { get; private set; }

    // Owner, 2026-12-03 (keeping data): the words of a message or a note go; steps keep their code.
    internal void Forget()
    {
        if (Kind != OperationsClaimEntryKind.Step)
        {
            Text = Vixly.Operations.Domain.Legal.OperationsLegalLimits.Removed;
        }
    }
}
