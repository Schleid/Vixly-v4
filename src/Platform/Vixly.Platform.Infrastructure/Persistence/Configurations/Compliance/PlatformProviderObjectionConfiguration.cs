using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Compliance;

// =========================================================
// FILE: PlatformProviderObjectionConfiguration.cs
//
// PURPOSE:
// Maps PlatformProviderObjection to platform.ProviderObjections (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, lengths, indexes and links
//
// IMPORTANT NOTES:
// - Rows are never deleted
// =========================================================
internal sealed class PlatformProviderObjectionConfiguration : IEntityTypeConfiguration<PlatformProviderObjection>
{
    public void Configure(EntityTypeBuilder<PlatformProviderObjection> builder)
    {
        builder.ToTable("ProviderObjections");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Note).HasMaxLength(PlatformComplianceLimits.LongTextMaxLength).IsRequired();
        builder.HasIndex(item => item.PlatformServiceProviderId);
        builder.HasOne<PlatformServiceProvider>().WithMany().HasForeignKey(item => item.PlatformServiceProviderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PlatformTenant>().WithMany().HasForeignKey(item => item.PlatformTenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.RecordedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
