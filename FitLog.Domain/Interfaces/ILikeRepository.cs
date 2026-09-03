using FitLog.Domain.Entities;


namespace FitLog.Domain.Interfaces
{
    public interface ILikeRepository : IGenericRepository<Like>
    {
        Task<bool> HasLikedAsync(string userId,string workoutId);
        Task<int> GetLikeCountAsync(string workoutId);
    }
}
