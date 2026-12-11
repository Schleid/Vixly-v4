using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.CompanyData;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataSettingsConfiguration.cs
//
// PURPOSE:
// Maps the company data settings row (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Table CompanyDataSettings, one row by its key
//
// IMPORTANT NOTES:
// - Optimistic concurrency by row version
// =========================================================
internal sealed class PlatformCompanyDataSettingsConfiguration : IEntityTypeConfiguration<PlatformCompanyDataSettings>
{
    public void Configure(EntityTypeBuilder<PlatformCompanyDataSettings> builder)
    {
        builder.ToTable("CompanyDataSettings");
        builder.HasKey(item => item.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(item => item.Key).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.HasIndex(item => item.Key).IsUnique();
        builder.HasOne<Vixly.Platform.Domain.Identity.PlatformUser>().WithMany().HasForeignKey(item => item.UpdatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
