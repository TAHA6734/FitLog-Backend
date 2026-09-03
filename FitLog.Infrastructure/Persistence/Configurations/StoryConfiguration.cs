using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class StoryConfiguration : IEntityTypeConfiguration<Story>
{
    public void Configure(EntityTypeBuilder<Story> builder)
    {
        builder.HasOne(s => s.User)
        .WithMany()
        .HasForeignKey(s => s.UserId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

public class StoryViewConfiguration : IEntityTypeConfiguration<StoryView>
{
    public void Configure(EntityTypeBuilder<StoryView> builder)
    {
        builder.HasIndex(v => new { v.StoryId, v.ViewerId }).IsUnique();

        builder.HasOne(v => v.Story)
        .WithMany(s => s.Views)
        .HasForeignKey(v => v.StoryId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(v => v.Viewer)
        .WithMany()
        .HasForeignKey(v => v.ViewerId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}






