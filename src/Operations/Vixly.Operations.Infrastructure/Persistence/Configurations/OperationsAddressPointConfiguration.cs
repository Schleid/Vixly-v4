using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsAddressPointConfiguration.cs
//
// PURPOSE:
// Maps address points (driver and customer apps design 2026-12-10) to ops.AddressPoints.
//
// RESPONSIBILITIES:
// - Six decimals for the place; one row per company and address key
//
// IMPORTANT NOTES:
// - The key is a hash: the table holds no address text
// =========================================================
internal sealed class OperationsAddressPointConfiguration : IEntityTypeConfiguration<OperationsAddressPoint>
{
    public void Configure(EntityTypeBuilder<OperationsAddressPoint> builder)
    {
        builder.ToTable("AddressPoints");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.AddressKey).HasMaxLength(OperationsAddressPoint.KeyLength).IsUnicode(false).IsRequired();
        builder.Property(item => item.Accuracy).HasMaxLength(OperationsAddressPoint.AccuracyMaxLength).IsUnicode(false);
        builder.Property(item => item.Latitude).HasPrecision(9, 6);
        builder.Property(item => item.Longitude).HasPrecision(9, 6);
        builder.Property(item => item.Source).HasConversion<byte>();
        builder.Ignore(item => item.HasPlace);
        builder.HasIndex(item => new { item.TenantId, item.AddressKey }).IsUnique();
    }
}
