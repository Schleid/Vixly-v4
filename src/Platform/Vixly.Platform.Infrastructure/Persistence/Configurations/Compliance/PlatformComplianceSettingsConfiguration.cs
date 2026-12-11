using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Compliance;

// =========================================================
// FILE: PlatformComplianceSettingsConfiguration.cs
//
// PURPOSE:
// Maps PlatformComplianceSettings to platform.ComplianceSettings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, lengths, indexes and links
//
// IMPORTANT NOTES:
// - One row (Key = default)
// =========================================================
internal sealed class PlatformComplianceSettingsConfiguration : IEntityTypeConfiguration<PlatformComplianceSettings>
{
    public void Configure(EntityTypeBuilder<PlatformComplianceSettings> builder)
    {
        builder.ToTable("ComplianceSettings");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Key).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.HasIndex(item => item.Key).IsUnique();
    }
}
