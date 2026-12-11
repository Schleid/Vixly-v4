using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsStates.cs
//
// PURPOSE:
// Works out each version's state from the dates (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Say which version is in effect, scheduled or replaced
//
// IMPORTANT NOTES:
// - The newest published version whose date has come is in effect; older published ones are replaced
// =========================================================
public static class OperationsCustomerTermsStates
{
    public static OperationsCustomerTermsState Of(OperationsCustomerTermsDocument document, IReadOnlyList<OperationsCustomerTermsDocument> all, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(all);

        if (document.IsDraft)
        {
            return OperationsCustomerTermsState.Draft;
        }

        if (!document.IsInEffect(utcNow))
        {
            return OperationsCustomerTermsState.Scheduled;
        }

        OperationsCustomerTermsDocument? current = Current(all, document.Kind, utcNow);
        return current?.Id == document.Id ? OperationsCustomerTermsState.InEffect : OperationsCustomerTermsState.Replaced;
    }

    public static OperationsCustomerTermsDocument? Current(IEnumerable<OperationsCustomerTermsDocument> all, OperationsCustomerTermsKind kind, DateTimeOffset utcNow) =>
        all.Where(item => item.Kind == kind && item.IsInEffect(utcNow))
            .OrderByDescending(item => item.EffectiveUtc)
            .ThenByDescending(item => item.PublishedUtc)
            .FirstOrDefault();
}
