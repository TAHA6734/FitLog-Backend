using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using FitLog.Domain.Enums;

namespace FitLog.Infrastructure.Persistence.Repositories;

public class WorkoutRepository : GenericRepository<Workout>, IWorkoutRepository
{
    public WorkoutRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Workout>> GetByTagNameAsync(string tagName)
    {
        return await _dbSet
            .Where(w => w.WorkoutTags.Any(wt => wt.Tag.Name == tagName.ToLower()))
            .Include(w => w.User)
            .Include(w => w.Likes)
            .Include(w => w.Comments)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Workout>> GetByTypeAsync(WorkoutType type)
    {
        return await _dbSet
            .Where(w => w.Type == type)
            .Include(w => w.User)
            .Include(w => w.Likes)
            .Include(w => w.Comments)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Workout>> GetByUserIdAsync(string userId)
    {
        return await _dbSet
        .Where(x => x.UserId == userId)
        .Include(w => w.User)
        .Include(w => w.Likes)
        .Include(w => w.Comments)
        .OrderByDescending(w => w.CreatedAt)
        .ToListAsync();
    }


    public async Task<IEnumerable<Workout>> GetFeedForUserAsync(string userId, int page, int pageSize)
    {
        var followingIds = await _context.Follows
                .Where(f => f.FollowerId == userId && f.IsAccepted)
                .Select(f=>f.FollowingId)
                .ToListAsync();


        return await _dbSet
               .Where(w => followingIds.Contains(w.UserId))
               .Include(w => w.User)
               .Include(w => w.Likes)
               .Include(w => w.Comments)
               .OrderByDescending(w => w.CreatedAt)
               .Skip((page - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();
    }

    public async Task<IEnumerable<Workout>> GetFeedForUserByEngagementAsync(string userId, int page, int pageSize)
    {
        var followingIds = await _context.Follows
            .Where(f => f.FollowerId == userId && f.IsAccepted)
            .Select(f => f.FollowingId)
            .ToListAsync();

        var cutoffDate = DateTime.UtcNow.AddDays(-7);


        return await _dbSet
            .Where(w=>followingIds.Contains(w.UserId) && w.CreatedAt>=cutoffDate)
            .Include(w => w.User)
            .Include(w=>w.Likes)
            .Include(w=> w.Comments)
            .OrderByDescending(w=>w.Likes.Count + w.Comments.Count)
            .ThenByDescending(w=>w.CreatedAt)
            .Skip((page-1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
            
    }

    public async Task<Workout?> GetWithDetailsAsync(string id)
    {
        return await _dbSet
            .Include(w => w.User)
            .Include (w => w.Likes)
            .Include(w=>w.Comments)
                .ThenInclude(c=>c.User)
             .FirstOrDefaultAsync(w=>w.Id == id);
    }
}
