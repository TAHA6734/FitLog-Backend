

namespace FitLog.Application.DTOs.Message;

public class ConversationResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string OtherUserId { get; set; } = string.Empty;
    public string OtherUsername { get; set; } = string.Empty;
    public string? OtherUserProfilePhotoUrl { get; set; }
    public string? LastMessageContent { get; set; }
    public DateTime? LastMessageAt { get; set; }   
    public int UnreadCount { get; set; }
    public bool IsBlocked { get; set; }
    public bool IsPinned { get; set; }
    public bool IsAccepted { get; set; } = true;
    public bool IsPendingSentByMe { get; set; }
}
