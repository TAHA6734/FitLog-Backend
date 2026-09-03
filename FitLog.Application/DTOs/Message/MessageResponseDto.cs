

namespace FitLog.Application.DTOs.Message;

public class MessageResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string ConversationId { get; set; } = string.Empty;
    public string SenderId { get; set; } = string.Empty;
    public string SenderUsername { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public bool IsRead { get; set; }
    public bool IsDelivered { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }


    public string? ReplyToMessageId { get; set; }
    public string? ReplyToContent { get; set; }
    public string? ReplyToSenderUsername { get; set; }
    public List<ReactionDto> Reactions { get; set; } = new();
}
