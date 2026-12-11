using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsDataRequestConfiguration.cs
//
// PURPOSE:
// Maps the company's data requests to ops.DataRequests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Columns, indexes and the link to the customer
//
// IMPORTANT NOTES:
// - Never deleted
// =========================================================
internal sealed class OperationsDataRequestConfiguration : IEntityTypeConfiguration<OperationsDataRequest>
{
    public void Configure(EntityTypeBuilder<OperationsDataRequest> builder)
    {
        builder.ToTable("DataRequests");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Details).HasMaxLength(OperationsLegalLimits.TextMaxLength).IsRequired();
        builder.HasIndex(item => new { item.TenantId, item.Status, item.DueOn });
        builder.HasIndex(item => new { item.TenantId, item.CustomerId });
        builder.HasOne<OperationsCustomer>().WithMany().HasForeignKey(item => item.CustomerId).OnDelete(DeleteBehavior.Restrict);
    }
}
