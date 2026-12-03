using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsCustomerTermsDocumentConfiguration.cs
//
// PURPOSE:
// Maps OperationsCustomerTermsDocument to the database (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Columns and indexes
//
// IMPORTANT NOTES:
// - A version label is used once per kind; the texts are nvarchar(max) within the domain limit
// =========================================================
internal sealed class OperationsCustomerTermsDocumentConfiguration : IEntityTypeConfiguration<OperationsCustomerTermsDocument>
{
    public void Configure(EntityTypeBuilder<OperationsCustomerTermsDocument> builder)
    {
        builder.ToTable("CustomerTermsDocuments");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Kind).HasConversion<byte>();
        builder.Property(item => item.Status).HasConversion<byte>();
        builder.Property(item => item.Version).HasMaxLength(OperationsCustomerTermsLimits.VersionMaxLength).IsRequired();
        builder.Property(item => item.SummaryEn).HasMaxLength(OperationsCustomerTermsLimits.SummaryMaxLength);
        builder.Property(item => item.SummaryFr).HasMaxLength(OperationsCustomerTermsLimits.SummaryMaxLength);
        builder.Property(item => item.SummaryEs).HasMaxLength(OperationsCustomerTermsLimits.SummaryMaxLength);
        builder.HasIndex(item => new { item.TenantId, item.Kind, item.Version }).IsUnique();
        builder.HasIndex(item => new { item.TenantId, item.Kind, item.Status, item.EffectiveUtc });
        builder.Ignore(item => item.IsDraft);
        builder.Ignore(item => item.NeedsAcceptance);
        builder.Ignore(item => item.HasOpenPoints);
    }
}
