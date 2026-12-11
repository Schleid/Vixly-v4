using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Notifications;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsPushTokenRepository.cs
//
// PURPOSE:
// The staff phones that receive push notifications (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Implement IOperationsPushTokenRepository with EF Core
//
// IMPORTANT NOTES:
// - Tenant scoping comes from the context's query filters; tracked
// =========================================================
internal sealed class OperationsPushTokenRepository : IOperationsPushTokenRepository
{
    private readonly OperationsDbContext _context;

    public OperationsPushTokenRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<OperationsPushToken>> ListForUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await _context.PushTokens.Where(item => item.UserId == userId).OrderByDescending(item => item.LastSeenUtc).Take(10).ToListAsync(cancellationToken);

    public Task<OperationsPushToken?> FindAsync(string token, CancellationToken cancellationToken) =>
        _context.PushTokens.FirstOrDefaultAsync(item => item.Token == token, cancellationToken);

    public void Add(OperationsPushToken token) => _context.PushTokens.Add(token ?? throw new ArgumentNullException(nameof(token)));

    public void Remove(OperationsPushToken token) => _context.PushTokens.Remove(token ?? throw new ArgumentNullException(nameof(token)));
}
