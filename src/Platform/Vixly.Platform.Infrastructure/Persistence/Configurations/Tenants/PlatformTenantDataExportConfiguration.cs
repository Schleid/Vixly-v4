using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Tenants;

// =========================================================
// FILE: PlatformTenantDataExportConfiguration.cs
//
// PURPOSE:
// Maps the data exports Control asked for (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Table TenantDataExports
//
// IMPORTANT NOTES:
// - Holds no data and no link
// =========================================================
internal sealed class PlatformTenantDataExportConfiguration : IEntityTypeConfiguration<PlatformTenantDataExport>
{
    public void Configure(EntityTypeBuilder<PlatformTenantDataExport> builder)
    {
        builder.ToTable("TenantDataExports");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.SentTo).HasMaxLength(PlatformTenantDataExport.AddressMaxLength);
        builder.Property(item => item.FailureCode).HasMaxLength(PlatformTenantDataExport.CodeMaxLength);
        builder.HasOne<PlatformTenant>().WithMany().HasForeignKey(item => item.PlatformTenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.RequestedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(item => new { item.PlatformTenantId, item.CreatedUtc });
    }
}
