using FitLog.API.Hubs;
using FitLog.Application.Interfaces;
using FitLog.Application.DTOs.User;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace FitLog.API.Services;

public class SignalRNotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationPreferenceService _notificationPreferenceService;

    public SignalRNotificationService(IHubContext<NotificationHub> hubContext, IUnitOfWork unitOfWork, INotificationPreferenceService notificationPreferenceService)
    {
        _hubContext = hubContext;
        _unitOfWork = unitOfWork;
        _notificationPreferenceService = notificationPreferenceService;
    }

    private async Task SaveAndSendAsync(string targetUserId, string type, string message, string? workoutId, string? relatedUserId)
    {
        var canNotify = await _notificationPreferenceService.CanNotifyAsync(targetUserId, type);
        if (!canNotify)
            return;

        Notification notification;

        if (type == "message" && relatedUserId != null)
        {
            var all = await _unitOfWork.Notifications.GetAllAsync();
            var existing = all.FirstOrDefault(n =>
            n.UserId == targetUserId &&
            n.Type == "message" &&
            n.RelatedUserId == relatedUserId &&
            !n.IsRead);

            if (existing != null)
            {
                existing.Message = message;
                existing.CreatedAt = DateTime.UtcNow;
                existing.MessageGroupCount = (existing.MessageGroupCount ?? 1) + 1;
                _unitOfWork.Notifications.Update(existing);
                await _unitOfWork.SaveChangesAsync();
                notification = existing;
            }
            else
            {
                notification = new Notification
                {
                    UserId = targetUserId,
                    Type = type,
                    Message = message,
                    WorkoutId = workoutId,
                    RelatedUserId = relatedUserId,
                    MessageGroupCount = 1
                };
                await _unitOfWork.Notifications.AddAsync(notification);
                await _unitOfWork.SaveChangesAsync();
            }
        }
        else
        {
            notification = new Notification
            {
                UserId = targetUserId,
                Type = type,
                Message = message,
                WorkoutId = workoutId,
                RelatedUserId = relatedUserId
            };

            await _unitOfWork.Notifications.AddAsync(notification);
            await _unitOfWork.SaveChangesAsync();
        }

        string? relatedUsername = null;
        string? relatedUserPhoto = null;
        if (!string.IsNullOrEmpty(relatedUserId))
        {
            var relatedUser = await _unitOfWork.Users.GetByIdAsync(relatedUserId);
            relatedUsername = relatedUser?.Username;
            relatedUserPhoto = relatedUser?.ProfilePhotoUrl;
        }

        await _hubContext.Clients.Group(targetUserId).SendAsync("ReceiveNotification", new
        {
            id = notification.Id,
            type = notification.Type,
            message = notification.Message,
            workoutId = notification.WorkoutId,
            relatedUserId = notification.RelatedUserId,
            relatedUsername,
            relatedUserProfilePhotoUrl = relatedUserPhoto,
            createdAt = notification.CreatedAt,
            messageGroupCount = notification.MessageGroupCount
        });
    }

    public async Task NotifyLikeAsync(string targetUserId, string fromUsername, string fromUserId, string workoutId)
    {
        await SaveAndSendAsync(targetUserId, "like", $"{fromUsername} antrenmanını beğendi", workoutId, fromUserId);
    }

    public async Task NotifyCommentAsync(string targetUserId, string fromUsername, string fromUserId, string workoutId, string commentContent)
    {
        await SaveAndSendAsync(targetUserId, "comment", $"{fromUsername} yorum yaptı: {commentContent}", workoutId, fromUserId);
    }

    public async Task NotifyFollowAsync(string targetUserId, string fromUsername, string fromUserId)
    {
        await SaveAndSendAsync(targetUserId, "follow", $"{fromUsername} seni takip etmeye başladı", null, fromUserId);
    }

    public async Task NotifyMentionAsync(string targetUserId, string fromUsername, string fromUserId, string workoutId, string commentContent)
    {
        await SaveAndSendAsync(targetUserId, "mention", $"{fromUsername} bir yorumda seni etiketledi: {commentContent}", workoutId, fromUserId);
    }

    public async Task NotifyFollowRequestAsync(string targetUserId, string fromUsername, string fromUserId)
    {
        await SaveAndSendAsync(targetUserId, "follow_request", $"{fromUsername} seni takip etmek istiyor", null, fromUserId);
    }

    public async Task MarkFollowRequestHandledAsync(string targetUserId, string requesterId)
    {
        var all = await _unitOfWork.Notifications.GetAllAsync();
        var matching = all.Where(n =>
        n.UserId == targetUserId &&
        n.Type == "follow_request" &&
        n.RelatedUserId == requesterId &&
        !n.IsHandled);

        foreach (var n in matching)
        {
            n.IsHandled = true;
            n.IsRead = true;
            _unitOfWork.Notifications.Update(n);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task NotifyMessageAsync(string targetUserId, string fromUsername, string fromUserId, string messagePreview)
    {
        await SaveAndSendAsync(targetUserId, "message", $"{fromUsername}: {messagePreview}", null, fromUserId);
    }

    public async Task ClearMessageNotificationsAsync(string userId, string fromUserId)
    {
        var all = await _unitOfWork.Notifications.GetAllAsync();
        var matching = all.Where(n =>
        n.UserId == userId &&
        n.Type == "message" &&
        n.RelatedUserId == fromUserId);

        foreach (var n in matching)
        {
            _unitOfWork.Notifications.Delete(n);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task NotifyAchievementAsync(string targetUserId, string achievementTitle, string achievementDescription)
    {
        await SaveAndSendAsync(targetUserId, "achievement", $"🏆 Yeni başarım: {achievementTitle} — {achievementDescription}", null, null);
    }

    public async Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(string userId)
    {
        var all = await _unitOfWork.Notifications.GetAllAsync();
        var myNotifications = all
        .Where(n => n.UserId == userId)
        .OrderByDescending(n => n.CreatedAt)
        .Take(50)
        .ToList();

        var relatedUserIds = myNotifications
        .Where(n => !string.IsNullOrEmpty(n.RelatedUserId))
        .Select(n => n.RelatedUserId!)
        .Distinct()
        .ToList();

        var relatedUsersDict = new Dictionary<string, FitLog.Domain.Entities.User>();
        foreach (var id in relatedUserIds)
        {
            var u = await _unitOfWork.Users.GetByIdAsync(id);
            if (u != null) relatedUsersDict[id] = u;
        }

        return myNotifications.Select(n =>
        {
            FitLog.Domain.Entities.User? relatedUser = null;
            if (!string.IsNullOrEmpty(n.RelatedUserId))
                relatedUsersDict.TryGetValue(n.RelatedUserId, out relatedUser);

            return new NotificationResponseDto
            {
                Id = n.Id,
                Type = n.Type,
                Message = n.Message,
                WorkoutId = n.WorkoutId,
                RelatedUserId = n.RelatedUserId,
                RelatedUsername = relatedUser?.Username,
                RelatedUserProfilePhotoUrl = relatedUser?.ProfilePhotoUrl,
                IsRead = n.IsRead,
                IsHandled = n.IsHandled,
                MessageGroupCount = n.MessageGroupCount,
                CreatedAt = n.CreatedAt
            };
        });
    }

    public async Task MarkAllAsReadAsync(string userId)
    {
        var all = await _unitOfWork.Notifications.GetAllAsync();
        var unread = all.Where(n => n.UserId == userId && !n.IsRead);

        foreach (var n in unread)
        {
            n.IsRead = true;
            _unitOfWork.Notifications.Update(n);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        var all = await _unitOfWork.Notifications.GetAllAsync();
        return all.Count(n => n.UserId == userId && !n.IsRead);
    }

    public async Task DeleteNotificationAsync(string notificationId, string userId)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
        if (notification == null)
            throw new NotFoundException("Notification", notificationId);

        if (notification.UserId != userId)
            throw new UnauthorizedActionException("Bu bildirimi silme yetkiniz yok.");

        _unitOfWork.Notifications.Delete(notification);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteNotificationsAsync(IEnumerable<string> notificationIds, string userId)
    {
        var idSet = notificationIds.ToHashSet();
        var all = await _unitOfWork.Notifications.GetAllAsync();
        var toDelete = all.Where(n => n.UserId == userId && idSet.Contains(n.Id));

        foreach (var n in toDelete)
        {
            _unitOfWork.Notifications.Delete(n);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAllNotificationsAsync(string userId)
    {
        var all = await _unitOfWork.Notifications.GetAllAsync();
        var mine = all.Where(n => n.UserId == userId);

        foreach (var n in mine)
        {
            _unitOfWork.Notifications.Delete(n);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
