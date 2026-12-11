using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.EmployeeDiscounts;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsEmployeeDiscountConfiguration.cs
//
// PURPOSE:
// Maps OperationsEmployeeDiscount to the database (owner, 2026-11-05, E-3, E-4).
//
// RESPONSIBILITIES:
// - Columns and indexes
//
// IMPORTANT NOTES:
// - One per employee and one per customer account; the row version guards the month's use (E-6)
// =========================================================
internal sealed class OperationsEmployeeDiscountConfiguration : IEntityTypeConfiguration<OperationsEmployeeDiscount>
{
    public void Configure(EntityTypeBuilder<OperationsEmployeeDiscount> builder)
    {
        builder.ToTable("EmployeeDiscounts");
        builder.HasKey(item => item.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(item => item.MonthUsed).HasPrecision(14, 2);
        builder.HasOne<OperationsCustomer>().WithMany().HasForeignKey(item => item.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsEmployeeDiscountLevel>().WithMany().HasForeignKey(item => item.LevelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(item => new { item.TenantId, item.UserId }).IsUnique();
        builder.HasIndex(item => new { item.TenantId, item.CustomerId }).IsUnique();
    }
}
