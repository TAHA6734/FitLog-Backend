using FitLog.Domain.Entities;

namespace FitLog.Domain.Interfaces
{
    public interface IFollowRepository : IGenericRepository<Follow>
    {
        Task<bool> IsFollowingAsync(string followerId, string followingId);
        Task<IEnumerable<string>> GetFollowingIdsAsync(string userId);


    }
}
