using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Shipments;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsCollectionRequestConfiguration.cs
//
// PURPOSE:
// Maps OperationsCollectionRequest to the database (door pickup step 2, 2026-12-02).
//
// RESPONSIBILITIES:
// - Columns, the address, keys and indexes
//
// IMPORTANT NOTES:
// - One number per company; one request per request key
// =========================================================
internal sealed class OperationsCollectionRequestConfiguration : IEntityTypeConfiguration<OperationsCollectionRequest>
{
    public void Configure(EntityTypeBuilder<OperationsCollectionRequest> builder)
    {
        builder.ToTable("CollectionRequests");
        builder.HasKey(request => request.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(request => request.Number).HasMaxLength(40).IsUnicode(false).IsRequired();
        builder.Property(request => request.Phone).HasMaxLength(OperationsCollectionRequest.PhoneMaxLength).IsRequired();
        builder.Property(request => request.Contents).HasMaxLength(OperationsCollectionRequest.ContentsMaxLength).IsRequired();
        builder.Property(request => request.Note).HasMaxLength(OperationsCollectionRequest.NoteMaxLength);
        builder.Property(request => request.CancelReason).HasMaxLength(OperationsCollectionRequest.ReasonMaxLength);
        builder.Property(request => request.Weight).HasPrecision(12, 3);
        builder.Property(request => request.FeeAmount).HasPrecision(12, 2);
        builder.Property(request => request.MissedFee).HasPrecision(12, 2);
        builder.OwnsOne(request => request.Address, OperationsAddressMapping.Map);
        builder.HasIndex(request => new { request.TenantId, request.Number }).IsUnique();
        builder.HasIndex(request => new { request.TenantId, request.RequestKey }).IsUnique().HasFilter("[RequestKey] IS NOT NULL");
        builder.HasIndex(request => new { request.TenantId, request.AreaId, request.PickupDate });
        builder.HasIndex(request => new { request.TenantId, request.CustomerId });

        // Step 3: on a route, picked up or missed, received, billed.
        builder.Property(request => request.MissReason).HasMaxLength(40).IsUnicode(false);
        builder.Property(request => request.MissNote).HasMaxLength(OperationsCollectionRequest.ReasonMaxLength);
        builder.Ignore(request => request.Pending);
        builder.Ignore(request => request.ChargeDue);

        // Owner, 2026-12-02: the pieces by kind, as JSON.
        builder.OwnsMany(request => request.Kinds, kind =>
        {
            kind.ToJson("Kinds");
            kind.Property(item => item.Name).HasMaxLength(100);
        });
        builder.Navigation(request => request.Kinds).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Ignore(request => request.KindsLine);
        builder.HasIndex(request => new { request.TenantId, request.ShipmentId });
        builder.HasIndex(request => new { request.TenantId, request.WarehouseId, request.Status, request.PickupDate });
        builder.HasOne<OperationsCustomer>().WithMany().HasForeignKey(request => request.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsShipment>().WithMany().HasForeignKey(request => request.ShipmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsCollectionArea>().WithMany().HasForeignKey(request => request.AreaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsWarehouse>().WithMany().HasForeignKey(request => request.WarehouseId).OnDelete(DeleteBehavior.Restrict);
    }
}
