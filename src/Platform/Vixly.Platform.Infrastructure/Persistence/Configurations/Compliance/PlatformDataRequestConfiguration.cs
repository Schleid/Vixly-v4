using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Compliance;

// =========================================================
// FILE: PlatformDataRequestConfiguration.cs
//
// PURPOSE:
// Maps PlatformDataRequest to platform.DataRequests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, lengths, indexes and links
//
// IMPORTANT NOTES:
// - Personal data of the person who asked: kept as a record of the request (Legal to set a retention period)
// =========================================================
internal sealed class PlatformDataRequestConfiguration : IEntityTypeConfiguration<PlatformDataRequest>
{
    public void Configure(EntityTypeBuilder<PlatformDataRequest> builder)
    {
        builder.ToTable("DataRequests");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.RequesterName).HasMaxLength(PlatformComplianceLimits.NameMaxLength).IsRequired();
        builder.Property(item => item.RequesterContact).HasMaxLength(PlatformComplianceLimits.ShortTextMaxLength);
        builder.Property(item => item.Details).HasMaxLength(PlatformComplianceLimits.LongTextMaxLength).IsRequired();
        builder.HasIndex(item => new { item.Status, item.DueOn });
        builder.HasOne<PlatformTenant>().WithMany().HasForeignKey(item => item.PlatformTenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
