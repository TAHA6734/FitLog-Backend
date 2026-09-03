using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class BlockedUserConfiguration : IEntityTypeConfiguration<BlockedUser>
{
    public void Configure(EntityTypeBuilder<BlockedUser> builder)
    {
        builder.HasKey(b=>b.Id);

        builder.HasIndex(b => new { b.BlockerId, b.BlockedId }).IsUnique();

        builder.HasOne(b => b.Blocker)
            .WithMany()
            .HasForeignKey(b => b.BlockerId)
            .OnDelete(DeleteBehavior.Restrict);



        builder.HasOne(b=>b.Blocked)
            .WithMany()
            .HasForeignKey(b=>b.BlockedId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
