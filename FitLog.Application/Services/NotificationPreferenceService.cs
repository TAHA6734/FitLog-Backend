using FitLog.Application.DTOs.User;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class NotificationPreferenceService : INotificationPreferenceService
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationPreferenceService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<NotificationPreferenceDto> GetPreferencesAsync(string userId)
    {
        var pref = await GetOrCreatePreferenceAsync(userId);
        return MapToDto(pref);
    }

    public async Task<NotificationPreferenceDto> UpdatePreferencesAsync(string userId, NotificationPreferenceDto dto)
    {
        var pref = await GetOrCreatePreferenceAsync(userId);

        pref.NotifyOnLike = dto.NotifyOnLike;
        pref.NotifyOnComment = dto.NotifyOnComment;
        pref.NotifyOnFollow = dto.NotifyOnFollow;
        pref.NotifyOnMention = dto.NotifyOnMention;
        pref.NotifyOnMessage = dto.NotifyOnMessage;

        _unitOfWork.NotificationPreferences.Update(pref);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(pref);
    }

    public async Task<bool> CanNotifyAsync(string userId, string notificationType)
    {
        var pref = await GetOrCreatePreferenceAsync(userId);

        return notificationType switch
        {
            "like" => pref.NotifyOnLike,
            "comment" => pref.NotifyOnComment,
            "follow" => pref.NotifyOnFollow,
            "mention" => pref.NotifyOnMention,
            "message" => pref.NotifyOnMessage,
            _ => true
        };
    }

    private async Task<NotificationPreference> GetOrCreatePreferenceAsync(string userId)
    {
        var allPrefs = await _unitOfWork.NotificationPreferences.GetAllAsync();
        var existing = allPrefs.FirstOrDefault(p => p.UserId == userId);

        if (existing != null)
            return existing;

        var newPref = new NotificationPreference { UserId = userId };
        await _unitOfWork.NotificationPreferences.AddAsync(newPref);
        await _unitOfWork.SaveChangesAsync();

        return newPref;
    }

    private static NotificationPreferenceDto MapToDto(NotificationPreference pref)
    {
        return new NotificationPreferenceDto
        {
            NotifyOnLike = pref.NotifyOnLike,
            NotifyOnComment = pref.NotifyOnComment,
            NotifyOnFollow = pref.NotifyOnFollow,
            NotifyOnMention = pref.NotifyOnMention,
            NotifyOnMessage = pref.NotifyOnMessage
        };
    }
}
