using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class RepostConfiguration :IEntityTypeConfiguration<Repost>
{
    public void Configure(EntityTypeBuilder<Repost> builder)
    {
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => new { r.UserId, r.WorkoutId }).IsUnique();


        builder.HasOne(r=>r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);



        builder.HasOne(r=>r.Workout)
            .WithMany()
            .HasForeignKey(r=>r.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
