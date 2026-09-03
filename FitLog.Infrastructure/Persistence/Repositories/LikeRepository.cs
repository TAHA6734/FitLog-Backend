using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitLog.Infrastructure.Persistence.Repositories;

public class LikeRepository : GenericRepository<Like>,ILikeRepository
{
    public LikeRepository(AppDbContext context) : base(context) { }

    public async Task<int> GetLikeCountAsync(string workoutId)
    {
        return await _dbSet.CountAsync(l=>l.WorkoutId == workoutId);
    }

    public async Task<bool> HasLikedAsync(string userId, string workoutId)
    {
        return await _dbSet.AnyAsync(l=>l.UserId == userId && l.WorkoutId == workoutId);
    }
}
