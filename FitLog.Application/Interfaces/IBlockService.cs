

namespace FitLog.Application.Interfaces;

public interface IBlockService
{
    Task BlockUserAsync(string blockerId, string blockedId);
    Task UnblockUserAsync(string blockerId, string blockedId);
    Task<bool> IsBlockedAsync(string userId, string otherUserId);
    Task<IEnumerable<string>> GetBlockedUserIdsAsync(string userId);    
    Task<IEnumerable<Application.DTOs.User.FollowUserDto>> GetBlockedUsersAsync(string userId);
}
