using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Compliance;

// =========================================================
// FILE: PlatformComplianceEntryConfiguration.cs
//
// PURPOSE:
// Maps PlatformComplianceEntry to platform.ComplianceEntries (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, lengths, indexes and links
//
// IMPORTANT NOTES:
// - Lines are added, never changed or removed: the record is evidence
// =========================================================
internal sealed class PlatformComplianceEntryConfiguration : IEntityTypeConfiguration<PlatformComplianceEntry>
{
    public void Configure(EntityTypeBuilder<PlatformComplianceEntry> builder)
    {
        builder.ToTable("ComplianceEntries");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Text).HasMaxLength(PlatformComplianceLimits.LongTextMaxLength).IsRequired();
        builder.Property(item => item.FileName).HasMaxLength(PlatformComplianceLimits.FileNameMaxLength);
        builder.Property(item => item.FileContentType).HasMaxLength(40).IsUnicode(false);
        builder.HasIndex(item => new { item.Record, item.RecordId, item.CreatedUtc });
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
