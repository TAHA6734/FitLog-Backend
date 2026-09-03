using FitLog.Application.DTOs.User;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class BlockService : IBlockService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public BlockService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    public async Task BlockUserAsync(string blockerId, string blockedId)
    {
        if (blockerId == blockedId)
            throw new ValidationException("Kendinizi engelleyemezsiniz.");

        var targetUser = await _unitOfWork.Users.GetByIdAsync(blockedId);
        if (targetUser == null)
            throw new NotFoundException("User", blockedId);

        var blocks = await _unitOfWork.BlockedUsers.GetAllAsync();
        var alreadyBlockedByMe = blocks.Any(b => b.BlockerId == blockerId && b.BlockedId == blockedId);
        if (alreadyBlockedByMe)
            throw new ValidationException("Bu kullanıcıyı zaten engellediniz.");

        var block = new BlockedUser
        {
            BlockerId = blockerId,
            BlockedId = blockedId
        };

        await _unitOfWork.BlockedUsers.AddAsync(block);

        // Engelleme, karşılıklı takip ilişkisini de otomatik kaldırır
        var follows = await _unitOfWork.Follows.GetAllAsync();
        var mutualFollows = follows.Where(f =>
        (f.FollowerId == blockerId && f.FollowingId == blockedId) ||
        (f.FollowerId == blockedId && f.FollowingId == blockerId)).ToList();

        foreach (var follow in mutualFollows)
        {
            if (!follow.IsAccepted)
            {
                // Bekleyen bir takip isteği varsa, ilgili bildirimi de "işlendi" olarak kapat
                // ki karşı taraf artık var olmayan bir isteğe Onayla/Reddet basmaya çalışmasın
                await _notificationService.MarkFollowRequestHandledAsync(follow.FollowingId, follow.FollowerId);
            }

            _unitOfWork.Follows.Delete(follow);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UnblockUserAsync(string blockerId, string blockedId)
    {
        var blocks = await _unitOfWork.BlockedUsers.GetAllAsync();
        var block = blocks.FirstOrDefault(b => b.BlockerId == blockerId && b.BlockedId == blockedId);

        if (block == null)
            throw new NotFoundException("Engelleme kaydı bulunamadı.");

        _unitOfWork.BlockedUsers.Delete(block);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsBlockedAsync(string userId, string otherUserId)
    {
        var blocks = await _unitOfWork.BlockedUsers.GetAllAsync();
        return blocks.Any(b =>
        (b.BlockerId == userId && b.BlockedId == otherUserId) ||
        (b.BlockerId == otherUserId && b.BlockedId == userId));
    }

    public async Task<IEnumerable<string>> GetBlockedUserIdsAsync(string userId)
    {
        var blocks = await _unitOfWork.BlockedUsers.GetAllAsync();
        return blocks.Where(b => b.BlockerId == userId).Select(b => b.BlockedId);
    }

    public async Task<IEnumerable<FollowUserDto>> GetBlockedUsersAsync(string userId)
    {
        var allBlocks = await _unitOfWork.BlockedUsers.GetAllAsync();
        var blocked = allBlocks.Where(b => b.BlockerId == userId);

        var result = new List<FollowUserDto>();
        foreach (var b in blocked)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(b.BlockedId);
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
}
