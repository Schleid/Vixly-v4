using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Usage;

// =========================================================
// FILE: PlatformTenantUsageDayConfiguration.cs
//
// PURPOSE:
// Maps the daily usage counts (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Map TenantUsageCounts
//
// IMPORTANT NOTES:
// - One row per company and day (unique index, which also serves the range reads); a row version keeps two reports from overwriting each other
// - The index on Day serves the 3-year clean-up
// =========================================================
internal sealed class PlatformTenantUsageDayConfiguration : IEntityTypeConfiguration<PlatformTenantUsageDay>
{
    public void Configure(EntityTypeBuilder<PlatformTenantUsageDay> builder)
    {
        builder.ToTable("TenantUsageCounts");
        builder.HasKey(item => item.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.HasIndex(item => new { item.PlatformTenantId, item.Day }, "IX_TenantUsageCounts_OnePerDay").IsUnique();
        builder.HasIndex(item => item.Day, "IX_TenantUsageCounts_Day");
        builder.HasOne<PlatformTenant>().WithMany().HasForeignKey(item => item.PlatformTenantId).OnDelete(DeleteBehavior.Restrict);
    }
}
