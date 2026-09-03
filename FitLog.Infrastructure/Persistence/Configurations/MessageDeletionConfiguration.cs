using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations
{
    public class MessageDeletionConfiguration : IEntityTypeConfiguration<MessageDeletion>
    {
        public void Configure(EntityTypeBuilder<MessageDeletion> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => new { e.MessageId, e.UserId }).IsUnique();
        }
    }
}
