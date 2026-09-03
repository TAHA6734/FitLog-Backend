using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class Message
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string ConversationId { get; set; } = string.Empty;
    public Conversation Conversation { get; set; } = null!;

    public string SenderId { get; set; } = string.Empty;
    public User Sender { get; set; } = null!;

    public string? Content { get; set; }
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    public bool IsDelivered { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? ReplyToMessageId { get; set; }
    public Message? ReplyToMessage { get; set; }
    public bool IsDeletedForEveryone { get; set; } = false;
}
