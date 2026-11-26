using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Shipments;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsClaimConfiguration.cs
//
// PURPOSE:
// Maps claim cases to the Claims table (Slice 5B step 2 (built 2026-11-06)).
//
// RESPONSIBILITIES:
// - The parcels, the history, the files and the recoveries as JSON inside the claim
// - Indexes for the list per warehouse and step, and for the open claims of a shipment
//
// IMPORTANT NOTES:
// - A row version, so two handlers writing at once never overwrite each other
// - Money with four decimals, as elsewhere
// =========================================================
internal sealed class OperationsClaimConfiguration : IEntityTypeConfiguration<OperationsClaim>
{
    public void Configure(EntityTypeBuilder<OperationsClaim> builder)
    {
        builder.ToTable("Claims");
        builder.HasKey(item => item.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(item => item.Number).HasMaxLength(30).IsUnicode(false).IsRequired();
        builder.Property(item => item.Description).HasMaxLength(OperationsClaimLimits.TextMaxLength).IsRequired();
        builder.Property(item => item.CurrencyCode).HasMaxLength(3).IsUnicode(false).IsRequired();
        builder.Property(item => item.AmountClaimed).HasPrecision(18, 4);
        builder.Property(item => item.Reserve).HasPrecision(18, 4);
        builder.Property(item => item.Deductible).HasPrecision(18, 4);
        builder.Property(item => item.Reduction).HasPrecision(18, 4);
        builder.Property(item => item.Offered).HasPrecision(18, 4);
        builder.Property(item => item.ApprovedAmount).HasPrecision(18, 4);
        builder.Property(item => item.SettledAmount).HasPrecision(18, 4);
        builder.Property(item => item.ResponsibilityNote).HasMaxLength(OperationsClaimLimits.ReasonMaxLength);
        builder.Property(item => item.CoverNote).HasMaxLength(OperationsClaimLimits.ReasonMaxLength);
        builder.Property(item => item.DecisionReason).HasMaxLength(OperationsClaimLimits.ReasonMaxLength);
        builder.Property(item => item.InsurerReference).HasMaxLength(OperationsClaimLimits.ReferenceMaxLength);
        builder.Property(item => item.Adjuster).HasMaxLength(OperationsClaimLimits.NameMaxLength);
        builder.Property(item => item.SettlementReference).HasMaxLength(OperationsClaimLimits.ReferenceMaxLength);
        builder.Property(item => item.LastCommandKey).HasMaxLength(60).IsUnicode(false);
        builder.PrimitiveCollection<List<Guid>>("_parcelIds").HasColumnName("ParcelIds");
        builder.Ignore(item => item.ParcelIds);
        builder.OwnsMany(item => item.Entries, entry =>
        {
            entry.ToJson("Entries");
            entry.Property(item => item.Text).HasMaxLength(OperationsClaimLimits.TextMaxLength);
        });
        builder.Navigation(item => item.Entries).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.OwnsMany(item => item.Files, file =>
        {
            file.ToJson("Files");
            file.Property(item => item.Key).HasMaxLength(400);
            file.Property(item => item.Name).HasMaxLength(OperationsClaimLimits.NameMaxLength);
        });
        builder.Navigation(item => item.Files).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.OwnsMany(item => item.Recoveries, recovery =>
        {
            recovery.ToJson("Recoveries");
            recovery.Property(item => item.PartyName).HasMaxLength(OperationsClaimLimits.NameMaxLength);
            recovery.Property(item => item.Reference).HasMaxLength(OperationsClaimLimits.ReferenceMaxLength);
            recovery.Property(item => item.Asked).HasPrecision(18, 4);
            recovery.Property(item => item.Received).HasPrecision(18, 4);
            recovery.Ignore(item => item.IsPending);
        });
        builder.Navigation(item => item.Recoveries).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Ignore(item => item.IsCustomerClaim);
        builder.Ignore(item => item.IsFinished);
        builder.Ignore(item => item.PaidToCustomer);
        builder.Ignore(item => item.Recovered);
        builder.Ignore(item => item.Net);
        builder.Ignore(item => item.EarliestNotice);
        builder.HasIndex(item => new { item.TenantId, item.Number }).IsUnique();
        builder.HasIndex(item => new { item.TenantId, item.WarehouseId, item.Status, item.CreatedUtc });
        builder.HasIndex(item => new { item.TenantId, item.ShipmentId, item.Kind, item.Status });
        builder.HasIndex(item => new { item.TenantId, item.CustomerId, item.CreatedUtc });
        builder.HasOne<OperationsCustomer>().WithMany().HasForeignKey(item => item.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsShipment>().WithMany().HasForeignKey(item => item.ShipmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsWarehouse>().WithMany().HasForeignKey(item => item.WarehouseId).OnDelete(DeleteBehavior.Restrict);
    }
}
