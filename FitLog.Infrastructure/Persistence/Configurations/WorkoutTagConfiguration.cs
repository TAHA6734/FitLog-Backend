using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class WorkoutTagConfiguration : IEntityTypeConfiguration<WorkoutTag>
{
    public void Configure (EntityTypeBuilder<WorkoutTag> builder)
    {
        builder.HasKey(wt => new {wt.WorkoutId,wt.TagId});

        builder.HasOne(wt => wt.Workout)
            .WithMany(w => w.WorkoutTags)
            .HasForeignKey(wt => wt.WorkoutId);

        builder.HasOne(wt => wt.Tag)
            .WithMany(t=>t.WorkoutTags)
            .HasForeignKey(wt =>wt.TagId);
    }
}
