using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Operations.Infrastructure.Persistence;

namespace Vixly.Operations.Infrastructure.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsGate.cs
//
// PURPOSE:
// Whether a signed-in customer must accept the company's new terms before going on (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Read the versions in effect, kept a minute per company
// - Say whether a session is held back; remember an acceptance for ten minutes, so a customer who accepted costs no query
//
// IMPORTANT NOTES:
// - Only terms that need acceptance hold a customer back
// - An unknown or ended session is not held back here: the call itself answers that the session is gone
// =========================================================
internal sealed class OperationsCustomerTermsGate : IOperationsCustomerTermsGate
{
    private static readonly TimeSpan CurrentKeptFor = TimeSpan.FromMinutes(1);

    private static readonly TimeSpan AcceptedKeptFor = TimeSpan.FromMinutes(10);

    private readonly OperationsDbContext _context;

    private readonly IOperationsTenantScope _scope;

    private readonly IMemoryCache _cache;

    private readonly OperationsCustomerAccounts _accounts;

    private readonly TimeProvider _timeProvider;

    public OperationsCustomerTermsGate(OperationsDbContext context, IOperationsTenantScope scope, IMemoryCache cache, OperationsCustomerAccounts accounts, TimeProvider timeProvider)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<bool> BlocksAsync(string? sessionToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(sessionToken) || _scope.TenantId is not { } tenantId
            || await CurrentAsync(tenantId, OperationsCustomerTermsKind.Terms, cancellationToken) is not { AcceptanceRequired: true } terms)
        {
            return false;
        }

        string session = Key("session", tenantId, _accounts.HashToken(sessionToken), terms.Id);

        if (_cache.TryGetValue(session, out _))
        {
            return false;
        }

        if (await _accounts.SignedInAsync(sessionToken, cancellationToken) is not { } signedIn)
        {
            return false;
        }

        if (!await HasAcceptedAsync(tenantId, signedIn.Customer.Id, terms.Id, cancellationToken))
        {
            return true;
        }

        _cache.Set(session, true, AcceptedKeptFor);
        return false;
    }

    public async Task<OperationsCustomerTermsStanding> StandingAsync(Guid customerId, CancellationToken cancellationToken)
    {
        if (_scope.TenantId is not { } tenantId)
        {
            return OperationsCustomerTermsStanding.None;
        }

        DateTimeOffset since = _timeProvider.GetUtcNow().AddDays(-OperationsCustomerTermsStanding.ChangedDays);
        Current? terms = await CurrentAsync(tenantId, OperationsCustomerTermsKind.Terms, cancellationToken);
        Current? privacy = await CurrentAsync(tenantId, OperationsCustomerTermsKind.Privacy, cancellationToken);
        bool due = terms is { AcceptanceRequired: true } && !await HasAcceptedAsync(tenantId, customerId, terms.Id, cancellationToken);
        return new OperationsCustomerTermsStanding(due, terms is { AcceptanceRequired: false } && terms.EffectiveUtc >= since, privacy is not null && privacy.EffectiveUtc >= since);
    }

    public void Accepted(Guid customerId, Guid documentId)
    {
        if (_scope.TenantId is { } tenantId)
        {
            _cache.Set(Key("customer", tenantId, customerId.ToString("N"), documentId), true, AcceptedKeptFor);
        }
    }

    public async Task<OperationsCustomerTermsPublished> PublishedAsync(CancellationToken cancellationToken)
    {
        if (_scope.TenantId is not { } tenantId)
        {
            return OperationsCustomerTermsPublished.None;
        }

        Current? terms = await CurrentAsync(tenantId, OperationsCustomerTermsKind.Terms, cancellationToken);
        Current? privacy = await CurrentAsync(tenantId, OperationsCustomerTermsKind.Privacy, cancellationToken);
        return new OperationsCustomerTermsPublished(terms is { AcceptanceRequired: true } ? terms.Version : null, terms is not null, privacy is not null);
    }

    private async Task<bool> HasAcceptedAsync(Guid tenantId, Guid customerId, Guid documentId, CancellationToken cancellationToken)
    {
        string key = Key("customer", tenantId, customerId.ToString("N"), documentId);

        if (_cache.TryGetValue(key, out _))
        {
            return true;
        }

        bool accepted = await _context.CustomerTermsAcceptances.AsNoTracking().AnyAsync(item => item.CustomerId == customerId && item.DocumentId == documentId, cancellationToken);

        if (accepted)
        {
            _cache.Set(key, true, AcceptedKeptFor);
        }

        return accepted;
    }

    private async Task<Current?> CurrentAsync(Guid tenantId, OperationsCustomerTermsKind kind, CancellationToken cancellationToken)
    {
        string key = "vx-customer-terms:" + tenantId.ToString("N") + ":" + kind;

        if (_cache.TryGetValue(key, out Current? kept))
        {
            return kept is { Id: var id } && id != Guid.Empty ? kept : null;
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        Current? found = await _context.CustomerTermsDocuments.AsNoTracking()
            .Where(item => item.Kind == kind && item.Status == OperationsCustomerTermsStatus.Published && item.EffectiveUtc <= utcNow)
            .OrderByDescending(item => item.EffectiveUtc).ThenByDescending(item => item.PublishedUtc)
            .Select(item => new Current(item.Id, item.Kind == OperationsCustomerTermsKind.Terms && item.AcceptanceRequired, item.EffectiveUtc!.Value, item.Version))
            .FirstOrDefaultAsync(cancellationToken);

        // A version scheduled for later is seen within a minute of its date.
        _cache.Set(key, found ?? new Current(Guid.Empty, false, DateTimeOffset.MinValue, string.Empty), CurrentKeptFor);
        return found;
    }

    private static string Key(string kind, Guid tenantId, string who, Guid documentId) =>
        "vx-customer-terms-ok:" + kind + ":" + tenantId.ToString("N") + ":" + who + ":" + documentId.ToString("N");

    private sealed record Current(Guid Id, bool AcceptanceRequired, DateTimeOffset EffectiveUtc, string Version);
}
