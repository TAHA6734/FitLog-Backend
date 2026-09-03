using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name).IsRequired().HasMaxLength(100);
        builder.Property(g=>g.Description).HasMaxLength(500);


        builder.HasOne(g => g.CreatedBy).WithMany()
            .HasForeignKey(g => g.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
