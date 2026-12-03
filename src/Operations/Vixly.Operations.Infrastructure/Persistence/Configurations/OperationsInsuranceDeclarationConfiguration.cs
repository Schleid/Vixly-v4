using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Insurance;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsInsuranceDeclarationConfiguration.cs
//
// PURPOSE:
// Maps the declarations to the insurer to ops.InsuranceDeclarations (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - One declaration per policy and period
//
// IMPORTANT NOTES:
// - Linked to its policy without cascade; its certificates point to it
// =========================================================
internal sealed class OperationsInsuranceDeclarationConfiguration : IEntityTypeConfiguration<OperationsInsuranceDeclaration>
{
    public void Configure(EntityTypeBuilder<OperationsInsuranceDeclaration> builder)
    {
        builder.ToTable("InsuranceDeclarations");
        builder.HasKey(item => item.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Ignore(item => item.IsSent);
        builder.HasIndex(item => new { item.TenantId, item.PolicyId, item.PeriodFrom }).IsUnique();
        builder.HasOne<OperationsInsurancePolicy>().WithMany().HasForeignKey(item => item.PolicyId).OnDelete(DeleteBehavior.Restrict);
    }
}
