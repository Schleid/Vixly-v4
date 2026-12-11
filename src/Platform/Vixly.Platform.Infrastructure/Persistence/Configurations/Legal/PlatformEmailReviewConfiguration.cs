using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vixly.Platform.Domain.Identity;
using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Infrastructure.Persistence.Configurations.Legal;

// =========================================================
// FILE: PlatformEmailReviewConfiguration.cs
//
// PURPOSE:
// Maps the legal team's email reviews to platform.EmailReviews (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Index by app, email and time so the latest review per email is read quickly
//
// IMPORTANT NOTES:
// - Rows are added, never changed
// =========================================================
internal sealed class PlatformEmailReviewConfiguration : IEntityTypeConfiguration<PlatformEmailReview>
{
    public void Configure(EntityTypeBuilder<PlatformEmailReview> builder)
    {
        builder.ToTable("EmailReviews");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.App).HasMaxLength(PlatformLegalLimits.AppMaxLength).IsUnicode(false).IsRequired();
        builder.Property(item => item.EmailKey).HasMaxLength(PlatformLegalLimits.EmailKeyMaxLength).IsUnicode(false).IsRequired();
        builder.Property(item => item.Fingerprint).HasMaxLength(PlatformLegalLimits.HashLength).IsUnicode(false).IsFixedLength().IsRequired();
        builder.Property(item => item.Note).HasMaxLength(PlatformLegalLimits.ReviewNoteMaxLength);
        builder.HasIndex(item => new { item.App, item.EmailKey, item.CreatedUtc });
        builder.HasOne<PlatformUser>().WithMany().HasForeignKey(item => item.ReviewedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
