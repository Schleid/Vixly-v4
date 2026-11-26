using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsCreditSignatureConfiguration.cs
//
// PURPOSE:
// Maps OperationsCreditSignature to the database (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - Columns and indexes
//
// IMPORTANT NOTES:
// - Rows are never changed after the signed copy is stored
// =========================================================
internal sealed class OperationsCreditSignatureConfiguration : IEntityTypeConfiguration<OperationsCreditSignature>
{
    public void Configure(EntityTypeBuilder<OperationsCreditSignature> builder)
    {
        builder.ToTable("CreditSignatures");
        builder.HasKey(signature => signature.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(signature => signature.Language).HasMaxLength(5).IsUnicode(false);
        builder.Property(signature => signature.Limit).HasPrecision(14, 2);
        builder.Property(signature => signature.InterestRate).HasPrecision(6, 3);
        builder.Property(signature => signature.InterestMinimum).HasPrecision(14, 2);
        builder.Property(signature => signature.TypedName).HasMaxLength(OperationsCreditSignature.MaxNameLength);
        builder.Property(signature => signature.IpAddress).HasMaxLength(64).IsUnicode(false);
        builder.Property(signature => signature.UserAgent).HasMaxLength(400);
        builder.Property(signature => signature.SignedFileKey).HasMaxLength(300).IsUnicode(false);
        builder.HasOne<OperationsCreditAccount>().WithMany().HasForeignKey(signature => signature.AccountId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsCustomer>().WithMany().HasForeignKey(signature => signature.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsCreditContract>().WithMany().HasForeignKey(signature => signature.ContractId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(signature => new { signature.TenantId, signature.AccountId, signature.SignedUtc });
    }
}
