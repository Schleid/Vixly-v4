using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Compliance;

// =========================================================
// FILE: PlatformIncidentCompanyConfiguration.cs
//
// PURPOSE:
// Maps PlatformIncidentCompany to platform.IncidentCompanies (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, lengths, indexes and links
//
// IMPORTANT NOTES:
// - One row per company and incident; the notice text is kept as sent
// =========================================================
internal sealed class PlatformIncidentCompanyConfiguration : IEntityTypeConfiguration<PlatformIncidentCompany>
{
    public void Configure(EntityTypeBuilder<PlatformIncidentCompany> builder)
    {
        builder.ToTable("IncidentCompanies");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.NoticeText).HasMaxLength(PlatformComplianceLimits.LongTextMaxLength);
        builder.HasIndex(item => new { item.PlatformIncidentId, item.PlatformTenantId }).IsUnique();
        builder.HasOne<PlatformIncident>().WithMany().HasForeignKey(item => item.PlatformIncidentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PlatformTenant>().WithMany().HasForeignKey(item => item.PlatformTenantId).OnDelete(DeleteBehavior.Restrict);
    }
}
