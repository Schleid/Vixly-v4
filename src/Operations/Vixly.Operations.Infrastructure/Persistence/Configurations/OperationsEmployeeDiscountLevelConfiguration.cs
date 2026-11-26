using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.EmployeeDiscounts;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsEmployeeDiscountLevelConfiguration.cs
//
// PURPOSE:
// Maps OperationsEmployeeDiscountLevel to the database (owner, 2026-11-05, E-2).
//
// RESPONSIBILITIES:
// - Columns and indexes
//
// IMPORTANT NOTES:
// - Never deleted: retired
// =========================================================
internal sealed class OperationsEmployeeDiscountLevelConfiguration : IEntityTypeConfiguration<OperationsEmployeeDiscountLevel>
{
    public void Configure(EntityTypeBuilder<OperationsEmployeeDiscountLevel> builder)
    {
        builder.ToTable("EmployeeDiscountLevels");
        builder.HasKey(level => level.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(level => level.Name).HasMaxLength(OperationsEmployeeDiscountLimits.NameMaxLength).IsRequired();
        builder.Property(level => level.Percent).HasPrecision(5, 2);
        builder.Property(level => level.MonthlyCap).HasPrecision(14, 2);
        builder.HasIndex(level => new { level.TenantId, level.IsRetired });
    }
}
