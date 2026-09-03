using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasOne(c => c.User)
        .WithMany(u => u.Comments)
        .HasForeignKey(c => c.UserId)
        .OnDelete(DeleteBehavior.Restrict); // Cascade yerine Restrict

        builder.HasOne(c => c.Workout)
        .WithMany(w => w.Comments)
        .HasForeignKey(c => c.WorkoutId)
        .OnDelete(DeleteBehavior.Cascade); // Bu kalabilir
    }
}

