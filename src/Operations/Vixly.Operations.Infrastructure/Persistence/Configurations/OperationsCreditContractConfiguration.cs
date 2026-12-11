using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Billing;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsCreditContractConfiguration.cs
//
// PURPOSE:
// Maps OperationsCreditContract to the database (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - Columns and indexes
//
// IMPORTANT NOTES:
// - One row per version; the files are in the company's file storage
// =========================================================
internal sealed class OperationsCreditContractConfiguration : IEntityTypeConfiguration<OperationsCreditContract>
{
    public void Configure(EntityTypeBuilder<OperationsCreditContract> builder)
    {
        builder.ToTable("CreditContracts");
        builder.HasKey(contract => contract.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(contract => contract.FileKeyEn).HasMaxLength(300).IsUnicode(false);
        builder.Property(contract => contract.FileKeyFr).HasMaxLength(300).IsUnicode(false);
        builder.Property(contract => contract.FileKeyEs).HasMaxLength(300).IsUnicode(false);
        builder.Ignore(contract => contract.Languages);
        builder.HasIndex(contract => new { contract.TenantId, contract.Version }).IsUnique();
    }
}
