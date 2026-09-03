using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class PinnedConversation
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public string ConversationId { get; set; } = string.Empty;
    public Conversation Conversation { get; set; } = null!;
    public DateTime PinnedAt { get; set; } = DateTime.UtcNow;
}
