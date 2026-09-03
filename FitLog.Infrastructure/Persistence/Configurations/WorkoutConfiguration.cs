using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class WorkoutConfiguration : IEntityTypeConfiguration<Workout>
{
    public void Configure(EntityTypeBuilder<Workout> builder)
    {
        builder.Property(w => w.Description).HasMaxLength(500);
        builder.Property(w => w.CustomStat).HasMaxLength(100);
        builder.Property(w => w.FocusArea).HasMaxLength(50);
    }
}
