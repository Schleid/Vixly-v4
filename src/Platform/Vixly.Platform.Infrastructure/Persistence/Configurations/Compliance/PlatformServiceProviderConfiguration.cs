using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Compliance;

// =========================================================
// FILE: PlatformServiceProviderConfiguration.cs
//
// PURPOSE:
// Maps PlatformServiceProvider to platform.ServiceProviders (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, lengths, indexes and links
//
// IMPORTANT NOTES:
// - Ended providers stay (history)
// =========================================================
internal sealed class PlatformServiceProviderConfiguration : IEntityTypeConfiguration<PlatformServiceProvider>
{
    public void Configure(EntityTypeBuilder<PlatformServiceProvider> builder)
    {
        builder.ToTable("ServiceProviders");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Name).HasMaxLength(PlatformComplianceLimits.NameMaxLength).IsRequired();
        builder.Property(item => item.Purpose).HasMaxLength(PlatformComplianceLimits.ShortTextMaxLength).IsRequired();
        builder.Property(item => item.DataReceived).HasMaxLength(PlatformComplianceLimits.ShortTextMaxLength);
        builder.Property(item => item.Country).HasMaxLength(2).IsUnicode(false).IsFixedLength().IsRequired();
        builder.Property(item => item.ContractLink).HasMaxLength(PlatformComplianceLimits.LinkMaxLength);
        builder.HasIndex(item => item.StartsOn);
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
