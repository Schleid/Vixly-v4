using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsCollectionAreaConfiguration.cs
//
// PURPOSE:
// Maps OperationsCollectionArea to the database (door pickup, 2026-12-01).
//
// RESPONSIBILITIES:
// - Columns, the JSON dates and indexes
//
// IMPORTANT NOTES:
// - One name per company; areas are never deleted
// =========================================================
internal sealed class OperationsCollectionAreaConfiguration : IEntityTypeConfiguration<OperationsCollectionArea>
{
    public void Configure(EntityTypeBuilder<OperationsCollectionArea> builder)
    {
        builder.ToTable("CollectionAreas");
        builder.HasKey(area => area.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(area => area.Name).HasMaxLength(OperationsCollectionArea.NameMaxLength).IsRequired();
        builder.Property(area => area.PostalCodes).HasMaxLength(4000).IsUnicode(false).IsRequired();
        builder.Property(area => area.Cities).HasMaxLength(4000).IsRequired();
        builder.Property(area => area.FeeAmount).HasPrecision(12, 2);
        builder.Property(area => area.MissedFee).HasPrecision(12, 2);
        builder.Ignore(area => area.PostalCodeList);
        builder.Ignore(area => area.CityList);
        builder.OwnsMany(area => area.Dates, date => date.ToJson("Dates"));
        builder.Navigation(area => area.Dates).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasIndex(area => new { area.TenantId, area.Name }).IsUnique();
        builder.HasOne<OperationsWarehouse>().WithMany().HasForeignKey(area => area.WarehouseId).OnDelete(DeleteBehavior.Restrict);
    }
}
