using FitLog.Application.DTOs.User;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class FollowService : IFollowService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public FollowService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    public async Task FollowUserAsync(string followerId, string followingId)
    {
        if (followerId == followingId)
            throw new ValidationException("Kendinizi takip edemezsiniz.");

        var allFollows = await _unitOfWork.Follows.GetAllAsync();
        var existing = allFollows.FirstOrDefault(f => f.FollowerId == followerId && f.FollowingId == followingId);
        if (existing != null)
            throw new DuplicateFollowException();

        var targetUser = await _unitOfWork.Users.GetByIdAsync(followingId);
        if (targetUser == null)
            throw new NotFoundException("User", followingId);

        var follower = await _unitOfWork.Users.GetByIdAsync(followerId);
        if (follower == null)
            throw new NotFoundException("User", followerId);

        var follow = new Follow
        {
            FollowerId = followerId,
            FollowingId = followingId,
            IsAccepted = !targetUser.IsPrivate
        };

        await _unitOfWork.Follows.AddAsync(follow);
        await _unitOfWork.SaveChangesAsync();

        if (targetUser.IsPrivate)
        {
            await _notificationService.NotifyFollowRequestAsync(followingId, follower.Username,followerId);
        }
        else
        {
            await _notificationService.NotifyFollowAsync(followingId, follower.Username,followerId);
        }
    }

    public async Task UnfollowUserAsync(string followerId, string followingId)
    {
        var follows = await _unitOfWork.Follows.GetAllAsync();
        var follow = follows.FirstOrDefault(f => f.FollowerId == followerId && f.FollowingId == followingId);

        if (follow == null)
            throw new NotFoundException("Takip ilişkisi bulunamadı.");

        _unitOfWork.Follows.Delete(follow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsFollowingAsync(string followerId, string followingId)
    {
        var follows = await _unitOfWork.Follows.GetAllAsync();
        return follows.Any(f => f.FollowerId == followerId && f.FollowingId == followingId && f.IsAccepted);
    }

    public async Task<string> GetFollowStatusAsync(string followerId, string followingId)
    {
        var follows = await _unitOfWork.Follows.GetAllAsync();
        var follow = follows.FirstOrDefault(f => f.FollowerId == followerId && f.FollowingId == followingId);

        if (follow == null) return "none";
        return follow.IsAccepted ? "accepted" : "pending";
    }


    public async Task AcceptFollowRequestAsync(string ownerId, string requesterId)
    {
        var follows = await _unitOfWork.Follows.GetAllAsync();
        var follow = follows.FirstOrDefault(f => f.FollowerId == requesterId && f.FollowingId == ownerId && !f.IsAccepted);

        if (follow == null)
            throw new NotFoundException("Takip isteği bulunamadı.");


        follow.IsAccepted = true;
        _unitOfWork.Follows.Update(follow);
        await _unitOfWork.SaveChangesAsync();

        await _notificationService.MarkFollowRequestHandledAsync(ownerId, requesterId);
    }


    public async Task RejectFollowRequestAsync(string ownerId, string requesterId)
    {
        var follows = await _unitOfWork.Follows.GetAllAsync();
        var follow = follows.FirstOrDefault(f => f.FollowerId == requesterId && f.FollowingId == ownerId && !f.IsAccepted);

        if (follow == null)
            throw new NotFoundException("Takip isteği bulunamadı.");

        _unitOfWork.Follows.Delete(follow);
        await _unitOfWork.SaveChangesAsync();

        await _notificationService.MarkFollowRequestHandledAsync(ownerId, requesterId);
    }

    public async Task<IEnumerable<FollowUserDto>> GetPendingRequestsAsync(string userId)

    {
        var follows = await _unitOfWork.Follows.GetAllAsync();
        var pending = follows.Where(f => f.FollowingId == userId && !f.IsAccepted);

        var result = new List<FollowUserDto>();
        foreach (var f in pending)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(f.FollowerId);
            if (user != null)
            {
                result.Add(new FollowUserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    ProfilePhotoUrl = user.ProfilePhotoUrl
                });
            }
        }

        return result;
    }

    public async Task<IEnumerable<FollowUserDto>> GetFollowersAsync(string targetUserId, string? requestingUserId)
    {
        await CheckListVisibilityAsync(targetUserId, requestingUserId);

        var follows = await _unitOfWork.Follows.GetAllAsync();
        var followers = follows.Where(f => f.FollowingId == targetUserId && f.IsAccepted);

        var result = new List<FollowUserDto>();
        foreach (var f in followers)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(f.FollowerId);
            if (user != null)
            {
                var isFollowedByMe = requestingUserId != null &&
                await IsFollowingAsync(requestingUserId, user.Id);

                result.Add(new FollowUserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    ProfilePhotoUrl = user.ProfilePhotoUrl,
                    IsFollowedByMe = isFollowedByMe
                });
            }
        }

        return result;
    }

    public async Task<IEnumerable<FollowUserDto>> GetFollowingAsync(string targetUserId, string? requestingUserId)
    {
        await CheckListVisibilityAsync(targetUserId, requestingUserId);

        var follows = await _unitOfWork.Follows.GetAllAsync();
        var following = follows.Where(f => f.FollowerId == targetUserId && f.IsAccepted);

        var result = new List<FollowUserDto>();
        foreach (var f in following)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(f.FollowingId);
            if (user != null)
            {
                var isFollowedByMe = requestingUserId != null &&
                await IsFollowingAsync(requestingUserId, user.Id);

                result.Add(new FollowUserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    ProfilePhotoUrl = user.ProfilePhotoUrl,
                    IsFollowedByMe = isFollowedByMe
                });
            }
        }

        return result;
    }

    private async Task CheckListVisibilityAsync(string targetUserId, string? requestingUserId)
    {
        var targetUser = await _unitOfWork.Users.GetByIdAsync(targetUserId);
        if (targetUser == null)
            throw new NotFoundException("User", targetUserId);

        bool isOwnList = requestingUserId == targetUserId;

        if (targetUser.IsPrivate && !isOwnList)
        {
            var isFollowing = requestingUserId != null && await IsFollowingAsync(requestingUserId, targetUserId);
            if (!isFollowing)
                throw new UnauthorizedActionException("Bu listeyi görmek için hesabı takip etmelisin.");
        }
    }

    public async Task RemoveFollowerAsync(string ownerId, string followerId)
    {
        var follows = await _unitOfWork.Follows.GetAllAsync();
        var follow = follows.FirstOrDefault(f => f.FollowerId == followerId && f.FollowingId == ownerId);

        if (follow == null)
            throw new NotFoundException("Takip ilişkisi bulunamadı.");

        _unitOfWork.Follows.Delete(follow);
        await _unitOfWork.SaveChangesAsync();
    }

}
