using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SellHelper.Domain.Entities;

namespace SellHelper.Infrastructure.Persistence.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> b)
    {
        b.ToTable("comments");
        b.HasKey(c => c.Id);
        b.Property(c => c.Platform).HasConversion<int>();
        b.Property(c => c.DetectedIntent).HasConversion<int>();
        b.Property(c => c.ExternalPostId).IsRequired().HasMaxLength(128);
        b.Property(c => c.ExternalCommentId).IsRequired().HasMaxLength(128);
        b.Property(c => c.AuthorName).IsRequired().HasMaxLength(255);
        b.Property(c => c.AuthorPlatformId).HasMaxLength(128);
        b.Property(c => c.Content).IsRequired().HasMaxLength(4000);
        b.HasIndex(c => c.ExternalCommentId).IsUnique();
        b.HasIndex(c => new { c.OwnerId, c.ExternalPostId });
    }
}
