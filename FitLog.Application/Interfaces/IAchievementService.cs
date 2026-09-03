using FitLog.Application.DTOs.Achievement;

namespace FitLog.Application.Interfaces;

public interface IAchievementService
{
    Task<IEnumerable<AchievementResponseDto>> GetUserAchievementsAsync(string userId);
    Task CheckAndUnlockAsync(string userId);
}
