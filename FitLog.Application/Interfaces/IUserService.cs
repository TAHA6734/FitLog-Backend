using FitLog.Application.DTOs.User;

namespace FitLog.Application.Interfaces;

public interface IUserService
{
    Task<UserProfileDto> GetProfileAsync(string userId,string? requestingUserId = null);
    Task<UserProfileDto> UpdateProfileAsync(string userId,UpdateProfileDto dto);
    Task<IEnumerable<UserProfileDto>> SearchUsersAsync(string query);
    Task<WeeklySummaryDto> GetWeeklySummaryAsync(string userId);
    Task UpdatePrivacyAsync(string userId, bool isPrivate);
    Task<IEnumerable<LeaderboardEntryDto>> GetWeeklyDistanceLeaderboardAsync();
    Task<IEnumerable<LeaderboardEntryDto>> GetStreakLeaderboardAsync();
    Task<IEnumerable<DevelopmentScoreEntryDto>> GetWeeklyDevelopmentScoreLeaderboardAsync();
    Task UpdateLeaderboardVisibilityAsync(string userId, bool showOnLeaderboard);
    Task CompleteOnboardingAsync(string userId, CompleteOnboardingDto dto);
    Task<bool> HasCompletedOnboardingAsync(string userId);
    Task<IEnumerable<WorkoutPartnerDto>> GetWorkoutPartnerSuggestionsAsync(string userId);
    Task UpdateStatsVisibilityAsync(string userId,string visibility);
    Task SetPremiumAsync(string userId, bool isPremium);
    Task SetCoverThemeAsync(string userId, string theme);

}
