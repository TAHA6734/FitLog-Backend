using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title).IsRequired().HasMaxLength(150);
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.Location).HasMaxLength(250);
        builder.Property(e=>e.Latitude).HasPrecision(9,6);
        builder.Property(e=>e.Longitude).HasPrecision(9,6);

        builder.HasOne(e => e.Group)
        .WithMany()
        .HasForeignKey(e => e.GroupId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.CreatedBy)
        .WithMany()
        .HasForeignKey(e => e.CreatedByUserId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}








