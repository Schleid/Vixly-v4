using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Usage;

// =========================================================
// FILE: PlatformUsageSettingsConfiguration.cs
//
// PURPOSE:
// Maps the one row of usage-count settings (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Map UsageSettings
//
// IMPORTANT NOTES:
// - A unique key keeps it to one row
// =========================================================
internal sealed class PlatformUsageSettingsConfiguration : IEntityTypeConfiguration<PlatformUsageSettings>
{
    public void Configure(EntityTypeBuilder<PlatformUsageSettings> builder)
    {
        builder.ToTable("UsageSettings");
        builder.HasKey(item => item.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(item => item.Key).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.HasIndex(item => item.Key).IsUnique();
        builder.Property(item => item.SummaryTimeZone).HasMaxLength(64).IsUnicode(false).IsRequired();
        builder.HasOne<Vixly.Platform.Domain.Identity.PlatformUser>().WithMany().HasForeignKey(item => item.UpdatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
