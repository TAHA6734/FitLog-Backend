using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Username).IsRequired().HasMaxLength(30);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(255);
        builder.Property(u=>u.PasswordHash).IsRequired();
        builder.Property(u => u.Bio).HasMaxLength(300);


        builder.HasIndex(u=>u.Username).IsUnique();
        builder.HasIndex(u=> u.Email).IsUnique();
    
    
        builder.HasMany(u=>u.Workouts)
            .WithOne(w => w.User)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    
    
    }
}
