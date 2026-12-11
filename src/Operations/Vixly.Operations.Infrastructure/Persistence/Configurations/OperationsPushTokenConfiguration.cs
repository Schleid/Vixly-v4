using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Notifications;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsPushTokenConfiguration.cs
//
// PURPOSE:
// Maps the staff phones' push tokens (driver and customer apps design 2026-12-10) to ops.PushTokens.
//
// RESPONSIBILITIES:
// - One row per company and token; read by person
//
// IMPORTANT NOTES:
// - The person's foreign key cascades: a removed person's phones get nothing
// =========================================================
internal sealed class OperationsPushTokenConfiguration : IEntityTypeConfiguration<OperationsPushToken>
{
    public void Configure(EntityTypeBuilder<OperationsPushToken> builder)
    {
        builder.ToTable("PushTokens");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Token).HasMaxLength(OperationsPushToken.TokenMaxLength).IsUnicode(false).IsRequired();
        builder.Property(item => item.Platform).HasMaxLength(OperationsPushToken.PlatformMaxLength).IsUnicode(false).IsRequired();
        builder.HasIndex(item => new { item.TenantId, item.Token }).IsUnique();
        builder.HasIndex(item => new { item.TenantId, item.UserId });
        builder.HasOne<Vixly.Operations.Domain.Identity.OperationsUser>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
