using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitLog.Infrastructure.Persistence.Repositories;

public class ConversationRepository : GenericRepository<Conversation>, IConversationRepository
{
    public ConversationRepository(AppDbContext context) : base(context) { }

    public async Task<Conversation?> GetBetweenUsersAsync(string userOneId, string userTwoId)
    {
        return await _dbSet.FirstOrDefaultAsync(c =>
        (c.UserOneId == userOneId && c.UserTwoId == userTwoId) ||
        (c.UserOneId == userTwoId && c.UserTwoId == userOneId));
    }

    public async Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userId)
    {
        return await _dbSet
        .Where(c => c.UserOneId == userId || c.UserTwoId == userId)
        .Include(c => c.UserOne)
        .Include(c => c.UserTwo)
        .Include(c=>c.Messages)
        .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
        .ToListAsync();
    }

    public async Task<Conversation?> GetWithMessagesAsync(string conversationId)
    {
        return await _dbSet
        .Include(c => c.UserOne)
        .Include(c => c.UserTwo)
        .Include(c => c.Messages)
        .FirstOrDefaultAsync(c => c.Id == conversationId);
    }
}
