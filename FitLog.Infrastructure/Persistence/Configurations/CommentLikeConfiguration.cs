using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class CommentLikeConfiguration : IEntityTypeConfiguration<CommentLike>
{
    public void Configure(EntityTypeBuilder<CommentLike> builder)
    {
        builder.HasIndex(cl => new { cl.CommentId, cl.UserId }).IsUnique();

        builder.HasOne(cl => cl.Comment)
        .WithMany()
        .HasForeignKey(cl => cl.CommentId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cl => cl.User)
        .WithMany()
        .HasForeignKey(cl => cl.UserId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}
