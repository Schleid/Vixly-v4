using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsStaffDocuments.cs
//
// PURPOSE:
// Finds the staff notice or partner agreement a person must read or accept before going further (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - The agreement first for a partner agent or a support agent, then the notice
// - Nothing for the Owner's notice: the Owner publishes it
//
// IMPORTANT NOTES:
// - A support agent: holds the support lookup right and is neither the Owner nor an Administrator
// - Only a published version in effect; a person who accepted that version is done until the next one
// =========================================================
public sealed class OperationsStaffDocuments
{
    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsStaffDocumentStore _store;

    private readonly TimeProvider _timeProvider;

    public OperationsStaffDocuments(IOperationsCustomerTermsRepository terms, IOperationsStaffDocumentStore store, TimeProvider timeProvider)
    {
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public DateTimeOffset UtcNow => _timeProvider.GetUtcNow();

    public IOperationsCustomerTermsRepository Terms => _terms;

    public IOperationsStaffDocumentStore Store => _store;

    public static bool IsAgent(OperationsAccessView access)
    {
        ArgumentNullException.ThrowIfNull(access);

        return access.User.IsPartnerAgent || (!access.User.IsOwner && !access.User.IsAdministrator && access.HasTenantWide(OperationsPermissions.SupportLookup));
    }

    public async Task<OperationsCustomerTermsDocument?> DueAsync(OperationsAccessView access, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(access);

        if (IsAgent(access) && await DueAsync(OperationsCustomerTermsKind.PartnerAgreement, access.User.Id, cancellationToken) is { } agreement)
        {
            return agreement;
        }

        return access.User.IsOwner ? null : await DueAsync(OperationsCustomerTermsKind.StaffNotice, access.User.Id, cancellationToken);
    }

    private async Task<OperationsCustomerTermsDocument?> DueAsync(OperationsCustomerTermsKind kind, Guid userId, CancellationToken cancellationToken) =>
        await _terms.CurrentAsync(kind, UtcNow, cancellationToken) is { } document && !await _store.HasAcceptedAsync(userId, document.Id, cancellationToken)
            ? document
            : null;
}
