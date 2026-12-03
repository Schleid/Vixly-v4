using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.CompanyData;

// =========================================================
// FILE: PlatformTenantDeletionConfiguration.cs
//
// PURPOSE:
// Maps the deletions of closed companies’ data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Table TenantDeletions, indexed by company and by state and day
//
// IMPORTANT NOTES:
// - Optimistic concurrency by row version
// =========================================================
internal sealed class PlatformTenantDeletionConfiguration : IEntityTypeConfiguration<PlatformTenantDeletion>
{
    public void Configure(EntityTypeBuilder<PlatformTenantDeletion> builder)
    {
        builder.ToTable("TenantDeletions");
        builder.HasKey(item => item.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(item => item.HoldReason).HasMaxLength(PlatformTenantDeletion.ReasonMaxLength);
        builder.Ignore(item => item.IsOpen);
        builder.HasOne<PlatformTenant>().WithMany().HasForeignKey(item => item.PlatformTenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.HeldByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(item => new { item.PlatformTenantId, item.Status });
        builder.HasIndex(item => new { item.Status, item.DueUtc });
    }
}
