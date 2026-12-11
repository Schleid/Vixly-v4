using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Usage;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Usage;

// =========================================================
// FILE: PlatformUsageAlertRecipientConfiguration.cs
//
// PURPOSE:
// Maps the Control staff who chose to receive the trial emails (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Map UsageAlertRecipients
//
// IMPORTANT NOTES:
// - One row per person (unique index); removing a person's choice deletes the row
// =========================================================
internal sealed class PlatformUsageAlertRecipientConfiguration : IEntityTypeConfiguration<PlatformUsageAlertRecipient>
{
    public void Configure(EntityTypeBuilder<PlatformUsageAlertRecipient> builder)
    {
        builder.ToTable("UsageAlertRecipients");
        builder.HasKey(item => item.Id);
        builder.HasIndex(item => item.PlatformUserId, "IX_UsageAlertRecipients_OnePerUser").IsUnique();
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.PlatformUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
