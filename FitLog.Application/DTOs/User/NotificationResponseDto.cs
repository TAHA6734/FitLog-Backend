
namespace FitLog.Application.DTOs.User;

public class NotificationResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? WorkoutId { get; set; }
    public bool IsRead { get; set; }
    public bool IsHandled { get; set; }
    public string? RelatedUsername { get; set; }
    public string? RelatedUserProfilePhotoUrl { get; set; }
    public int? MessageGroupCount { get; set; }
    public  DateTime CreatedAt { get; set; }
    public string? RelatedUserId { get; set; }
}
