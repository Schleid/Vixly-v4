using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsRetentionRunConfiguration.cs
//
// PURPOSE:
// Maps the runs of the company's data clean-up to ops.RetentionRuns (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Table and index
//
// IMPORTANT NOTES:
// - Rows are added, never changed
// =========================================================
internal sealed class OperationsRetentionRunConfiguration : IEntityTypeConfiguration<OperationsRetentionRun>
{
    public void Configure(EntityTypeBuilder<OperationsRetentionRun> builder)
    {
        builder.ToTable("RetentionRuns");
        builder.HasKey(item => item.Id);
        builder.HasIndex(item => new { item.TenantId, item.CreatedUtc });
    }
}
