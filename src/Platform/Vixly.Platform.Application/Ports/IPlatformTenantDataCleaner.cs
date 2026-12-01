namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformTenantDataCleaner.cs
//
// PURPOSE:
// Control's own clean-up once Operations deleted a closed company's data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Remove the notes, change requests (with their proofs), devices and their history, support requests and terms reminders
// - Retire the saved cards and the card consent; empty the registrations' personal details
//
// IMPORTANT NOTES:
// - Deletions run at once and can be repeated; the other changes are saved with the caller's unit of work
// - Kept: invoices, payments, card payments, credit notes, collections, subscriptions, the terms acceptances,
//   the history and the company's address (slug), which is never given to another company
// =========================================================
public interface IPlatformTenantDataCleaner
{
    // The number of records removed or emptied.
    Task<int> CleanAsync(Guid platformTenantId, DateTimeOffset utcNow, CancellationToken cancellationToken);
}
