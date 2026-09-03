using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class FollowConfiguration : IEntityTypeConfiguration<Follow>
{
    public void Configure(EntityTypeBuilder<Follow> builder)
    {
        builder.HasKey(f=>f.Id);

        builder.HasIndex(f=> new {f.FollowerId,f.FollowingId}).IsUnique();

        builder.HasOne(f=> f.Follower)
            .WithMany(u=>u.Following)
            .HasForeignKey(f=>f.FollowerId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(f=>f.FollowingUser)
            .WithMany(u => u.Followers)
            .HasForeignKey(f=>f.FollowingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
