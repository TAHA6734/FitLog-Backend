using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class PersonalRecordConfiguration : IEntityTypeConfiguration<PersonalRecord>
{
    public void Configure(EntityTypeBuilder<PersonalRecord> builder)
    {
        builder.HasKey(pr => pr.Id);

        builder.HasIndex(pr => new { pr.UserId, pr.Type }).IsUnique();

        builder.HasOne(pr => pr.User)
        .WithMany()
        .HasForeignKey(pr => pr.UserId)
        .OnDelete(DeleteBehavior.Restrict); // Cascade yerine Restrict

        builder.HasOne(pr => pr.Workout)
        .WithMany()
        .HasForeignKey(pr => pr.WorkoutId)
        .OnDelete(DeleteBehavior.Cascade); // Bu kalabilir

        
    }
}
