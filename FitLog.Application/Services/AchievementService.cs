using FitLog.Application.DTOs.Achievement;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Enums;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class AchievementService : IAchievementService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public AchievementService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    private async Task<Dictionary<WorkoutType, double>> ComputeStatsAsync(string userId)
    {
        var workouts = await _unitOfWork.Workouts.GetByUserIdAsync(userId);

        return new Dictionary<WorkoutType, double>
        {
            [WorkoutType.Running] = workouts.Where(w => w.Type == WorkoutType.Running).Sum(w => w.Distance ?? 0),
            [WorkoutType.Swimming] = workouts.Where(w => w.Type == WorkoutType.Swimming).Sum(w => w.DistanceMeters ?? 0),
            [WorkoutType.Weightlifting] = workouts.Where(w => w.Type == WorkoutType.Weightlifting).Select(w => w.WeightKg ?? 0).DefaultIfEmpty(0).Max(),
            [WorkoutType.Yoga] = workouts.Where(w => w.Type == WorkoutType.Yoga).Sum(w => w.Duration.HasValue ? w.Duration.Value.TotalMinutes : 0)
        };
    }

    public async Task<IEnumerable<AchievementResponseDto>> GetUserAchievementsAsync(string userId)
    {
        await CheckAndUnlockAsync(userId);
        var stats = await ComputeStatsAsync(userId);

        var allUnlocked = await _unitOfWork.UserAchievements.GetAllAsync();
        var myUnlocked = allUnlocked.Where(a => a.UserId == userId).ToDictionary(a => a.AchievementKey, a => a.UnlockedAt);

        var result = new List<AchievementResponseDto>();

        foreach (var def in AchievementCatalog.All)
        {
            var progress = stats.GetValueOrDefault(def.Sport, 0);
            var isUnlocked = myUnlocked.ContainsKey(def.Key);

            result.Add(new AchievementResponseDto
            {
                Key = def.Key,
                Sport = def.Sport.ToString(),
                Tier = def.Tier.ToString(),
                Title = def.Title,
                Description = def.Description,
                Threshold = def.Threshold,
                Unit = def.Unit,
                IsUnlocked = isUnlocked,
                CurrentProgress = Math.Min(progress, def.Threshold),
                UnlockedAt = isUnlocked ? myUnlocked[def.Key] : null
            });
        }

        return result;
    }

    public async Task CheckAndUnlockAsync(string userId)
    {
        var stats = await ComputeStatsAsync(userId);

        var allUnlocked = await _unitOfWork.UserAchievements.GetAllAsync();
        var myUnlockedKeys = allUnlocked.Where(a => a.UserId == userId).Select(a => a.AchievementKey).ToHashSet();

        foreach (var def in AchievementCatalog.All)
        {
            if (myUnlockedKeys.Contains(def.Key))
                continue;

            var progress = stats.GetValueOrDefault(def.Sport, 0);
            if (progress < def.Threshold)
                continue;

            var unlock = new UserAchievement
            {
                UserId = userId,
                AchievementKey = def.Key
            };
            await _unitOfWork.UserAchievements.AddAsync(unlock);
            await _unitOfWork.SaveChangesAsync();

            await _notificationService.NotifyAchievementAsync(userId, def.Title, def.Description);
        }
    }
}

