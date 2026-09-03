using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class NotificationPreference
{
    public string Id { get; set; } = new Cuid2().ToString();

    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;

    public bool NotifyOnLike { get; set; } = true;
    public bool NotifyOnComment { get; set; } = true;
    public bool NotifyOnFollow { get; set; } = true;
    public bool NotifyOnMention { get; set; } = true;
    public bool NotifyOnMessage { get; set; } = true;
}
