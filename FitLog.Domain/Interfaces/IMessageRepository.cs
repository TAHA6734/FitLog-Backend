using FitLog.Domain.Entities;

namespace FitLog.Domain.Interfaces;

public interface IMessageRepository : IGenericRepository<Message>
{
    Task<IEnumerable<Message>> GetByConversationIdAsync(string conversationId,int page , int pageSize);
    Task<int> GetUnreadCountAsync(string conversationId, string userId);
    Task MarkAsReadAsync(string conversationId,string userId);
}
