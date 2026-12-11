using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Operations.Domain.Mail;

namespace Vixly.Operations.Infrastructure.Persistence.Configurations;

// =========================================================
// FILE: OperationsCompanyMailConfiguration.cs
//
// PURPOSE:
// Maps the company's own mail server settings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Table, sizes, the unique company index and the worker's index
//
// IMPORTANT NOTES:
// - One per company (unique index); the password is stored protected only
// =========================================================
internal sealed class OperationsCompanyMailConfiguration : IEntityTypeConfiguration<OperationsCompanyMail>
{
    public void Configure(EntityTypeBuilder<OperationsCompanyMail> builder)
    {
        builder.ToTable("CompanyMails");
        builder.HasKey(item => item.Id);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(item => item.FromAddress).HasMaxLength(OperationsCompanyMailLimits.AddressMaxLength).IsRequired();
        builder.Property(item => item.FromName).HasMaxLength(OperationsCompanyMailLimits.NameMaxLength).IsRequired();
        builder.Property(item => item.ReplyTo).HasMaxLength(OperationsCompanyMailLimits.AddressMaxLength);
        builder.Property(item => item.Host).HasMaxLength(OperationsCompanyMailLimits.HostMaxLength).IsUnicode(false).IsRequired();
        builder.Property(item => item.UserName).HasMaxLength(OperationsCompanyMailLimits.UserNameMaxLength).IsRequired();
        builder.Property(item => item.PasswordProtected).HasMaxLength(2000).IsUnicode(false).IsRequired();
        builder.Property(item => item.ProblemReason).HasMaxLength(OperationsCompanyMailLimits.ReasonMaxLength);
        builder.Ignore(item => item.Domain);
        builder.Ignore(item => item.Sends);
        builder.HasIndex(item => item.TenantId).IsUnique();
        builder.HasIndex(item => new { item.State, item.NextTryUtc });
    }
}
