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

        var alreadyBlockedByMe = await _unitOfWork.BlockedUsers.AnyAsync(b => b.BlockerId == blockerId && b.BlockedId == blockedId);
        if (alreadyBlockedByMe)
            throw new ValidationException("Bu kullanıcıyı zaten engellediniz.");

        var block = new BlockedUser
        {
            BlockerId = blockerId,
            BlockedId = blockedId
        };

        await _unitOfWork.BlockedUsers.AddAsync(block);

        // Engelleme, karşılıklı takip ilişkisini de otomatik kaldırır
        var mutualFollows = await _unitOfWork.Follows.FindAsync(f =>
        (f.FollowerId == blockerId && f.FollowingId == blockedId) ||
        (f.FollowerId == blockedId && f.FollowingId == blockerId));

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
        var block = await _unitOfWork.BlockedUsers.FirstOrDefaultAsync(b => b.BlockerId == blockerId && b.BlockedId == blockedId);

        if (block == null)
            throw new NotFoundException("Engelleme kaydı bulunamadı.");

        _unitOfWork.BlockedUsers.Delete(block);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsBlockedAsync(string userId, string otherUserId)
    {
        return await _unitOfWork.BlockedUsers.AnyAsync(b =>
        (b.BlockerId == userId && b.BlockedId == otherUserId) ||
        (b.BlockerId == otherUserId && b.BlockedId == userId));
    }

    public async Task<IEnumerable<string>> GetBlockedUserIdsAsync(string userId)
    {
        var blocks = await _unitOfWork.BlockedUsers.FindAsync(b => b.BlockerId == userId);
        return blocks.Select(b => b.BlockedId);
    }

    public async Task<IEnumerable<FollowUserDto>> GetBlockedUsersAsync(string userId)
    {
        var blocked = await _unitOfWork.BlockedUsers.FindAsync(b => b.BlockerId == userId);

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
