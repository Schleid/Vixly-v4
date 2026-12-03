using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsAccountPaymentConfiguration.cs
//
// PURPOSE:
// Maps OperationsAccountPayment to the database (credit accounts, owner 2026-11-11).
//
// RESPONSIBILITIES:
// - Columns, the JSON payment lines and indexes
//
// IMPORTANT NOTES:
// - Number and form key unique per company; the invoices' payments point back to it (Payments.AccountPaymentId)
// =========================================================
internal sealed class OperationsAccountPaymentConfiguration : IEntityTypeConfiguration<OperationsAccountPayment>
{
    public void Configure(EntityTypeBuilder<OperationsAccountPayment> builder)
    {
        builder.ToTable("AccountPayments");
        builder.HasKey(payment => payment.Id);
        builder.Property(payment => payment.Number).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.Property(payment => payment.CurrencyCode).HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
        builder.Property(payment => payment.Total).HasPrecision(14, 2);
        builder.Property(payment => payment.BalanceBefore).HasPrecision(14, 2);
        builder.Ignore(payment => payment.Change);
        builder.OwnsMany(payment => payment.Tenders, tender =>
        {
            tender.ToJson("Tenders");
            tender.Property(item => item.Amount).HasPrecision(14, 2);
            tender.Property(item => item.CashGiven).HasPrecision(14, 2);
            tender.Property(item => item.Reference).HasMaxLength(60);
            tender.Ignore(item => item.Change);
        });
        builder.Navigation(payment => payment.Tenders).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasOne<OperationsCustomer>().WithMany().HasForeignKey(payment => payment.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsWarehouse>().WithMany().HasForeignKey(payment => payment.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(payment => new { payment.TenantId, payment.Number }).IsUnique();
        builder.HasIndex(payment => new { payment.TenantId, payment.RequestKey }).IsUnique();
        builder.HasIndex(payment => new { payment.TenantId, payment.CustomerId, payment.TakenUtc });
    }
}
