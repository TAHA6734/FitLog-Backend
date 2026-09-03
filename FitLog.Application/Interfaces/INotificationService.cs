namespace FitLog.Application.Interfaces;

public interface INotificationService
{
    Task NotifyLikeAsync(string targetUserId, string fromUsername, string fromUserId, string workoutId);
    Task NotifyCommentAsync(string targetUserId, string fromUsername, string fromUserId, string workoutId, string commentContent);
    Task NotifyFollowAsync(string targetUserId, string fromUsername, string fromUserId);
    Task NotifyMentionAsync(string targetUserId, string fromUsername, string fromUserId, string workoutId, string commentContent);
    Task NotifyFollowRequestAsync(string targetUserId, string fromUsername, string fromUserId);
    Task MarkFollowRequestHandledAsync(string targetUserId, string requesterId);
    Task NotifyMessageAsync(string targetUserId, string fromUsername, string fromUserId, string messagePreview);
    Task NotifyAchievementAsync(string targetUserId, string achievementTitle, string achievementDescription);
    Task ClearMessageNotificationsAsync(string userId, string fromUserId);

    Task<IEnumerable<Application.DTOs.User.NotificationResponseDto>> GetUserNotificationsAsync(string userId);
    Task MarkAllAsReadAsync(string userId);
    Task<int> GetUnreadCountAsync(string userId);

    Task DeleteNotificationAsync(string notificationId, string userId);
    Task DeleteNotificationsAsync(IEnumerable<string> notificationIds, string userId);
    Task DeleteAllNotificationsAsync(string userId);
}
