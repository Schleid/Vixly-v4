using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsDataRequestEntryConfiguration.cs
//
// PURPOSE:
// Maps the lines of a data request record to ops.DataRequestEntries (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, index and the link to the request
//
// IMPORTANT NOTES:
// - Lines are added, never changed
// =========================================================
internal sealed class OperationsDataRequestEntryConfiguration : IEntityTypeConfiguration<OperationsDataRequestEntry>
{
    public void Configure(EntityTypeBuilder<OperationsDataRequestEntry> builder)
    {
        builder.ToTable("DataRequestEntries");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Note).HasMaxLength(OperationsLegalLimits.TextMaxLength).IsRequired();
        builder.HasIndex(item => new { item.TenantId, item.DataRequestId, item.CreatedUtc });
        builder.HasOne<OperationsDataRequest>().WithMany().HasForeignKey(item => item.DataRequestId).OnDelete(DeleteBehavior.Restrict);
    }
}
