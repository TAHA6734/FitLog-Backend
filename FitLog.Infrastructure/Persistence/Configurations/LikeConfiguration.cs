using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class LikeConfiguration : IEntityTypeConfiguration<Like>
{
    public void Configure(EntityTypeBuilder<Like> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasIndex(l => new { l.UserId, l.WorkoutId }).IsUnique();

        builder.HasOne(l => l.User)
        .WithMany(u => u.Likes)
        .HasForeignKey(l => l.UserId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Workout)
        .WithMany(w => w.Likes)
        .HasForeignKey(l => l.WorkoutId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}


