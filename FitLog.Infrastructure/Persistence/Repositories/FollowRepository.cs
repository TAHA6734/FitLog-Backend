using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace FitLog.Infrastructure.Persistence.Repositories;

public class FollowRepository : GenericRepository<Follow>, IFollowRepository
{
    public FollowRepository(AppDbContext context) : base(context) { }
    public async Task<IEnumerable<string>> GetFollowingIdsAsync(string userId)
    {
       return await _dbSet
            .Where(f => f.FollowerId == userId && f.IsAccepted)
            .Select(f=>f.FollowingId)
            .ToListAsync();
    }

    public async Task<bool> IsFollowingAsync(string followerId, string followingId)
    {
        return await _dbSet.AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followingId && f.IsAccepted);
    }
}
