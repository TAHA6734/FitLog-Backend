using FitLog.Application.Interfaces;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

/// <summary>
/// Bir kullanıcının başka bir kullanıcıya ait antrenmanı görüp görmeyeceğini /
/// onunla etkileşime (beğeni, yorum, paylaşım, kaydetme) girip giremeyeceğini tek yerden kontrol eder.
/// Kurallar: engelleme varsa erişim yok; hesap gizliyse sadece kabul edilmiş takipçiler erişebilir.
/// </summary>
internal static class WorkoutAccess
{
    public static async Task<bool> CanViewAsync(IUnitOfWork unitOfWork, IBlockService blockService, string ownerId, string? viewerId)
    {
        if (viewerId != null && viewerId == ownerId)
            return true;

        if (viewerId != null && await blockService.IsBlockedAsync(viewerId, ownerId))
            return false;

        var owner = await unitOfWork.Users.GetByIdAsync(ownerId);
        if (owner == null)
            return false;

        if (!owner.IsPrivate)
            return true;

        return viewerId != null && await unitOfWork.Follows.AnyAsync(f =>
            f.FollowerId == viewerId && f.FollowingId == ownerId && f.IsAccepted);
    }

    public static async Task EnsureCanViewAsync(IUnitOfWork unitOfWork, IBlockService blockService, string ownerId, string? viewerId)
    {
        if (!await CanViewAsync(unitOfWork, blockService, ownerId, viewerId))
            throw new UnauthorizedActionException("Bu antrenmana erişim yetkiniz yok.");
    }
}
