using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasOne(c => c.UserOne)
        .WithMany()
        .HasForeignKey(c => c.UserOneId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.UserTwo)
        .WithMany()
        .HasForeignKey(c => c.UserTwoId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}
