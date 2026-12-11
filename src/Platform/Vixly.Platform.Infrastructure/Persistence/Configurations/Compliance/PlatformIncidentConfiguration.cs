using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Compliance;

// =========================================================
// FILE: PlatformIncidentConfiguration.cs
//
// PURPOSE:
// Maps PlatformIncident to platform.Incidents (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, lengths, indexes and links
//
// IMPORTANT NOTES:
// - Rows are never deleted
// =========================================================
internal sealed class PlatformIncidentConfiguration : IEntityTypeConfiguration<PlatformIncident>
{
    public void Configure(EntityTypeBuilder<PlatformIncident> builder)
    {
        builder.ToTable("Incidents");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Title).HasMaxLength(PlatformComplianceLimits.NameMaxLength).IsRequired();
        builder.Property(item => item.WhatHappened).HasMaxLength(PlatformComplianceLimits.LongTextMaxLength).IsRequired();
        builder.Property(item => item.DataAffected).HasMaxLength(PlatformComplianceLimits.LongTextMaxLength);
        builder.Ignore(item => item.TellCompaniesByUtc);
        builder.Ignore(item => item.TellAuthoritiesByUtc);
        builder.HasIndex(item => item.FoundUtc);
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
