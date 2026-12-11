using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Operations.Domain.Identity;
using Vixly.Operations.Infrastructure.Persistence;

namespace Vixly.Operations.Infrastructure.CustomerTerms;

// =========================================================
// FILE: OperationsStaffDocumentStore.cs
//
// PURPOSE:
// Records and reads who read the staff notice and who accepted the partner agreement (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Add and find acceptances
// - List the active people expected to read or accept a kind
//
// IMPORTANT NOTES:
// - The tenant query filter keeps every read inside the company
// - A support agent: an active grant of an active role holding the support lookup right, and neither the Owner nor an Administrator
// =========================================================
internal sealed class OperationsStaffDocumentStore : IOperationsStaffDocumentStore
{
    private readonly OperationsDbContext _context;

    public OperationsStaffDocumentStore(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsStaffDocumentAcceptance acceptance) => _context.StaffDocumentAcceptances.Add(acceptance);

    public Task<bool> HasAcceptedAsync(Guid userId, Guid documentId, CancellationToken cancellationToken) =>
        _context.StaffDocumentAcceptances.AnyAsync(item => item.UserId == userId && item.DocumentId == documentId, cancellationToken);

    public async Task<IReadOnlyList<OperationsStaffDocumentLine>> ListAsync(Guid documentId, CancellationToken cancellationToken) =>
        await (from acceptance in _context.StaffDocumentAcceptances.AsNoTracking()
               join user in _context.Users.AsNoTracking() on acceptance.UserId equals user.Id
               where acceptance.DocumentId == documentId
               orderby acceptance.AcceptedUtc descending
               select new OperationsStaffDocumentLine(user.Id, user.FullName, user.Email.Value, acceptance.AcceptedUtc, acceptance.Language, acceptance.ClientIp))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OperationsStaffDocumentLine>> ExpectedAsync(OperationsCustomerTermsKind kind, CancellationToken cancellationToken)
    {
        List<OperationsUser> users = (await _context.Users.AsNoTracking().ToListAsync(cancellationToken)).Where(user => user.Account.IsActive && !user.IsOwner).ToList();

        if (kind == OperationsCustomerTermsKind.PartnerAgreement)
        {
            HashSet<Guid> agents = await SupportAgentsAsync(cancellationToken);
            users = users.Where(user => user.IsPartnerAgent || (!user.IsAdministrator && agents.Contains(user.Id))).ToList();
        }

        return users.OrderBy(user => user.FullName, StringComparer.CurrentCultureIgnoreCase)
            .Select(user => new OperationsStaffDocumentLine(user.Id, user.FullName, user.Email.Value, null, null, null))
            .ToList();
    }

    private async Task<HashSet<Guid>> SupportAgentsAsync(CancellationToken cancellationToken)
    {
        HashSet<Guid> roles = (await _context.Roles.AsNoTracking().Where(role => role.IsActive && !role.IsAdministrator).ToListAsync(cancellationToken))
            .Where(role => role.Permissions.Contains(OperationsPermissions.SupportLookup))
            .Select(role => role.Id)
            .ToHashSet();

        return (await _context.RoleGrants.AsNoTracking().Where(grant => grant.RevokedUtc == null).Select(grant => new { grant.UserId, grant.RoleId }).ToListAsync(cancellationToken))
            .Where(grant => roles.Contains(grant.RoleId))
            .Select(grant => grant.UserId)
            .ToHashSet();
    }
}
