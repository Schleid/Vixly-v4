using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Exports;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsDataExportConfiguration.cs
//
// PURPOSE:
// Maps OperationsDataExport to the database (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Columns and indexes
//
// IMPORTANT NOTES:
// - The link hash is unique; the table itself is never exported
// =========================================================
internal sealed class OperationsDataExportConfiguration : IEntityTypeConfiguration<OperationsDataExport>
{
    public void Configure(EntityTypeBuilder<OperationsDataExport> builder)
    {
        builder.ToTable("DataExports");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Status).HasConversion<byte>();
        builder.Property(item => item.RecipientEmail).HasMaxLength(320);
        builder.Property(item => item.LinkHash).HasMaxLength(64).IsUnicode(false);
        builder.Property(item => item.FileKey).HasMaxLength(200);
        builder.Property(item => item.FailureCode).HasMaxLength(100);
        builder.HasIndex(item => item.LinkHash).IsUnique().HasFilter("[LinkHash] IS NOT NULL");
        builder.HasIndex(item => new { item.TenantId, item.Status });
        builder.Ignore(item => item.IsOpen);
    }
}
