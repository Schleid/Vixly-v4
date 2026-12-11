using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Operations.Domain.Identity;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsStaffDocumentAcceptanceConfiguration.cs
//
// PURPOSE:
// Maps who read the staff notice and who accepted the partner agreement to ops.StaffDocumentAcceptances (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Table, lengths, keys and indexes
//
// IMPORTANT NOTES:
// - One row per person and version; a version with rows cannot be deleted
// =========================================================
internal sealed class OperationsStaffDocumentAcceptanceConfiguration : IEntityTypeConfiguration<OperationsStaffDocumentAcceptance>
{
    public void Configure(EntityTypeBuilder<OperationsStaffDocumentAcceptance> builder)
    {
        builder.ToTable("StaffDocumentAcceptances");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Kind).HasConversion<byte>();
        builder.Property(item => item.Version).HasMaxLength(OperationsCustomerTermsLimits.VersionMaxLength).IsRequired();
        builder.Property(item => item.Language).HasMaxLength(8).IsRequired();
        builder.Property(item => item.Sha256).HasMaxLength(64).IsUnicode(false).IsRequired();
        builder.Property(item => item.ClientIp).HasMaxLength(OperationsCustomerTermsLimits.IpMaxLength);
        builder.Property(item => item.UserAgent).HasMaxLength(OperationsCustomerTermsLimits.UserAgentMaxLength);
        builder.HasOne<OperationsUser>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OperationsCustomerTermsDocument>().WithMany().HasForeignKey(item => item.DocumentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(item => new { item.TenantId, item.UserId, item.DocumentId }).IsUnique();
        builder.HasIndex(item => new { item.TenantId, item.DocumentId });
    }
}
