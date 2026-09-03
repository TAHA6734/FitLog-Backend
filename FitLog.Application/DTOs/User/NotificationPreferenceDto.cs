

namespace FitLog.Application.DTOs.User;

public class NotificationPreferenceDto
{
    public bool NotifyOnLike { get; set; }
    public bool NotifyOnComment { get; set; }
    public bool NotifyOnFollow { get; set; }
    public bool NotifyOnMention { get; set; }
    public bool NotifyOnMessage { get; set; }
}
