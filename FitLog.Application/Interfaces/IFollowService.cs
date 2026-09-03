
using FitLog.Application.DTOs.User;

namespace FitLog.Application.Interfaces;

public interface IFollowService
{
    Task FollowUserAsync(string followerId, string followingId);
    Task UnfollowUserAsync(string followerId, string followingId);
    Task<bool> IsFollowingAsync(string followerId, string followingId);
    Task<string> GetFollowStatusAsync(string followerId, string followingId);
    Task AcceptFollowRequestAsync(string ownerId, string requesterId);
    Task RejectFollowRequestAsync(string ownerId, string requesterId);
    Task<IEnumerable<FollowUserDto>> GetPendingRequestsAsync(string userId);
    Task<IEnumerable<FollowUserDto>> GetFollowersAsync(string targetUserId, string? requestingUserId);
    Task<IEnumerable<FollowUserDto>> GetFollowingAsync(string targetUserId, string? requestingUserId);
    Task RemoveFollowerAsync(string ownerId,string followerId);
}


