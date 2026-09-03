using FitLog.Application.DTOs.Message;

namespace FitLog.Application.Interfaces;

public interface IMessageService
{
    Task<MessageResponseDto> SendMessageAsync(string senderId, string receiverId, SendMessageDto dto);
    Task<IEnumerable<MessageResponseDto>> GetMessagesAsync(string conversationId, string currentUserId, int page, int pageSize);
    Task<IEnumerable<ConversationResponseDto>> GetMyConversationsAsync(string userId);
    Task MarkAsReadAsync(string conversationId, string userId);
    Task<MessageResponseDto> ReactToMessageAsync(string messageId, string userId, string emoji);
    Task RemoveReactionAsync(string messageId,string userId );
    Task DeleteMessageAsync(string messageId,string userId , bool forEveryone);
    Task<IEnumerable<ConversationResponseDto>> GetMessageRequestsAsync(string userId);
    Task AcceptMessageRequestAsync(string conversationId , string userId);
    Task PinConversationAsync(string userId, string conversationId);
    Task UnpinConversationAsync(string userId,string conversationId);
    Task MarkMessageDeliveredAsync(string messageId);
}






