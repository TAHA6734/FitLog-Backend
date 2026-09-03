using FitLog.Domain.Entities;
using FitLog.Domain.Enums;

namespace FitLog.Domain.Interfaces
{
    public interface IWorkoutRepository : IGenericRepository<Workout>
    {
        Task<IEnumerable<Workout>> GetFeedForUserAsync(string userId, int page, int pageSize);
        Task<IEnumerable<Workout>> GetByUserIdAsync(string userId);
        Task<Workout?> GetWithDetailsAsync(string id);
        Task<IEnumerable<Workout>> GetByTagNameAsync(string tagName);
        Task<IEnumerable<Workout>> GetByTypeAsync(WorkoutType type);
        Task<IEnumerable<Workout>> GetFeedForUserByEngagementAsync(string userId,int page , int pageSize);


    }
}
