using FitLog.Domain.Entities;

namespace FitLog.Domain.Interfaces;

public interface IConversationRepository : IGenericRepository<Conversation>
{
    Task<Conversation?> GetBetweenUsersAsync(string userOneId, string userTwoId);
    Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userId);
    Task<Conversation?> GetWithMessagesAsync(string conversationId);
}
