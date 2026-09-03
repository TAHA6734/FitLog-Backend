using FitLog.Application.DTOs.User;

namespace FitLog.Application.Interfaces;

public interface INotificationPreferenceService
{
    Task<NotificationPreferenceDto> GetPreferencesAsync(string userId);
    Task<NotificationPreferenceDto> UpdatePreferencesAsync(string userId , NotificationPreferenceDto dto);
    Task<bool> CanNotifyAsync(string userId, string notificationType);

}
