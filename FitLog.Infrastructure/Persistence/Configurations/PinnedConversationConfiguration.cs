using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class PinnedConversationConfiguration :IEntityTypeConfiguration<PinnedConversation>
{
    public void Configure(EntityTypeBuilder<PinnedConversation> builder)
    {
        builder.HasIndex(p=>new {p.UserId, p.ConversationId}).IsUnique();

        builder.HasOne(p=>p.User)
            .WithMany()
            .HasForeignKey(p=>p.UserId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(p => p.Conversation)
            .WithMany()
            .HasForeignKey(p => p.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
