using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class WorkoutTemplateConfiguration : IEntityTypeConfiguration<WorkoutTemplate>
{
    public void Configure(EntityTypeBuilder<WorkoutTemplate> builder)
    {
        builder.HasKey(wt => wt.Id);

        builder.Property(wt => wt.Name).IsRequired().HasMaxLength(100);

        builder.HasOne(wt => wt.User)
        .WithMany()
        .HasForeignKey(wt => wt.UserId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
