using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsCustomerTermsAcceptanceConfiguration.cs
//
// PURPOSE:
// Maps OperationsCustomerTermsAcceptance to the database (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Columns and indexes
//
// IMPORTANT NOTES:
// - One acceptance per customer and version; a version with acceptances cannot be deleted
// =========================================================
internal sealed class OperationsCustomerTermsAcceptanceConfiguration : IEntityTypeConfiguration<OperationsCustomerTermsAcceptance>
{
    public void Configure(EntityTypeBuilder<OperationsCustomerTermsAcceptance> builder)
    {
        builder.ToTable("CustomerTermsAcceptances");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Source).HasConversion<byte>();
        builder.Property(item => item.Version).HasMaxLength(OperationsCustomerTermsLimits.VersionMaxLength).IsRequired();
        builder.Property(item => item.Language).HasMaxLength(8).IsRequired();
        builder.Property(item => item.Sha256).HasMaxLength(64).IsUnicode(false).IsRequired();
        builder.Property(item => item.ClientIp).HasMaxLength(OperationsCustomerTermsLimits.IpMaxLength);
        builder.Property(item => item.UserAgent).HasMaxLength(OperationsCustomerTermsLimits.UserAgentMaxLength);
        builder.Property(item => item.EvidenceKey).HasMaxLength(OperationsCustomerTermsLimits.EvidenceKeyMaxLength);
        builder.HasOne<OperationsCustomer>().WithMany().HasForeignKey(item => item.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsCustomerTermsDocument>().WithMany().HasForeignKey(item => item.DocumentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(item => new { item.TenantId, item.CustomerId, item.DocumentId }).IsUnique();
        builder.HasIndex(item => new { item.TenantId, item.DocumentId });
    }
}
