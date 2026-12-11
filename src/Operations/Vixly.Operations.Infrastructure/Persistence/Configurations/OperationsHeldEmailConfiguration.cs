using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Mail;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsHeldEmailConfiguration.cs
//
// PURPOSE:
// Maps the emails held for the company's own mail server (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Table, sizes and the index by company, state and time
//
// IMPORTANT NOTES:
// - See the design: legal tools and the company's own email (2026-12-03)
// =========================================================
internal sealed class OperationsHeldEmailConfiguration : IEntityTypeConfiguration<OperationsHeldEmail>
{
    public void Configure(EntityTypeBuilder<OperationsHeldEmail> builder)
    {
        builder.ToTable("HeldEmails");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Kind).HasMaxLength(OperationsCompanyMailLimits.KindMaxLength).IsUnicode(false).IsRequired();
        builder.Property(item => item.ToAddress).HasMaxLength(OperationsCompanyMailLimits.AddressMaxLength).IsRequired();
        builder.Property(item => item.ToName).HasMaxLength(200).IsRequired();
        builder.Property(item => item.FromName).HasMaxLength(200).IsRequired();
        builder.Property(item => item.Language).HasMaxLength(8).IsUnicode(false).IsRequired();
        builder.Property(item => item.Subject).HasMaxLength(OperationsCompanyMailLimits.SubjectMaxLength).IsRequired();
        builder.Property(item => item.Body).IsRequired();
        builder.Property(item => item.Button).HasMaxLength(200);
        builder.Property(item => item.Footer).HasMaxLength(2000).IsRequired();
        builder.Property(item => item.ReplyTo).HasMaxLength(OperationsCompanyMailLimits.AddressMaxLength);
        builder.Property(item => item.AttachmentName).HasMaxLength(260);
        builder.Property(item => item.AttachmentType).HasMaxLength(100).IsUnicode(false);
        builder.Ignore(item => item.FooterLines);
        builder.HasIndex(item => new { item.TenantId, item.Status, item.CreatedUtc });
    }
}
