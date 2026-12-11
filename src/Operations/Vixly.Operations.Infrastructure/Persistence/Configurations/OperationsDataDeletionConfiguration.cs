using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Deletions;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsDataDeletionConfiguration.cs
//
// PURPOSE:
// Maps the deletions of closed companies’ data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Table DataDeletions
//
// IMPORTANT NOTES:
// - Kept when a company’s data is deleted (OperationsDataDeletionPlan.KeptTables)
// =========================================================
internal sealed class OperationsDataDeletionConfiguration : IEntityTypeConfiguration<OperationsDataDeletion>
{
    public void Configure(EntityTypeBuilder<OperationsDataDeletion> builder)
    {
        builder.ToTable("DataDeletions");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Status).HasConversion<byte>();
        builder.Property(item => item.LastError).HasMaxLength(OperationsDataDeletion.ErrorMaxLength);
        builder.HasIndex(item => item.PlatformRequestId).IsUnique();
        builder.HasIndex(item => new { item.TenantId, item.Status });
        builder.Ignore(item => item.IsOpen);
    }
}
