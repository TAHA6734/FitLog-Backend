using FitLog.Domain.Entities;

namespace FitLog.Domain.Interfaces
{
    public interface IGroupRepository : IGenericRepository<Group>
    {
        Task<Group?> GetWithMembersAsync(string groupId);
        Task<IEnumerable<Group>> GetByUserIdAsync(string userId);
        Task<bool> IsMemberAsync(string groupId, string userId);

    }
}
