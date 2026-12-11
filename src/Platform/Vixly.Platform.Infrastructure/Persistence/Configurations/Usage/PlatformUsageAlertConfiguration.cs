using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Usage;

// =========================================================
// FILE: PlatformUsageAlertConfiguration.cs
//
// PURPOSE:
// Maps the trial emails sent about each company (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Map UsageAlerts
//
// IMPORTANT NOTES:
// - One row per company, kind and key (unique index), so an email goes only once
// =========================================================
internal sealed class PlatformUsageAlertConfiguration : IEntityTypeConfiguration<PlatformUsageAlert>
{
    public void Configure(EntityTypeBuilder<PlatformUsageAlert> builder)
    {
        builder.ToTable("UsageAlerts");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Kind).HasMaxLength(PlatformUsageAlert.KindMaxLength).IsUnicode(false).IsRequired();
        builder.Property(item => item.AlertKey).HasMaxLength(PlatformUsageAlert.KeyMaxLength).IsUnicode(false).IsRequired();
        builder.HasIndex(item => new { item.PlatformTenantId, item.Kind, item.AlertKey }, "IX_UsageAlerts_OncePerKey").IsUnique();
        builder.HasIndex(item => item.CreatedUtc, "IX_UsageAlerts_CreatedUtc");
        builder.HasOne<PlatformTenant>().WithMany().HasForeignKey(item => item.PlatformTenantId).OnDelete(DeleteBehavior.Restrict);
    }
}
