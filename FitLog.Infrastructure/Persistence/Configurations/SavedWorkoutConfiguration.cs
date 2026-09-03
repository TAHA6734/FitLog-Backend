using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class SavedWorkoutConfiguration : IEntityTypeConfiguration<SavedWorkout>
{
    public void Configure(EntityTypeBuilder<SavedWorkout> builder)
    {
        builder.HasIndex(s => new { s.UserId, s.WorkoutId }).IsUnique();

        builder.HasOne(s => s.User).WithMany().HasForeignKey(s=>s.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s=>s.Workout).WithMany().HasForeignKey(s=>s.WorkoutId).OnDelete(DeleteBehavior.Cascade);

    }
}
