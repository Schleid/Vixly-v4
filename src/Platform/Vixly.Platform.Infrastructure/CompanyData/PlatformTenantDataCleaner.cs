using Microsoft.EntityFrameworkCore;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Domain.Legal;
using Vixly.Platform.Domain.Licensing;
using Vixly.Platform.Domain.Payments;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Infrastructure.Persistence;

namespace Vixly.Platform.Infrastructure.CompanyData;

// =========================================================
// FILE: PlatformTenantDataCleaner.cs
//
// PURPOSE:
// Clears what Control holds about a company whose data was deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Implement IPlatformTenantDataCleaner with EF Core
//
// IMPORTANT NOTES:
// - Children before parents: device history, challenges, support requests and links before the devices
// - The saved card stays as a retired line (brand and last digits) because card payments point to it
// =========================================================
internal sealed class PlatformTenantDataCleaner : IPlatformTenantDataCleaner
{
    private readonly PlatformDbContext _context;

    public PlatformTenantDataCleaner(PlatformDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<int> CleanAsync(Guid platformTenantId, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        int removed = 0;
        IQueryable<Guid> devices = _context.Set<PlatformDevice>().Where(item => item.PlatformTenantId == platformTenantId).Select(item => item.Id);

        removed += await _context.Set<PlatformDeviceEvent>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<PlatformDeviceChallenge>().Where(item => devices.Contains(item.PlatformDeviceId)).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<PlatformDeviceLink>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<PlatformOwnerSupportRequest>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<PlatformDevice>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<PlatformTenantNote>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<PlatformTenantChangeRequest>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<PlatformTermsReminder>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<Vixly.Platform.Domain.Usage.PlatformTenantUsageDay>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);
        removed += await _context.Set<Vixly.Platform.Domain.Usage.PlatformUsageAlert>().Where(item => item.PlatformTenantId == platformTenantId).ExecuteDeleteAsync(cancellationToken);

        foreach (PlatformSavedCard card in await _context.Set<PlatformSavedCard>().Where(item => item.PlatformTenantId == platformTenantId && item.Status == PlatformSavedCardStatus.Active)
            .ToListAsync(cancellationToken))
        {
            card.Remove(null, utcNow);
            removed++;
        }

        foreach (PlatformTenantCardProfile profile in await _context.Set<PlatformTenantCardProfile>().Where(item => item.PlatformTenantId == platformTenantId).ToListAsync(cancellationToken))
        {
            if (profile.ForgetConsent(utcNow))
            {
                removed++;
            }
        }

        foreach (PlatformTenantRegistration registration in await _context.TenantRegistrations.Where(item => item.PlatformTenantId == platformTenantId).ToListAsync(cancellationToken))
        {
            if (registration.ClearAfterDataDeletion(utcNow))
            {
                removed++;
            }
        }

        return removed;
    }
}
